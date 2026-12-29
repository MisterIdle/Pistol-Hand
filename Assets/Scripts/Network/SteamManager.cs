#if !(UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX)
#define DISABLESTEAMWORKS
#endif

using UnityEngine;
#if !DISABLESTEAMWORKS
using Steamworks;
#endif

[DefaultExecutionOrder(-200)]
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class SteamManager : MonoBehaviour
{
    public static SteamManager Instance { get; private set; }
    public static bool Initialized { get; private set; }

#if !DISABLESTEAMWORKS
    private bool didInit;
    private SteamAPIWarningMessageHook_t warningHook;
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

#if !DISABLESTEAMWORKS
        try
        {
            if (SteamAPI.RestartAppIfNecessary(AppId_t.Invalid))
            {
                Debug.LogWarning("[SteamManager] RestartAppIfNecessary returned true.");
            }
        }
        catch (System.DllNotFoundException e)
        {
            Debug.LogWarning($"[SteamManager] Steamworks native library not found. Running without Steam. {e.Message}");
            Initialized = false;
            return;
        }

        try
        {
            didInit = SteamAPI.Init();
            Initialized = didInit;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[SteamManager] SteamAPI.Init failed. Running without Steam. {e.Message}");
            Initialized = false;
            return;
        }

        if (!didInit)
        {
            Debug.LogWarning("[SteamManager] Steam is not running or steam_appid.txt is missing. Continuing without Steam.");
            return;
        }

        if (warningHook == null)
        {
            warningHook = (severity, text) => Debug.LogWarning($"[Steamworks] {text}");
            SteamClient.SetWarningMessageHook(warningHook);
        }

        Debug.Log($"[SteamManager] Initialized as {SteamFriends.GetPersonaName()} ({SteamUser.GetSteamID()}).");
#else
        Initialized = false;
        Debug.Log("[SteamManager] Steamworks disabled on this platform.");
#endif
    }

    private void Update()
    {
#if !DISABLESTEAMWORKS
        if (didInit)
        {
            SteamAPI.RunCallbacks();
        }
#endif
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;

#if !DISABLESTEAMWORKS
        if (didInit)
        {
            SteamAPI.Shutdown();
            didInit = false;
        }
#endif
        Initialized = false;
    }
}
