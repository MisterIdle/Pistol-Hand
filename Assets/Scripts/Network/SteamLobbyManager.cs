#if !(UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX)
#define DISABLESTEAMWORKS
#endif

using System;
using PurrNet.Cheetah.Unity;
using UnityEngine;
using UnityEngine.InputSystem;
using Session = PurrNet.Cheetah.Session;
#if !DISABLESTEAMWORKS
using Steamworks;
#endif

[DefaultExecutionOrder(-150)]
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class SteamLobbyManager : MonoBehaviour
{
    public static SteamLobbyManager Instance { get; private set; }
    public static bool IsOnlineSession { get; private set; }

    public const string RoomKey = "cheetah_room";
    public const string HostNameKey = "host_name";
    public const int MaxPlayers = 4;

    public string CurrentRoomCode { get; private set; } = "";
    public string StatusMessage { get; private set; } = "Local mode";
    public bool HasSteamLobby { get; private set; }
    public bool IsHosting { get; private set; }

    public event Action OnStateChanged;

    private bool joiningFromSteam;
    private bool busy;

#if !DISABLESTEAMWORKS
    private CSteamID currentLobbyId;
    private Callback<LobbyCreated_t> lobbyCreated;
    private Callback<GameLobbyJoinRequested_t> lobbyJoinRequested;
    private Callback<LobbyEnter_t> lobbyEntered;
    private Callback<LobbyDataUpdate_t> lobbyDataUpdated;
#endif

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Session.Disconnected += OnSessionDisconnected;
        Session.RoomChanged += OnSessionRoomChanged;
    }

    private void Start()
    {
#if !DISABLESTEAMWORKS
        if (SteamManager.Initialized)
        {
            lobbyCreated = Callback<LobbyCreated_t>.Create(OnSteamLobbyCreated);
            lobbyJoinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnSteamLobbyJoinRequested);
            lobbyEntered = Callback<LobbyEnter_t>.Create(OnSteamLobbyEntered);
            lobbyDataUpdated = Callback<LobbyDataUpdate_t>.Create(OnSteamLobbyDataUpdated);
        }
#endif
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;

        Session.Disconnected -= OnSessionDisconnected;
        Session.RoomChanged -= OnSessionRoomChanged;
    }

    public async void HostGame()
    {
        if (busy) return;
        if (!EnsurePurrRunner()) return;
        busy = true;

        SetLocalInputEnabled(false);
        SetStatus("Hosting...");

        var result = await Session.OpenAsync();
        busy = false;

        if (!result.ok)
        {
            SetLocalInputEnabled(true);
            IsOnlineSession = false;
            IsHosting = false;
            SetStatus(string.IsNullOrEmpty(result.message) ? $"Host failed: {result.reason}" : result.message);
            return;
        }

        IsOnlineSession = true;
        IsHosting = true;
        CurrentRoomCode = !string.IsNullOrEmpty(result.room)
            ? result.room
            : (PurrRunner.current != null ? PurrRunner.current.room ?? "" : "");
        SetStatus(CurrentRoomCode.Length > 0 ? $"Hosting: {CurrentRoomCode}" : "Hosting...");

#if !DISABLESTEAMWORKS
        if (SteamManager.Initialized)
        {
            SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, MaxPlayers);
        }
#endif
        OnStateChanged?.Invoke();
    }

    public async void JoinByCode(string code)
    {
        if (busy) return;
        if (!EnsurePurrRunner()) return;

        string trimmed = code != null ? code.Trim() : "";
        if (trimmed.Length == 0)
        {
            SetStatus("Enter a room code.");
            return;
        }

        busy = true;
        SetLocalInputEnabled(false);
        SetStatus($"Joining {trimmed}...");

        var result = await Session.JoinAsync(trimmed);
        busy = false;

        if (!result.ok)
        {
            SetLocalInputEnabled(true);
            IsOnlineSession = false;
            IsHosting = false;
            CurrentRoomCode = "";
            SetStatus(string.IsNullOrEmpty(result.message) ? $"Join failed: {result.reason}" : result.message);
            return;
        }

        IsOnlineSession = true;
        IsHosting = false;
        CurrentRoomCode = !string.IsNullOrEmpty(result.room) ? result.room : trimmed;
        SetStatus($"Connected: {CurrentRoomCode}");
        OnStateChanged?.Invoke();
    }

    public void OpenSteamInviteOverlay()
    {
#if !DISABLESTEAMWORKS
        if (SteamManager.Initialized && HasSteamLobby)
        {
            SteamFriends.ActivateGameOverlayInviteDialog(currentLobbyId);
        }
        else
        {
            SetStatus("Steam lobby not ready.");
        }
#else
        SetStatus("Steamworks disabled.");
#endif
    }

    public void CopyRoomCode()
    {
        string room = !string.IsNullOrEmpty(CurrentRoomCode)
            ? CurrentRoomCode
            : (PurrRunner.current != null ? PurrRunner.current.room : "");

        if (string.IsNullOrEmpty(room))
        {
            SetStatus("No room code.");
            return;
        }

        GUIUtility.systemCopyBuffer = room;
        SetStatus($"Code copied: {room}");
    }

    public void LeaveGame()
    {
        Session.Leave();
        LeaveSteamLobby();

        IsOnlineSession = false;
        IsHosting = false;
        joiningFromSteam = false;
        CurrentRoomCode = "";
        SetLocalInputEnabled(true);
        SetStatus("Local mode");
    }

    private void LeaveSteamLobby()
    {
#if !DISABLESTEAMWORKS
        if (SteamManager.Initialized && HasSteamLobby)
        {
            SteamMatchmaking.LeaveLobby(currentLobbyId);
            currentLobbyId = CSteamID.Nil;
        }
#endif
        HasSteamLobby = false;
    }

    private void OnSessionRoomChanged(string room)
    {
        CurrentRoomCode = room ?? "";
#if !DISABLESTEAMWORKS
        if (IsHosting && SteamManager.Initialized && HasSteamLobby && !string.IsNullOrEmpty(CurrentRoomCode))
        {
            SteamMatchmaking.SetLobbyData(currentLobbyId, RoomKey, CurrentRoomCode);
        }
#endif
        OnStateChanged?.Invoke();
    }

    private void OnSessionDisconnected(PurrNet.Cheetah.DisconnectReason reason, string message)
    {
        LeaveSteamLobby();
        IsOnlineSession = false;
        IsHosting = false;
        joiningFromSteam = false;
        CurrentRoomCode = "";
        SetLocalInputEnabled(true);
        SetStatus(string.IsNullOrEmpty(message) ? $"Disconnected: {reason}" : message);
    }

    private bool EnsurePurrRunner()
    {
        if (PurrRunner.current != null) return true;

        var runner = FindAnyObjectByType<PurrRunner>();
        if (runner != null) return true;

        Debug.LogWarning("[SteamLobbyManager] No PurrRunner found in scene. Run Tools > Pistol-Hand > Setup Multiplayer (Cheetah + Steam).");
        SetStatus("Missing PurrRunner. Run Setup Multiplayer.");
        return false;
    }

    private void SetLocalInputEnabled(bool enabled)
    {
        var inputManager = FindAnyObjectByType<PlayerInputManager>();
        if (inputManager == null) return;

        if (enabled)
            inputManager.EnableJoining();
        else
            inputManager.DisableJoining();
    }

    private void SetStatus(string message)
    {
        StatusMessage = message;
        OnStateChanged?.Invoke();
    }

#if !DISABLESTEAMWORKS
    private void OnSteamLobbyCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK)
        {
            HasSteamLobby = false;
            Debug.LogWarning($"[SteamLobbyManager] Failed to create Steam lobby: {callback.m_eResult}");
            return;
        }

        currentLobbyId = new CSteamID(callback.m_ulSteamIDLobby);
        HasSteamLobby = true;

        if (!string.IsNullOrEmpty(CurrentRoomCode))
            SteamMatchmaking.SetLobbyData(currentLobbyId, RoomKey, CurrentRoomCode);

        SteamMatchmaking.SetLobbyData(currentLobbyId, HostNameKey, SteamFriends.GetPersonaName());
        SetStatus($"Hosting (Steam): {CurrentRoomCode}");
    }

    private void OnSteamLobbyJoinRequested(GameLobbyJoinRequested_t callback)
    {
        if (!SteamManager.Initialized) return;
        joiningFromSteam = true;
        SetStatus("Joining Steam lobby...");
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }

    private void OnSteamLobbyEntered(LobbyEnter_t callback)
    {
        currentLobbyId = new CSteamID(callback.m_ulSteamIDLobby);
        HasSteamLobby = true;

        if (IsHosting) return;

        TryJoinFromLobbyData(currentLobbyId);
    }

    private void OnSteamLobbyDataUpdated(LobbyDataUpdate_t callback)
    {
        if (IsHosting || !joiningFromSteam) return;
        if (callback.m_ulSteamIDLobby != currentLobbyId.m_SteamID) return;

        TryJoinFromLobbyData(currentLobbyId);
    }

    private void TryJoinFromLobbyData(CSteamID lobbyId)
    {
        if (IsOnlineSession || busy) return;

        string roomCode = SteamMatchmaking.GetLobbyData(lobbyId, RoomKey);
        if (!string.IsNullOrEmpty(roomCode))
        {
            joiningFromSteam = false;
            JoinByCode(roomCode);
        }
    }
#endif
}
