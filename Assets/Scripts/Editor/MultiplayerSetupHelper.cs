#if UNITY_EDITOR
using PurrNet.Cheetah;
using PurrNet.Cheetah.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static class MultiplayerSetupHelper
{
    private const string BulletSrcPath = "Assets/Prefab/Player/Bullet.prefab";
    private const string BulletDstPath = "Assets/Prefab/Player/NetworkBullet.prefab";
    private const string PlayerSrcPath = "Assets/Prefab/Player/Player.prefab";
    private const string PlayerDstPath = "Assets/Prefab/Player/NetworkPlayer.prefab";
    private const string MapTilesPrefabPath = "Assets/Prefab/Single/MapTiles.prefab";
    private const string LobbyScenePath = "Assets/Scenes/Lobby.unity";

    [MenuItem("Tools/Pistol-Hand/Setup Multiplayer (Cheetah + Steam)")]
    public static void SetupAll()
    {
        NetworkBullet netBullet = CreateNetworkBulletPrefab();
        NetworkPlayer netPlayer = CreateNetworkPlayerPrefab(netBullet);
        ConfigureMapTilesPrefab();
        SetupLobbyScene(netPlayer);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MultiplayerSetup] Done: NetworkBullet.prefab, NetworkPlayer.prefab, MapTiles.prefab, and Lobby.unity configured for PurrNet Cheetah + Steamworks.");
    }

    private static void ConfigureMapTilesPrefab()
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(MapTilesPrefabPath);
        if (contents == null)
        {
            Debug.LogWarning($"[MultiplayerSetup] Missing prefab: {MapTilesPrefabPath}");
            return;
        }

        if (contents.GetComponent<UnityOnlyPhysics>() == null)
        {
            contents.AddComponent<UnityOnlyPhysics>();
            PrefabUtility.SaveAsPrefabAsset(contents, MapTilesPrefabPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static NetworkBullet CreateNetworkBulletPrefab()
    {
        GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(BulletSrcPath);
        if (src == null)
        {
            Debug.LogError($"[MultiplayerSetup] Missing source prefab: {BulletSrcPath}");
            return null;
        }

        GameObject clone = (GameObject)PrefabUtility.InstantiatePrefab(src);
        PrefabUtility.UnpackPrefabInstance(clone, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        var oldBullet = clone.GetComponent<Bullet>();
        if (oldBullet != null) Object.DestroyImmediate(oldBullet, true);

        var oldRb = clone.GetComponent<Rigidbody2D>();
        if (oldRb != null) Object.DestroyImmediate(oldRb, true);

        var netBullet = clone.GetComponent<NetworkBullet>() ?? clone.AddComponent<NetworkBullet>();
        netBullet.spriteRenderer = clone.GetComponent<SpriteRenderer>();
        netBullet.trailRenderer = clone.GetComponent<TrailRenderer>();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(clone, BulletDstPath);
        Object.DestroyImmediate(clone);
        return saved != null ? saved.GetComponent<NetworkBullet>() : null;
    }

    private static NetworkPlayer CreateNetworkPlayerPrefab(NetworkBullet netBulletPrefab)
    {
        GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerSrcPath);
        if (src == null)
        {
            Debug.LogError($"[MultiplayerSetup] Missing source prefab: {PlayerSrcPath}");
            return null;
        }

        GameObject clone = (GameObject)PrefabUtility.InstantiatePrefab(src);
        PrefabUtility.UnpackPrefabInstance(clone, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        var oldCtrl = clone.GetComponent<PlayersController>();
        var oldRb = clone.GetComponent<Rigidbody2D>();
        var oldInput = clone.GetComponent<PlayerInput>();

        var netPlayer = clone.GetComponent<NetworkPlayer>() ?? clone.AddComponent<NetworkPlayer>();
        netPlayer.projectilePrefab = netBulletPrefab;

        if (oldCtrl != null)
        {
            var so = new SerializedObject(oldCtrl);
            netPlayer.speed = ReadFloat(so, "_speed", netPlayer.speed);
            netPlayer.acceleration = ReadFloat(so, "_acceleration", netPlayer.acceleration);
            netPlayer.deceleration = ReadFloat(so, "_deceleration", netPlayer.deceleration);
            netPlayer.airControl = ReadFloat(so, "_airControl", netPlayer.airControl);
            netPlayer.jumpForce = ReadFloat(so, "_jump", netPlayer.jumpForce);
            netPlayer.gravityMultiplier = ReadFloat(so, "_gravityMultiplier", netPlayer.gravityMultiplier);
            netPlayer.maxFallSpeed = ReadFloat(so, "_maxFallSpeed", netPlayer.maxFallSpeed);
            netPlayer.coyoteTime = ReadFloat(so, "_coyoteTime", netPlayer.coyoteTime);
            netPlayer.jumpBufferTime = ReadFloat(so, "_jumpBufferTime", netPlayer.jumpBufferTime);
            netPlayer.hand = ReadRef<Transform>(so, "_hand");
            netPlayer.handSprite = ReadRef<SpriteRenderer>(so, "_handSprite");
            netPlayer.handSpeed = ReadFloat(so, "_handSpeed", netPlayer.handSpeed);
            netPlayer.handMaxDistance = ReadFloat(so, "_handMaxDistance", netPlayer.handMaxDistance);
            netPlayer.dashSpeed = ReadFloat(so, "_dashSpeed", netPlayer.dashSpeed);
            netPlayer.dashDuration = ReadFloat(so, "_dashDuration", netPlayer.dashDuration);
            netPlayer.dashCooldown = ReadFloat(so, "_dashCooldown", netPlayer.dashCooldown);
            netPlayer.shootPoint = ReadRef<Transform>(so, "_shootPoint");
            netPlayer.bulletSpeed = ReadFloat(so, "_bulletSpeed", netPlayer.bulletSpeed);
            netPlayer.reloadTime = ReadFloat(so, "_reloadTime", netPlayer.reloadTime);
            netPlayer.hitDistance = ReadFloat(so, "_hitDistance", netPlayer.hitDistance);
            netPlayer.pistolHitForce = ReadFloat(so, "_pistolHitForce", netPlayer.pistolHitForce);
            netPlayer.punchHitForce = ReadFloat(so, "_punchHitForce", netPlayer.punchHitForce);
            netPlayer.stunDuration = ReadFloat(so, "_stun", netPlayer.stunDuration);
            netPlayer.stunRotationSpeed = ReadFloat(so, "_stunRotationSpeed", netPlayer.stunRotationSpeed);
            netPlayer.groundCheck = ReadRef<Transform>(so, "_groundCheck");
            netPlayer.groundLayer = ReadLayerMask(so, "_groundLayer");
            netPlayer.dashTrail = ReadRef<TrailRenderer>(so, "_dashTrail");
            netPlayer.blastPrefab = ReadRef<GameObject>(so, "_blastPrefab");
            netPlayer.crownSprite = oldCtrl.CrownSprite;
            netPlayer.animator = ReadRef<Animator>(so, "_animator");
            netPlayer.handAnimator = ReadRef<Animator>(so, "_handAnimator");
            netPlayer.maxScreenHeight = ReadInt(so, "maxScreenHeight", netPlayer.maxScreenHeight);
        }

        netPlayer.spriteRender = clone.GetComponentInChildren<SpriteRenderer>();

        float mass = oldRb != null ? oldRb.mass : 1f;
        float gravityScale = oldRb != null ? oldRb.gravityScale : 1f;
        float linearDamping = oldRb != null ? oldRb.linearDamping : 0f;
        float angularDamping = oldRb != null ? oldRb.angularDamping : 0.05f;
        RigidbodyConstraints2D constraints = oldRb != null ? oldRb.constraints : RigidbodyConstraints2D.FreezeRotation;

        if (oldCtrl != null) Object.DestroyImmediate(oldCtrl, true);
        if (oldInput != null) Object.DestroyImmediate(oldInput, true);
        if (oldRb != null) Object.DestroyImmediate(oldRb, true);

        var purrRb = clone.GetComponent<PurrRigidbody2D>() ?? clone.AddComponent<PurrRigidbody2D>();
        purrRb.mass = mass;
        purrRb.gravityScale = gravityScale;
        purrRb.linearDamping = linearDamping;
        purrRb.angularDamping = angularDamping;
        purrRb.constraints = constraints;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(clone, PlayerDstPath);
        Object.DestroyImmediate(clone);
        return saved != null ? saved.GetComponent<NetworkPlayer>() : null;
    }

    private static void SetupLobbyScene(NetworkPlayer netPlayerPrefab)
    {
        Scene scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
        GameObject root = GameObject.Find("NetworkManagers");
        if (root == null)
        {
            root = new GameObject("NetworkManagers");
        }

        var runner = root.GetComponent<PurrRunner>() ?? root.AddComponent<PurrRunner>();
        runner.hostingMode = PurrHostingMode.Consensus;
        runner.startServerFlags = PurrStartFlags.None;
        runner.startClientFlags = PurrStartFlags.None;
        runner.runInBackground = true;

        if (root.GetComponent<SteamManager>() == null)
            root.AddComponent<SteamManager>();

        if (root.GetComponent<SteamLobbyManager>() == null)
            root.AddComponent<SteamLobbyManager>();

        var matchCtrl = root.GetComponent<NetworkMatchController>() ?? root.AddComponent<NetworkMatchController>();
        if (netPlayerPrefab != null)
            matchCtrl.playerPrefab = netPlayerPrefab;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static float ReadFloat(SerializedObject so, string prop, float fallback)
    {
        var p = so.FindProperty(prop);
        return p != null ? p.floatValue : fallback;
    }

    private static int ReadInt(SerializedObject so, string prop, int fallback)
    {
        var p = so.FindProperty(prop);
        return p != null ? p.intValue : fallback;
    }

    private static T ReadRef<T>(SerializedObject so, string prop) where T : Object
    {
        var p = so.FindProperty(prop);
        return p != null ? p.objectReferenceValue as T : null;
    }

    private static LayerMask ReadLayerMask(SerializedObject so, string prop)
    {
        var p = so.FindProperty(prop);
        return p != null ? p.intValue : 0;
    }
}
#endif
