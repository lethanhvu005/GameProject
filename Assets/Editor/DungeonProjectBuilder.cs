using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using DungeonEscape;

public static class DungeonProjectBuilder
{
    const string ResourcesPath = "Assets/Resources/";
    [MenuItem("Dungeon Escape/1. Generate project assets and scenes")]
    public static void Setup()
    {
        foreach (string dir in new[] { "Art", "Audio", "Prefabs", "Weapons" }) Directory.CreateDirectory(ResourcesPath + dir);
        foreach (string dir in new[] { "Scenes", "Animations", "Materials", "Tiles", "Prefabs/Player", "Prefabs/Enemies", "Prefabs/Weapons", "Prefabs/Items", "Prefabs/UI" }) Directory.CreateDirectory("Assets/" + dir);
        Configure(); DungeonArt.Generate(); DungeonAudio.Generate(); AssetDatabase.Refresh();
        foreach (string file in Directory.GetFiles(ResourcesPath + "Art", "*.png"))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(file.Replace('\\', '/'));
            importer.textureType = TextureImporterType.Sprite; importer.spritePixelsPerUnit = 32;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point; importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true; importer.mipmapEnabled = false; importer.SaveAndReimport();
        }
        CreateWeapons(); CreatePlayer();
        for (int i = 0; i < 5; i++) CreateEnemy((EnemyKind)i);
        CreatePickups(); CreateScene("MainMenu"); CreateScene("Game");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true), new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true) };
        AssetDatabase.SaveAssets(); Validate();
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        Debug.Log("DUNGEON_PROJECT_GENERATED");
    }
    static void Configure()
    {
        PlayerSettings.companyName = "Dungeon Escape Studio"; PlayerSettings.productName = "Dungeon Escape";
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.runInBackground = true;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var input = settings.FindProperty("activeInputHandler"); if (input != null) input.intValue = 0;
        settings.ApplyModifiedPropertiesWithoutUndo();
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        string[] layers = { "Player", "Enemy", "Bullet", "EnemyBullet", "Wall", "Item", "Interactable", "Destructible" };
        for (int i = 0; i < layers.Length; i++) tags.FindProperty("layers").GetArrayElementAtIndex(i + 8).stringValue = layers[i];
        tags.ApplyModifiedPropertiesWithoutUndo();
        Physics2D.gravity = Vector2.zero;
        Physics2D.IgnoreLayerCollision(9, 9, true);
        for (int i = 0; i < 32; i++) { Physics2D.IgnoreLayerCollision(10, i, true); Physics2D.IgnoreLayerCollision(11, i, true); }
        Physics2D.IgnoreLayerCollision(13, 9, true); Physics2D.IgnoreLayerCollision(13, 13, true);
        QualitySettings.vSyncCount = 1;
    }
    static Sprite Art(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(ResourcesPath + "Art/" + name + ".png");
    static void CreateWeapons()
    {
        string[] names = { "Pistol", "SMG", "Shotgun" }; int[] damage = { 20, 10, 12 }, magazine = { 12, 30, 6 };
        float[] interval = { .28f, .085f, .75f }, reload = { 1.5f, 2, 2.5f };
        for (int i = 0; i < 3; i++)
        {
            string path = ResourcesPath + "Weapons/" + names[i] + ".asset";
            Weapon w = AssetDatabase.LoadAssetAtPath<Weapon>(path);
            if (!w) { w = ScriptableObject.CreateInstance<Weapon>(); AssetDatabase.CreateAsset(w, path); }
            w.Title = names[i]; w.Damage = damage[i]; w.Magazine = magazine[i]; w.FireInterval = interval[i]; w.ReloadSeconds = reload[i];
            w.Pellets = i == 2 ? 6 : 1; w.Spread = i == 2 ? 14 : 0; w.Sprite = Art(names[i].ToLower()); EditorUtility.SetDirty(w);
        }
    }
    static GameObject Actor(string name, string art, string layer, float scale = 1)
    {
        var go = new GameObject(name); go.layer = LayerMask.NameToLayer(layer);
        var body = go.AddComponent<Rigidbody2D>(); body.gravityScale = 0; body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate; body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var collider = go.AddComponent<CircleCollider2D>(); collider.radius = .3f * scale;
        var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Materials/NoFriction.physicsMaterial2D");
        if (!material) { material = new PhysicsMaterial2D("No Friction") { friction = 0, bounciness = 0 }; AssetDatabase.CreateAsset(material, "Assets/Materials/NoFriction.physicsMaterial2D"); }
        collider.sharedMaterial = material;
        var shadow = new GameObject("Shadow"); shadow.transform.SetParent(go.transform, false); shadow.transform.localPosition = new Vector3(0, -.35f * scale, 0);
        shadow.transform.localScale = new Vector3(scale, scale * .4f, 1);
        var sr = shadow.AddComponent<SpriteRenderer>(); sr.sprite = Art("glow"); sr.color = new Color(0, 0, 0, .65f); sr.sortingOrder = 9;
        var visualRoot = new GameObject("Sprite rig"); visualRoot.transform.SetParent(go.transform, false); visualRoot.transform.localScale = Vector3.one * scale;
        var bodySprite = new GameObject("Body"); bodySprite.transform.SetParent(visualRoot.transform, false);
        sr = bodySprite.AddComponent<SpriteRenderer>(); sr.sprite = Art(art + "_0"); sr.sortingOrder = 15;
        var visual = go.AddComponent<ActorVisual>(); visual.ArtName = art; visual.Body = bodySprite.transform;
        return go;
    }
    static void SavePrefab(GameObject go, string name, string mirror)
    {
        PrefabUtility.SaveAsPrefabAsset(go, ResourcesPath + "Prefabs/" + name + ".prefab");
        if (!string.IsNullOrEmpty(mirror)) PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/" + mirror + "/" + name + ".prefab");
        UnityEngine.Object.DestroyImmediate(go);
    }
    static void CreatePlayer()
    {
        var go = Actor("Vanguard", "hero", "Player", 1.4f);
        go.tag = "Player"; go.AddComponent<PlayerMovement>(); go.AddComponent<PlayerDash>(); go.AddComponent<PlayerHealth>();
        var gun = new GameObject("Weapon pivot"); gun.transform.SetParent(go.transform, false);
        var sr = gun.AddComponent<SpriteRenderer>(); sr.sprite = Art("pistol"); sr.sortingOrder = 20;
        go.AddComponent<PlayerAim>().Gun = gun.transform;
        var manager = go.AddComponent<WeaponManager>(); manager.Weapons = new Weapon[3];
        string[] names = { "Pistol", "SMG", "Shotgun" };
        for (int i = 0; i < 3; i++) manager.Weapons[i] = AssetDatabase.LoadAssetAtPath<Weapon>(ResourcesPath + "Weapons/" + names[i] + ".asset");
        go.AddComponent<PlayerShooting>(); SavePrefab(go, "Player", "Player");
    }
    static void CreateEnemy(EnemyKind kind)
    {
        int i = (int)kind;
        string[] art = { "skeleton", "bat", "orc", "archer", "guardian" };
        var go = Actor(kind.ToString(), art[i], "Enemy", i == 4 ? 2.8f : (i == 2 ? 1.8f : 1.3f));
        var health = i == 4 ? (EnemyHealth)go.AddComponent<BossHealth>() : go.AddComponent<EnemyHealth>();
        health.Kind = kind; health.MaxHealth = new[] { 50, 30, 150, 60, 2000 }[i];
        health.ScoreValue = new[] { 100, 150, 300, 250, 5000 }[i]; health.MinCoins = new[] { 1, 1, 3, 2, 50 }[i]; health.MaxCoins = new[] { 3, 2, 5, 4, 50 }[i];
        var ai = go.AddComponent<EnemyAI>(); ai.Speed = new[] { 2.5f, 4, 1.5f, 2, 1.8f }[i]; ai.AttackDistance = i == 4 ? 1.4f : .95f;
        var attack = go.AddComponent<EnemyAttack>(); attack.Damage = new[] { 10, 10, 25, 15, 25 }[i];
        if (i == 3) go.AddComponent<EnemyArcher>(); if (i == 4) go.AddComponent<BossController>();
        SavePrefab(go, kind.ToString(), "Enemies");
    }
    static void CreatePickups()
    {
        for (int i = 0; i < 3; i++)
        {
            PickupType type = (PickupType)i; var go = new GameObject(type.ToString()); go.layer = LayerMask.NameToLayer("Item");
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = Art(type.ToString().ToLower()); sr.sortingOrder = 10;
            go.AddComponent<CircleCollider2D>().isTrigger = true; go.GetComponent<CircleCollider2D>().radius = .4f;
            Pickup pickup = i == 0 ? (Pickup)go.AddComponent<Coin>() : i == 1 ? (Pickup)go.AddComponent<HealthPotion>() : go.AddComponent<AmmoPickup>(); pickup.Type = type;
            SavePrefab(go, type.ToString(), "Items");
        }
    }
    static void CreateScene(string name)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera"); camera.tag = "MainCamera";
        var cam = camera.AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 11.2f;
        cam.backgroundColor = new Color(.035f, .04f, .065f); cam.clearFlags = CameraClearFlags.SolidColor;
        camera.transform.position = new Vector3(0, 0, -10); camera.AddComponent<AudioListener>(); camera.AddComponent<CameraFollow>();
        var systems = new GameObject("Dungeon Systems"); systems.AddComponent<ScoreManager>(); systems.AddComponent<EnemySpawner>();
        systems.AddComponent<RoomManager>(); systems.AddComponent<ShopManager>(); systems.AddComponent<AudioManager>();
        systems.AddComponent<UIManager>(); systems.AddComponent<PauseManager>(); systems.AddComponent<GameManager>();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/" + name + ".unity");
    }
    [MenuItem("Dungeon Escape/2. Validate project")]
    public static void Validate()
    {
        foreach (string name in new[] { "Player", "Skeleton", "Bat", "Orc", "Archer", "Guardian", "Coin", "Health", "Ammo" })
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ResourcesPath + "Prefabs/" + name + ".prefab");
            if (!prefab) throw new Exception("Missing prefab " + name);
            foreach (var transform in prefab.GetComponentsInChildren<Transform>())
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject) > 0) throw new Exception("Missing script: " + name);
        }
        foreach (string name in new[] { "Pistol", "SMG", "Shotgun" })
            if (!AssetDatabase.LoadAssetAtPath<Weapon>(ResourcesPath + "Weapons/" + name + ".asset")) throw new Exception("Missing weapon");
        if (EditorBuildSettings.scenes.Length != 2) throw new Exception("Scene list invalid");
        Debug.Log("DUNGEON_STATIC_VALIDATION_SUCCESS");
    }
    [MenuItem("Dungeon Escape/3. Build Windows x64")]
    public static void BuildWindows()
    {
        Validate(); Directory.CreateDirectory("Builds/Windows");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Game.unity" },
            locationPathName = "Builds/Windows/DungeonEscape.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Windows build failed: " + report.summary.result);
        Debug.Log("DUNGEON_WINDOWS_BUILD_SUCCESS");
    }
    public static void SetupAndBuild() { Setup(); BuildWindows(); }
}
