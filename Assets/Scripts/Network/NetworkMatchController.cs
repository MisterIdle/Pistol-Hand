using System.Collections.Generic;
using PurrNet;
using PurrNet.Cheetah;
using UnityEngine;

public partial class NetworkMatchController : SimulatedIdentity
{
    public enum Phase
    {
        Lobby = 0,
        LoadingMap = 1,
        ReadyCountdown = 2,
        Playing = 3,
        RoundEnd = 4,
        MatchOver = 5
    }

    [Header("Spawn Settings")]
    public NetworkPlayer playerPrefab;
    public Vector3[] lobbySpawnPoints = new[]
    {
        new Vector3(-3f, 2f, 0f),
        new Vector3(3f, 2f, 0f),
        new Vector3(-1f, 2f, 0f),
        new Vector3(1f, 2f, 0f)
    };

    [Header("Match Settings")]
    public int minPlayers = 2;
    public int needToWin = 3;
    public float lobbyStartDelay = 1.5f;
    public float mapLoadDelay = 1.0f;
    public float readyDelay = 0.75f;
    public float goTitleDelay = 0.5f;
    public float roundEndDelay = 1.5f;
    public float matchOverDelay = 3.0f;

    // Simulated match state
    public Phase phase = Phase.Lobby;
    public float phaseTimer;
    public int nextSlot = 1;
    public int rngState = 1337;
    public int currentMapIndex = -1;
    public int lastMapIndex = -1;
    public int roundWinnerSlot;
    public bool isFirstRound = true;
    public bool goShown;

    [On<Events.PlayerJoined>]
    void OnPlayerJoined(Events.PlayerJoined e)
    {
        if (playerPrefab == null) return;

        foreach (var existing in FindAll<NetworkPlayer>())
        {
            if (existing.ownerPlayer == e.player) return;
        }

        int slot = ((nextSlot - 1) % 4) + 1;
        nextSlot++;

        Vector3 spawnPos = lobbySpawnPoints.Length > 0
            ? lobbySpawnPoints[(slot - 1) % lobbySpawnPoints.Length]
            : Vector3.zero;

        var p = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        p.ownerPlayer = e.player;
        p.playerSlot = slot;
        p.colorIndex = slot - 1;
        p.allowColorChange = phase == Phase.Lobby;
        p.GiveOwnership(e.player);
    }

    [On<Events.PlayerLeft>]
    void OnPlayerLeft(Events.PlayerLeft e)
    {
        foreach (var p in FindAll<NetworkPlayer>())
        {
            if (p.ownerPlayer == e.player)
                Destroy(p.gameObject);
        }
    }

    [Simulate]
    void TickMatch()
    {
        float dt = Match.deltaTime;
        int total = 0;
        int alive = 0;
        NetworkPlayer lastAlive = null;

        foreach (var p in FindAll<NetworkPlayer>())
        {
            total++;
            if (!p.isDead)
            {
                alive++;
                lastAlive = p;
            }
        }

        switch (phase)
        {
            case Phase.Lobby:
                if (total >= minPlayers && alive <= 1)
                {
                    phaseTimer += dt;
                    if (phaseTimer >= lobbyStartDelay)
                    {
                        phaseTimer = 0f;
                        isFirstRound = true;
                        foreach (var p in FindAll<NetworkPlayer>()) p.wins = 0;
                        EnterLoadingMap();
                    }
                }
                else
                {
                    phaseTimer = 0f;
                }
                break;

            case Phase.LoadingMap:
                phaseTimer += dt;
                if (phaseTimer >= mapLoadDelay)
                {
                    phaseTimer = 0f;
                    goShown = false;
                    phase = Phase.ReadyCountdown;

                    int idx = 0;
                    foreach (var p in FindAll<NetworkPlayer>())
                    {
                        p.matchIsLoading = false;
                        p.allowColorChange = false;
                        p.SetMovementState(false);
                        Vector3 sp = GetSpawnPoint(idx++);
                        p.Respawn(sp);
                    }
                    UpdateCrowns();
                    View(() => ShowReadyTitle());
                }
                break;

            case Phase.ReadyCountdown:
                phaseTimer += dt;
                if (!goShown && phaseTimer >= readyDelay)
                {
                    goShown = true;
                    foreach (var p in FindAll<NetworkPlayer>()) p.SetMovementState(true);
                    View(() => ShowGoTitle());
                }
                if (phaseTimer >= readyDelay + goTitleDelay)
                {
                    phaseTimer = 0f;
                    phase = Phase.Playing;
                    View(() =>
                    {
                        if (HUDManager.Instance != null) HUDManager.Instance.ClearTitle();
                    });
                }
                break;

            case Phase.Playing:
                if (total < minPlayers)
                {
                    EnterLobby();
                    return;
                }
                if (alive <= 1)
                {
                    phaseTimer = 0f;
                    phase = Phase.RoundEnd;
                    roundWinnerSlot = (alive == 1 && lastAlive != null) ? lastAlive.playerSlot : 0;
                    if (alive == 1 && lastAlive != null)
                    {
                        lastAlive.wins++;
                        int w = lastAlive.wins;
                        int slot = lastAlive.playerSlot;
                        UpdateCrowns();
                        View(() => ShowRoundWinnerTitle(slot, w));
                    }
                    else
                    {
                        View(() => ShowDrawTitle());
                    }
                }
                break;

            case Phase.RoundEnd:
                phaseTimer += dt;
                if (phaseTimer >= roundEndDelay)
                {
                    phaseTimer = 0f;
                    foreach (var p in FindAll<NetworkPlayer>())
                    {
                        if (!p.isDead && p.wins >= needToWin)
                        {
                            int winSlot = p.playerSlot;
                            phase = Phase.MatchOver;
                            View(() => ShowMatchWinnerTitle(winSlot));
                            return;
                        }
                    }
                    EnterLoadingMap();
                }
                break;

            case Phase.MatchOver:
                phaseTimer += dt;
                if (phaseTimer >= matchOverDelay)
                {
                    phaseTimer = 0f;
                    EnterLobby();
                }
                break;
        }
    }

    void EnterLoadingMap()
    {
        phase = Phase.LoadingMap;
        phaseTimer = 0f;

        int chosen = NextRandomInt(10000);
        if (chosen == lastMapIndex)
            chosen++;
        lastMapIndex = chosen;
        currentMapIndex = chosen;

        foreach (var p in FindAll<NetworkPlayer>())
        {
            p.matchIsLoading = true;
            p.SetMovementState(false);
        }

        int mapIdx = currentMapIndex;
        View(() => LoadMapByIndex(mapIdx));
    }

    void EnterLobby()
    {
        phase = Phase.Lobby;
        phaseTimer = 0f;
        isFirstRound = true;

        int idx = 0;
        foreach (var p in FindAll<NetworkPlayer>())
        {
            p.wins = 0;
            p.hasCrown = false;
            p.matchIsLoading = false;
            p.allowColorChange = true;
            p.SetMovementState(true);
            Vector3 sp = lobbySpawnPoints.Length > 0
                ? lobbySpawnPoints[idx % lobbySpawnPoints.Length]
                : Vector3.zero;
            p.Respawn(sp);
            idx++;
        }

        View(() =>
        {
            if (LobbyManager.Instance != null) LobbyManager.Instance.LoadLobbyMap();
            if (HUDManager.Instance != null)
            {
                HUDManager.Instance.ClearTitle();
                HUDManager.Instance.ShowTitle("PRESS ANY KEY TO JOIN", "KILL TO BEGIN", Color.white, Color.red, 300f, true);
            }
        });
    }

    void UpdateCrowns()
    {
        int maxWins = -1;
        foreach (var p in FindAll<NetworkPlayer>())
        {
            if (!p.isDead && p.wins > maxWins) maxWins = p.wins;
        }
        foreach (var p in FindAll<NetworkPlayer>())
        {
            p.hasCrown = !p.isDead && p.wins == maxWins && maxWins > 0;
        }
    }

    int NextRandomInt(int maxExclusive)
    {
        rngState = (rngState * 1103515245 + 12345) & 0x7fffffff;
        return rngState % maxExclusive;
    }

    Vector3 GetSpawnPoint(int index)
    {
        if (lobbySpawnPoints.Length > 0)
            return lobbySpawnPoints[index % lobbySpawnPoints.Length];
        return Vector3.zero;
    }

    List<string> GetAllMapNames()
    {
        var all = new List<string>();
        all.AddRange(SaveManager.GetAllDefaultMaps());
        all.AddRange(SaveManager.GetAllUsersMaps());
        all.Sort();
        return all;
    }

    void LoadMapByIndex(int index)
    {
        var allMaps = GetAllMapNames();
        if (allMaps.Count == 0 || index < 0) return;

        string mapName = allMaps[index % allMaps.Count];

        var data = SaveManager.LoadMap(mapName);
        if (data == null || MapManager.Instance == null || MapManager.Instance.MapTile == null) return;

        foreach (Transform child in MapManager.Instance.MapTile.transform)
            Destroy(child.gameObject);

        var placedBlocks = BlockLoader.LoadBlocks(data, MapManager.Instance.blockDatabase, MapManager.Instance.MapTile.transform);
        TileManager.RefreshAllTiles(placedBlocks);

        foreach (var block in placedBlocks)
        {
            if (block.type == BlockType.Spawn)
            {
                var sr = block.instance.GetComponent<SpriteRenderer>();
                if (sr != null) sr.enabled = false;
            }
        }

        if (HUDManager.Instance != null)
            HUDManager.Instance.ShowTitle("LOADING...", mapName, Color.white, Color.white);
    }

    void ShowReadyTitle()
    {
        if (HUDManager.Instance != null) HUDManager.Instance.ShowTitle("READY?", "", Color.white, Color.clear);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Two);
    }

    void ShowGoTitle()
    {
        if (HUDManager.Instance != null) HUDManager.Instance.ShowTitle("GO!", "", Color.green, Color.clear);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Three);
    }

    void ShowRoundWinnerTitle(int slot, int wins)
    {
        Color c = SkinManager.Instance != null ? SkinManager.Instance.GetPlayerColor(slot) : Color.white;
        if (HUDManager.Instance != null)
            HUDManager.Instance.ShowTitle($"PLAYER: {slot}", $"{wins} / {needToWin} FOR THE TROPHY!", c, Color.white);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Firework);
    }

    void ShowDrawTitle()
    {
        if (HUDManager.Instance != null) HUDManager.Instance.ShowTitle("DRAW!", "", Color.white, Color.clear);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Death);
    }

    void ShowMatchWinnerTitle(int slot)
    {
        Color c = SkinManager.Instance != null ? SkinManager.Instance.GetPlayerColor(slot) : Color.white;
        if (HUDManager.Instance != null)
            HUDManager.Instance.ShowTitle($"PLAYER: {slot}", "CONGRATULATIONS!", c, Color.white);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Firework);
    }
}
