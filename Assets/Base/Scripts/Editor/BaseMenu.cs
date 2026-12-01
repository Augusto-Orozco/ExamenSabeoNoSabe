using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Menú "Base" en la barra de arriba de Unity. Crea objetos y escenas ya armados y conectados con los scripts de la base.
/// Todo se puede deshacer con Ctrl+Z.
/// </summary>
public static class BaseMenu
{
    const string BaseFolder = "Assets/Base";
    const string SpritesFolder = "Assets/Base/Sprites";
    const string PrefabsFolder = "Assets/Base/Prefabs";
    const string MaterialsFolder = "Assets/Base/Materials";

    static readonly Color Blue = new Color(0.2f, 0.6f, 1f);
    static readonly Color Red = new Color(0.9f, 0.25f, 0.25f);
    static readonly Color Green = new Color(0.3f, 0.85f, 0.4f);
    static readonly Color Yellow = new Color(1f, 0.85f, 0.1f);
    static readonly Color Gray = new Color(0.35f, 0.35f, 0.4f);

    // =====================================================================
    // ESCENAS COMPLETAS
    // =====================================================================

    [MenuItem("Base/Escena completa/Plataformas 2D", false, 0)]
    static void FullPlatformer2D()
    {
        if (!EnsureTMP()) return;
        Setup2DCamera();
        CreateGround2D("Suelo", new Vector3(0f, -4f, 0f), new Vector2(30f, 1f));
        CreateGround2D("Plataforma", new Vector3(4f, -1f, 0f), new Vector2(4f, 0.5f));
        CreateGround2D("Plataforma", new Vector3(-4f, 1.5f, 0f), new Vector2(4f, 0.5f));
        CreateCoin2D(new Vector3(4f, 0f, 0f));
        CreateCoin2D(new Vector3(-4f, 2.5f, 0f));
        CreateCoin2D(new Vector3(9f, -3f, 0f));
        CreateEnemy2D(new Vector3(10f, -3f, 0f));
        CreateCheckpoint2D(new Vector3(0f, -2.75f, 0f));
        CreateKillZone2D(new Vector3(0f, -12f, 0f), new Vector2(200f, 2f));
        GameObject player = CreatePlayer2D(new Vector3(-10f, -2.5f, 0f));
        CreateGameManagerWithUI();
        Selection.activeGameObject = player;
    }

    [MenuItem("Base/Escena completa/Top-Down 2D", false, 1)]
    static void FullTopDown2D()
    {
        if (!EnsureTMP()) return;
        Setup2DCamera();
        Camera.main.backgroundColor = new Color(0.25f, 0.5f, 0.3f);
        CreateGround2D("Pared", new Vector3(0f, 6f, 0f), new Vector2(24f, 1f));
        CreateGround2D("Pared", new Vector3(0f, -6f, 0f), new Vector2(24f, 1f));
        CreateGround2D("Pared", new Vector3(-12f, 0f, 0f), new Vector2(1f, 13f));
        CreateGround2D("Pared", new Vector3(12f, 0f, 0f), new Vector2(1f, 13f));
        for (int i = 0; i < 5; i++) CreateCoin2D(new Vector3(-8f + i * 4f, Random.Range(-4f, 4f), 0f));
        GameObject player = CreatePlayerTopDown(Vector3.zero);
        CreateGameManagerWithUI();
        Selection.activeGameObject = player;
    }

    [MenuItem("Base/Escena completa/Lluvia de objetos 2D (esquivar)", false, 2)]
    static void FullDodge2D()
    {
        if (!EnsureTMP()) return;
        Setup2DCamera();
        CameraFollow follow = Camera.main.GetComponent<CameraFollow>();
        follow.followX = false;
        follow.followY = false;
        CreateGround2D("Suelo", new Vector3(0f, -5f, 0f), new Vector2(30f, 1f));
        CreateGround2D("Pared", new Vector3(-11f, 0f, 0f), new Vector2(1f, 12f));
        CreateGround2D("Pared", new Vector3(11f, 0f, 0f), new Vector2(1f, 12f));
        GameObject player = CreatePlayer2D(new Vector3(0f, -4f, 0f));
        player.GetComponent<Health>().playerDeathAction = Health.PlayerDeathAction.GameOver;
        CreateFallingSpawner2D();
        CreateGameManagerWithUI();
        Timer t = CreateTimerUI();
        t.mode = Timer.Mode.Cronometro;
        t.duration = 0f;
        Selection.activeGameObject = player;
        Debug.Log("[Base] Tip: para dar puntos por tiempo sobrevivido conecta el onSecond del Timer → GameManager.AddScore.");
    }

    [MenuItem("Base/Escena completa/Tercera persona 3D", false, 20)]
    static void FullThirdPerson3D()
    {
        if (!EnsureTMP()) return;
        CreateFloor3D();
        CreateBox3D(new Vector3(4f, 0.5f, 4f), Vector3.one);
        CreateBox3D(new Vector3(-5f, 1f, 6f), new Vector3(2f, 2f, 2f));
        CreateBox3D(new Vector3(6f, 0.25f, -3f), new Vector3(3f, 0.5f, 3f));
        CreateCoin3D(new Vector3(4f, 1.5f, 4f));
        CreateCoin3D(new Vector3(-3f, 1f, -3f));
        CreateCoin3D(new Vector3(8f, 1f, 8f));
        CreateEnemy3D(new Vector3(10f, 0.5f, 10f));
        GameObject player = CreatePlayerThirdPerson(new Vector3(0f, 1.1f, 0f));
        CreateGameManagerWithUI();
        Selection.activeGameObject = player;
    }

    [MenuItem("Base/Escena completa/Primera persona 3D (FPS)", false, 21)]
    static void FullFirstPerson3D()
    {
        if (!EnsureTMP()) return;
        CreateFloor3D();
        CreateBox3D(new Vector3(4f, 0.5f, 6f), Vector3.one);
        CreateBox3D(new Vector3(-5f, 1f, 8f), new Vector3(2f, 2f, 2f));
        CreateCoin3D(new Vector3(0f, 1f, 5f));
        CreateCoin3D(new Vector3(-6f, 1f, -4f));
        CreateEnemy3D(new Vector3(10f, 0.5f, 10f));
        GameObject player = CreatePlayerFPS(new Vector3(0f, 1.1f, 0f));
        AddShooter3D(player);
        CreateGameManagerWithUI();
        Selection.activeGameObject = player;
    }

    // =====================================================================
    // 2D
    // =====================================================================

    [MenuItem("Base/2D/Preparar cámara 2D", false, 100)]
    static void MenuSetup2DCamera() => Setup2DCamera();

    [MenuItem("Base/2D/Jugador plataformas", false, 101)]
    static void MenuPlayer2D() => Selection.activeGameObject = CreatePlayer2D(Vector3.zero);

    [MenuItem("Base/2D/Jugador top-down", false, 102)]
    static void MenuPlayerTopDown() => Selection.activeGameObject = CreatePlayerTopDown(Vector3.zero);

    [MenuItem("Base/2D/Suelo o plataforma", false, 103)]
    static void MenuGround2D() => Selection.activeGameObject = CreateGround2D("Plataforma", new Vector3(0f, -3f, 0f), new Vector2(6f, 1f));

    [MenuItem("Base/2D/Moneda", false, 104)]
    static void MenuCoin2D() => Selection.activeGameObject = CreateCoin2D(Vector3.zero);

    [MenuItem("Base/2D/Enemigo que patrulla", false, 105)]
    static void MenuEnemy2D() => Selection.activeGameObject = CreateEnemy2D(Vector3.zero);

    [MenuItem("Base/2D/Checkpoint", false, 106)]
    static void MenuCheckpoint2D() => Selection.activeGameObject = CreateCheckpoint2D(Vector3.zero);

    [MenuItem("Base/2D/Zona de muerte (vacío)", false, 107)]
    static void MenuKillZone2D() => Selection.activeGameObject = CreateKillZone2D(new Vector3(0f, -12f, 0f), new Vector2(200f, 2f));

    [MenuItem("Base/2D/Meta (ganar)", false, 108)]
    static void MenuGoal2D()
    {
        GameObject go = NewSprite("Meta", Square(), Green, Vector3.zero, new Vector3(1f, 2f, 1f));
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        Collectible c = go.AddComponent<Collectible>();
        c.points = 0;
        c.winOnCollect = true;
        Selection.activeGameObject = go;
    }

    [MenuItem("Base/2D/Spawner de objetos que caen", false, 109)]
    static void MenuFallingSpawner() => Selection.activeGameObject = CreateFallingSpawner2D();

    [MenuItem("Base/2D/Agregar disparo al seleccionado", false, 120)]
    static void MenuAddShooter2D()
    {
        GameObject go = Selection.activeGameObject;
        if (go == null) { EditorUtility.DisplayDialog("Base", "Selecciona primero al jugador.", "Ok"); return; }

        GameObject fp = new GameObject("FirePoint");
        Undo.RegisterCreatedObjectUndo(fp, "FirePoint");
        fp.transform.SetParent(go.transform, false);
        fp.transform.localPosition = new Vector3(0.6f, 0f, 0f);

        Shooter s = Undo.AddComponent<Shooter>(go);
        s.firePoint = fp.transform;
        s.is2D = true;
        s.projectilePrefab = Bullet2DPrefab();
    }

    // =====================================================================
    // 3D
    // =====================================================================

    [MenuItem("Base/3D/Jugador tercera persona + cámara", false, 200)]
    static void MenuPlayerTPS() => Selection.activeGameObject = CreatePlayerThirdPerson(new Vector3(0f, 1.1f, 0f));

    [MenuItem("Base/3D/Jugador primera persona (FPS)", false, 201)]
    static void MenuPlayerFPS() => Selection.activeGameObject = CreatePlayerFPS(new Vector3(0f, 1.1f, 0f));

    [MenuItem("Base/3D/Piso", false, 202)]
    static void MenuFloor3D() => Selection.activeGameObject = CreateFloor3D();

    [MenuItem("Base/3D/Moneda", false, 203)]
    static void MenuCoin3D() => Selection.activeGameObject = CreateCoin3D(new Vector3(0f, 1f, 0f));

    [MenuItem("Base/3D/Enemigo que persigue", false, 204)]
    static void MenuEnemy3D() => Selection.activeGameObject = CreateEnemy3D(new Vector3(5f, 0.5f, 5f));

    [MenuItem("Base/3D/Agregar disparo al seleccionado", false, 220)]
    static void MenuAddShooter3D()
    {
        GameObject go = Selection.activeGameObject;
        if (go == null) { EditorUtility.DisplayDialog("Base", "Selecciona primero al jugador.", "Ok"); return; }
        AddShooter3D(go);
    }

    // =====================================================================
    // UI, MANAGERS, OTROS
    // =====================================================================

    [MenuItem("Base/UI/Game Manager + HUD + Pausa + Game Over + Victoria", false, 300)]
    static void MenuGameManager() { if (EnsureTMP()) CreateGameManagerWithUI(); }

    [MenuItem("Base/UI/Menú principal", false, 301)]
    static void MenuMainMenu() { if (EnsureTMP()) CreateMainMenu(); }

    [MenuItem("Base/UI/Timer en pantalla", false, 302)]
    static void MenuTimer() { if (EnsureTMP()) Selection.activeGameObject = CreateTimerUI().gameObject; }

    [MenuItem("Base/UI/Caja de diálogo", false, 303)]
    static void MenuDialogue() { if (EnsureTMP()) Selection.activeGameObject = CreateDialogueBox().gameObject; }

    [MenuItem("Base/UI/Barra de vida del jugador", false, 304)]
    static void MenuHealthBar() => CreateHealthBar();

    [MenuItem("Base/Audio Manager", false, 400)]
    static void MenuAudioManager()
    {
        GameObject go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
        Register(go, "AudioManager");
        Selection.activeGameObject = go;
    }

    [MenuItem("Base/Spawner vacío", false, 401)]
    static void MenuSpawner()
    {
        GameObject go = new GameObject("Spawner");
        go.AddComponent<Spawner>();
        Register(go, "Spawner");
        Selection.activeGameObject = go;
    }

    [MenuItem("Base/Agregar escena actual al Build", false, 500)]
    static void AddSceneToBuild()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path))
        {
            EditorUtility.DisplayDialog("Base", "Guarda la escena primero (Ctrl+S).", "Ok");
            return;
        }
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (list.Exists(s => s.path == scene.path))
        {
            Debug.Log($"[Base] '{scene.name}' ya está en el Build (índice {list.FindIndex(s => s.path == scene.path)}).");
            return;
        }
        list.Add(new EditorBuildSettingsScene(scene.path, true));
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log($"[Base] '{scene.name}' agregada al Build con índice {list.Count - 1}.");
    }

    // =====================================================================
    // CREADORES 2D
    // =====================================================================

    static Camera Setup2DCamera()
    {
        Camera cam = GetOrCreateMainCamera();
        Undo.RecordObject(cam, "Cámara 2D");
        Undo.RecordObject(cam.transform, "Cámara 2D");
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.transform.SetPositionAndRotation(new Vector3(0f, 0f, -10f), Quaternion.identity);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.45f, 0.7f, 0.95f);
        RemoveComponent<ThirdPersonCamera>(cam.gameObject);
        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = Undo.AddComponent<CameraFollow>(cam.gameObject);
        follow.useInitialOffset = false;
        follow.offset = new Vector3(0f, 1f, -10f);
        if (cam.GetComponent<CameraShake>() == null) Undo.AddComponent<CameraShake>(cam.gameObject);
        return cam;
    }

    static GameObject CreatePlayer2D(Vector3 pos)
    {
        GameObject go = NewSprite("Player", Square(), Blue, pos, Vector3.one);
        go.tag = "Player";
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.sharedMaterial = NoFriction();
        go.AddComponent<PlayerMovement2D>();
        Health h = go.AddComponent<Health>();
        h.isPlayer = true;
        h.invulnerabilityTime = 1f;
        h.shakeCameraOnHit = true;
        AssignCameraTarget(go.transform);
        return go;
    }

    static GameObject CreatePlayerTopDown(Vector3 pos)
    {
        GameObject go = NewSprite("Player", Square(), Blue, pos, new Vector3(0.9f, 0.9f, 1f));
        go.tag = "Player";
        go.AddComponent<Rigidbody2D>();
        go.AddComponent<BoxCollider2D>().sharedMaterial = NoFriction();
        go.AddComponent<TopDownMovement2D>();
        Health h = go.AddComponent<Health>();
        h.isPlayer = true;
        h.invulnerabilityTime = 1f;
        AssignCameraTarget(go.transform);
        return go;
    }

    static GameObject CreateGround2D(string name, Vector3 pos, Vector2 size)
    {
        GameObject go = NewSprite(name, Square(), Gray, pos, new Vector3(size.x, size.y, 1f));
        go.AddComponent<BoxCollider2D>();
        return go;
    }

    static GameObject CreateCoin2D(Vector3 pos)
    {
        GameObject go = NewSprite("Moneda", Circle(), Yellow, pos, new Vector3(0.5f, 0.5f, 1f));
        go.AddComponent<CircleCollider2D>().isTrigger = true;
        go.AddComponent<Collectible>();
        SimpleMotion m = go.AddComponent<SimpleMotion>();
        m.bob = true;
        m.bobHeight = 0.15f;
        return go;
    }

    static GameObject CreateEnemy2D(Vector3 pos)
    {
        GameObject go = NewSprite("Enemigo", Square(), Red, pos, Vector3.one);
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        Patrol p = go.AddComponent<Patrol>();
        p.offset = new Vector3(4f, 0f, 0f);
        DamageDealer d = go.AddComponent<DamageDealer>();
        d.knockbackForce = 8f;
        d.killableByStomp = true;
        Health h = go.AddComponent<Health>();
        h.maxHealth = 1f;
        h.scoreOnDeath = 5;
        return go;
    }

    static GameObject CreateCheckpoint2D(Vector3 pos)
    {
        GameObject go = NewSprite("Checkpoint", Square(), Green, pos, new Vector3(0.3f, 1.5f, 1f));
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        go.AddComponent<Checkpoint>();
        return go;
    }

    static GameObject CreateKillZone2D(Vector3 pos, Vector2 size)
    {
        GameObject go = new GameObject("KillZone");
        go.transform.position = pos;
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = size;
        go.AddComponent<KillZone>();
        Register(go, "KillZone");
        return go;
    }

    static GameObject CreateFallingSpawner2D()
    {
        GameObject go = new GameObject("Spawner (cae del cielo)");
        go.transform.position = new Vector3(0f, 8f, 0f);
        Spawner s = go.AddComponent<Spawner>();
        s.prefabs = new[] { FallingObjectPrefab() };
        s.area = Spawner.SpawnArea.Caja;
        s.boxSize = new Vector3(18f, 0f, 0f);
        s.minInterval = 0.6f;
        s.maxInterval = 1.2f;
        s.intervalMultiplier = 0.98f;
        s.minIntervalLimit = 0.2f;
        Register(go, "Spawner");
        return go;
    }

    // ----- Prefabs 2D -----

    static GameObject Bullet2DPrefab() => GetOrCreatePrefab("Bala2D", () =>
    {
        GameObject go = new GameObject("Bala2D");
        go.transform.localScale = new Vector3(0.25f, 0.25f, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Circle();
        sr.color = Yellow;
        go.AddComponent<CircleCollider2D>().isTrigger = true;
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        Projectile p = go.AddComponent<Projectile>();
        p.ignoreTag = "Player";
        return go;
    });

    static GameObject FallingObjectPrefab() => GetOrCreatePrefab("ObjetoQueCae2D", () =>
    {
        GameObject go = new GameObject("ObjetoQueCae2D");
        go.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Circle();
        sr.color = new Color(0.8f, 0.35f, 0.2f);
        go.AddComponent<CircleCollider2D>().isTrigger = true;
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0.5f;
        DamageDealer d = go.AddComponent<DamageDealer>();
        d.destroyOnHit = true;
        AutoDestroy a = go.AddComponent<AutoDestroy>();
        a.lifetime = 10f;
        a.destroyBelowY = true;
        a.minY = -15f;
        RandomizeOnStart r = go.AddComponent<RandomizeOnStart>();
        r.randomScale = true;
        r.minScale = 0.7f;
        r.maxScale = 1.4f;
        return go;
    });

    // =====================================================================
    // CREADORES 3D
    // =====================================================================

    static GameObject CreateFloor3D()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Plane);
        go.name = "Piso";
        go.transform.localScale = new Vector3(5f, 1f, 5f);
        go.GetComponent<Renderer>().sharedMaterial = Mat("Piso", new Color(0.4f, 0.45f, 0.4f));
        Register(go, "Piso");
        return go;
    }

    static GameObject CreateBox3D(Vector3 pos, Vector3 scale)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Caja";
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = Mat("Caja", Gray);
        Register(go, "Caja");
        return go;
    }

    static GameObject CreateCoin3D(Vector3 pos)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Moneda";
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * 0.5f;
        go.GetComponent<Renderer>().sharedMaterial = Mat("Moneda", Yellow);
        go.GetComponent<SphereCollider>().isTrigger = true;
        go.AddComponent<Collectible>();
        SimpleMotion m = go.AddComponent<SimpleMotion>();
        m.bob = true;
        m.bobHeight = 0.2f;
        Register(go, "Moneda");
        return go;
    }

    static GameObject CreateEnemy3D(Vector3 pos)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Enemigo";
        go.transform.position = pos;
        go.GetComponent<Renderer>().sharedMaterial = Mat("Enemigo", Red);
        go.GetComponent<BoxCollider>().isTrigger = true;
        Rigidbody rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        ChaseTarget c = go.AddComponent<ChaseTarget>();
        c.is2D = false;
        c.speed = 2.5f;
        DamageDealer d = go.AddComponent<DamageDealer>();
        d.continuous = true;
        d.damageInterval = 1f;
        Health h = go.AddComponent<Health>();
        h.maxHealth = 3f;
        h.scoreOnDeath = 10;
        Register(go, "Enemigo");
        return go;
    }

    static GameObject CreatePlayerBody3D(Vector3 pos)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Player";
        go.tag = "Player";
        go.transform.position = pos;
        Object.DestroyImmediate(go.GetComponent<CapsuleCollider>());
        go.GetComponent<Renderer>().sharedMaterial = Mat("Jugador", Blue);

        CharacterController cc = go.AddComponent<CharacterController>();
        cc.center = Vector3.zero;
        cc.height = 2f;
        cc.radius = 0.5f;

        // "Nariz" para ver hacia dónde mira
        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
        nose.name = "Frente";
        Object.DestroyImmediate(nose.GetComponent<BoxCollider>());
        nose.transform.SetParent(go.transform, false);
        nose.transform.localPosition = new Vector3(0f, 0.5f, 0.5f);
        nose.transform.localScale = new Vector3(0.3f, 0.2f, 0.3f);
        nose.GetComponent<Renderer>().sharedMaterial = Mat("Caja", Gray);

        Health h = go.AddComponent<Health>();
        h.isPlayer = true;
        h.invulnerabilityTime = 1f;
        h.blinkWhenHit = true;
        return go;
    }

    static GameObject CreatePlayerThirdPerson(Vector3 pos)
    {
        GameObject go = CreatePlayerBody3D(pos);
        go.AddComponent<PlayerMovement3D>();
        Register(go, "Jugador 3D");

        Camera cam = GetOrCreateMainCamera();
        Undo.SetTransformParent(cam.transform, null, "Cámara");
        Undo.RecordObject(cam, "Cámara");
        cam.orthographic = false;
        cam.clearFlags = CameraClearFlags.Skybox;
        RemoveComponent<CameraFollow>(cam.gameObject);
        RemoveComponent<FirstPersonController>(cam.gameObject);
        ThirdPersonCamera tpc = cam.GetComponent<ThirdPersonCamera>();
        if (tpc == null) tpc = Undo.AddComponent<ThirdPersonCamera>(cam.gameObject);
        tpc.target = go.transform;
        if (cam.GetComponent<CameraShake>() == null) Undo.AddComponent<CameraShake>(cam.gameObject);
        Undo.RecordObject(cam.transform, "Cámara");
        cam.transform.position = pos + new Vector3(0f, 3f, -5f);
        return go;
    }

    static GameObject CreatePlayerFPS(Vector3 pos)
    {
        GameObject go = CreatePlayerBody3D(pos);
        go.AddComponent<FirstPersonController>();
        Register(go, "Jugador FPS");

        Camera cam = GetOrCreateMainCamera();
        RemoveComponent<CameraFollow>(cam.gameObject);
        RemoveComponent<ThirdPersonCamera>(cam.gameObject);
        Undo.RecordObject(cam, "Cámara");
        cam.orthographic = false;
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.nearClipPlane = 0.05f;
        Undo.SetTransformParent(cam.transform, go.transform, "Cámara FPS");
        cam.transform.localPosition = new Vector3(0f, 0.7f, 0f);
        cam.transform.localRotation = Quaternion.identity;
        if (cam.GetComponent<CameraShake>() == null) Undo.AddComponent<CameraShake>(cam.gameObject);
        go.GetComponent<FirstPersonController>().cameraPivot = cam.transform;
        return go;
    }

    static void AddShooter3D(GameObject go)
    {
        Transform parent = go.GetComponentInChildren<Camera>() != null ? go.GetComponentInChildren<Camera>().transform : go.transform;
        GameObject fp = new GameObject("FirePoint");
        Undo.RegisterCreatedObjectUndo(fp, "FirePoint");
        fp.transform.SetParent(parent, false);
        fp.transform.localPosition = new Vector3(0.3f, -0.2f, 0.8f);

        Shooter s = Undo.AddComponent<Shooter>(go);
        s.firePoint = fp.transform;
        s.is2D = false;
        s.aimAtMouse = true;
        s.projectilePrefab = Bullet3DPrefab();
    }

    static GameObject Bullet3DPrefab() => GetOrCreatePrefab("Bala3D", () =>
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Bala3D";
        go.transform.localScale = Vector3.one * 0.2f;
        go.GetComponent<Renderer>().sharedMaterial = Mat("Moneda", Yellow);
        go.GetComponent<SphereCollider>().isTrigger = true;
        Rigidbody rb = go.AddComponent<Rigidbody>();
        rb.useGravity = false;
        Projectile p = go.AddComponent<Projectile>();
        p.speed = 30f;
        p.ignoreTag = "Player";
        return go;
    });

    // =====================================================================
    // UI
    // =====================================================================

    static GameManager CreateGameManagerWithUI()
    {
        GameManager existing = Object.FindFirstObjectByType<GameManager>();
        if (existing != null)
        {
            Debug.LogWarning("[Base] Ya hay un GameManager en la escena.");
            return existing;
        }

        Canvas canvas = CreateCanvas("Canvas Juego");
        GameObject gmGo = new GameObject("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();
        Register(gmGo, "GameManager");

        // HUD
        GameObject hud = UIObject("HUD", canvas.transform);
        Stretch(hud);
        gm.hudPanel = hud;
        gm.scoreText = MakeText(hud.transform, "Puntos", "Puntos: 0", 44, new Vector2(0f, 1f), new Vector2(30f, -20f), TextAlignmentOptions.TopLeft);
        gm.livesText = MakeText(hud.transform, "Vidas", "Vidas: 3", 44, new Vector2(1f, 1f), new Vector2(-30f, -20f), TextAlignmentOptions.TopRight);
        TMP_Text msg = MakeText(hud.transform, "Mensaje", "", 56, new Vector2(0.5f, 0.5f), new Vector2(0f, 220f), TextAlignmentOptions.Center);
        msg.gameObject.AddComponent<TemporaryMessage>();

        // Pausa
        GameObject pause = Panel(canvas.transform, "Panel Pausa", new Color(0f, 0f, 0f, 0.75f));
        MakeText(pause.transform, "Titulo", "PAUSA", 100, Center, new Vector2(0f, 220f), TextAlignmentOptions.Center);
        UnityEventTools.AddPersistentListener(MakeButton(pause.transform, "Continuar", new Vector2(0f, 40f)).onClick, gm.Resume);
        UnityEventTools.AddPersistentListener(MakeButton(pause.transform, "Reiniciar", new Vector2(0f, -60f)).onClick, gm.Restart);
        UnityEventTools.AddPersistentListener(MakeButton(pause.transform, "Menú", new Vector2(0f, -160f)).onClick, gm.GoToMenu);
        gm.pausePanel = pause;

        // Game Over
        GameObject over = Panel(canvas.transform, "Panel Game Over", new Color(0.35f, 0f, 0f, 0.85f));
        MakeText(over.transform, "Titulo", "GAME OVER", 110, Center, new Vector2(0f, 240f), TextAlignmentOptions.Center);
        TMP_Text overScore = MakeText(over.transform, "Puntaje", "Puntaje final: 0", 50, Center, new Vector2(0f, 110f), TextAlignmentOptions.Center);
        UnityEventTools.AddPersistentListener(MakeButton(over.transform, "Reintentar", new Vector2(0f, -20f)).onClick, gm.Restart);
        UnityEventTools.AddPersistentListener(MakeButton(over.transform, "Menú", new Vector2(0f, -120f)).onClick, gm.GoToMenu);
        gm.gameOverPanel = over;

        // Victoria
        GameObject win = Panel(canvas.transform, "Panel Victoria", new Color(0f, 0.3f, 0.1f, 0.85f));
        MakeText(win.transform, "Titulo", "¡GANASTE!", 110, Center, new Vector2(0f, 240f), TextAlignmentOptions.Center);
        TMP_Text winScore = MakeText(win.transform, "Puntaje", "Puntaje final: 0", 50, Center, new Vector2(0f, 110f), TextAlignmentOptions.Center);
        UnityEventTools.AddPersistentListener(MakeButton(win.transform, "Siguiente nivel", new Vector2(0f, -20f)).onClick, gm.NextLevel);
        UnityEventTools.AddPersistentListener(MakeButton(win.transform, "Reintentar", new Vector2(0f, -120f)).onClick, gm.Restart);
        UnityEventTools.AddPersistentListener(MakeButton(win.transform, "Menú", new Vector2(0f, -220f)).onClick, gm.GoToMenu);
        gm.victoryPanel = win;

        gm.finalScoreTexts = new[] { overScore, winScore };

        pause.SetActive(false);
        over.SetActive(false);
        win.SetActive(false);
        return gm;
    }

    static void CreateMainMenu()
    {
        GetOrCreateMainCamera();
        Canvas canvas = CreateCanvas("Canvas Menú");
        Panel(canvas.transform, "Fondo", new Color(0.12f, 0.12f, 0.2f, 1f));
        MenuController menu = canvas.gameObject.AddComponent<MenuController>();
        UIActions actions = canvas.gameObject.AddComponent<UIActions>();

        GameObject main = UIObject("Panel Principal", canvas.transform);
        Stretch(main);
        MakeText(main.transform, "Titulo", "MI JUEGO", 130, Center, new Vector2(0f, 260f), TextAlignmentOptions.Center);
        Button play = MakeButton(main.transform, "Jugar", new Vector2(0f, 60f));
        UnityEventTools.AddPersistentListener(play.onClick, actions.LoadNextScene);
        play.gameObject.AddComponent<ButtonHotkey>();
        UnityEventTools.AddIntPersistentListener(MakeButton(main.transform, "Instrucciones", new Vector2(0f, -40f)).onClick, menu.ShowPanel, 1);
        UnityEventTools.AddIntPersistentListener(MakeButton(main.transform, "Créditos", new Vector2(0f, -140f)).onClick, menu.ShowPanel, 2);
        UnityEventTools.AddPersistentListener(MakeButton(main.transform, "Salir", new Vector2(0f, -240f)).onClick, actions.QuitGame);

        GameObject instr = UIObject("Panel Instrucciones", canvas.transform);
        Stretch(instr);
        MakeText(instr.transform, "Titulo", "INSTRUCCIONES", 90, Center, new Vector2(0f, 300f), TextAlignmentOptions.Center);
        TMP_Text it = MakeText(instr.transform, "Texto",
            "WASD / Flechas: moverse\nEspacio: saltar\nClick / J: disparar\nE: interactuar\nShift: correr\nEsc / P: pausa",
            48, Center, new Vector2(0f, 20f), TextAlignmentOptions.Center);
        it.rectTransform.sizeDelta = new Vector2(1200f, 450f);
        UnityEventTools.AddPersistentListener(MakeButton(instr.transform, "Volver", new Vector2(0f, -320f)).onClick, menu.Back);

        GameObject credits = UIObject("Panel Créditos", canvas.transform);
        Stretch(credits);
        MakeText(credits.transform, "Titulo", "CRÉDITOS", 90, Center, new Vector2(0f, 300f), TextAlignmentOptions.Center);
        TMP_Text ct = MakeText(credits.transform, "Texto", "Hecho por:\nNombre 1\nNombre 2\nNombre 3", 52, Center, new Vector2(0f, 20f), TextAlignmentOptions.Center);
        ct.rectTransform.sizeDelta = new Vector2(1200f, 450f);
        UnityEventTools.AddPersistentListener(MakeButton(credits.transform, "Volver", new Vector2(0f, -320f)).onClick, menu.Back);

        menu.panels = new[] { main, instr, credits };
        instr.SetActive(false);
        credits.SetActive(false);
        Selection.activeGameObject = canvas.gameObject;
        Debug.Log("[Base] Menú creado. 'Jugar' carga la SIGUIENTE escena del Build: usa Base > Agregar escena actual al Build en cada escena (el menú primero).");
    }

    static Timer CreateTimerUI()
    {
        Canvas canvas = GetOrCreateCanvas();
        TMP_Text t = MakeText(canvas.transform, "Timer", "1:00", 64, new Vector2(0.5f, 1f), new Vector2(0f, -20f), TextAlignmentOptions.Top);
        Timer timer = t.gameObject.AddComponent<Timer>();
        timer.display = t;
        timer.gameOverOnFinish = true;
        return timer;
    }

    static DialogueBox CreateDialogueBox()
    {
        Canvas canvas = GetOrCreateCanvas();
        GameObject panel = UIObject("Panel Diálogo", canvas.transform);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.8f);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.05f, 0.03f);
        rt.anchorMax = new Vector2(0.95f, 0.3f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        TMP_Text speaker = MakeText(panel.transform, "Nombre", "", 44, new Vector2(0f, 1f), new Vector2(30f, -15f), TextAlignmentOptions.TopLeft);
        speaker.color = Yellow;
        TMP_Text body = MakeText(panel.transform, "Texto", "", 40, new Vector2(0f, 1f), new Vector2(30f, -75f), TextAlignmentOptions.TopLeft);
        body.rectTransform.sizeDelta = new Vector2(1600f, 180f);

        GameObject holder = new GameObject("DialogueBox");
        Register(holder, "Diálogo");
        DialogueBox box = holder.AddComponent<DialogueBox>();
        box.panel = panel;
        box.bodyText = body;
        box.speakerText = speaker;
        box.lines = new[] { "NPC: ¡Hola! Bienvenido.", "NPC: Presiona Enter, Espacio o click para avanzar.", "NPC: ¡Suerte!" };
        panel.SetActive(false);
        Debug.Log("[Base] Conecta DialogueBox.StartDialogue() a un Interactable (onInteract) o a un TriggerEvent (onEnter).");
        return box;
    }

    static void CreateHealthBar()
    {
        Health playerHealth = null;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerHealth = player.GetComponent<Health>();

        Canvas canvas = GetOrCreateCanvas();
        GameObject back = UIObject("Barra de vida", canvas.transform);
        Image backImg = back.AddComponent<Image>();
        backImg.color = new Color(0f, 0f, 0f, 0.6f);
        RectTransform rt = back.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(30f, -90f);
        rt.sizeDelta = new Vector2(400f, 36f);

        GameObject fill = UIObject("Relleno", back.transform);
        Stretch(fill);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.sprite = Square();
        fillImg.color = Green;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillOrigin = 0;

        if (playerHealth != null)
        {
            Undo.RecordObject(playerHealth, "Barra de vida");
            playerHealth.healthFill = fillImg;
        }
        else Debug.LogWarning("[Base] No encontré un Player con Health. Arrastra 'Relleno' al campo Health Fill del jugador.");
        Selection.activeGameObject = back;
    }

    // =====================================================================
    // HELPERS
    // =====================================================================

    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    /// TextMeshPro necesita sus recursos importados antes de crear textos.
    static bool EnsureTMP()
    {
        if (Resources.Load<TMP_Settings>("TMP Settings") != null) return true;
        EditorUtility.DisplayDialog("Base",
            "Primero importa los recursos de TextMeshPro.\n\nEn la ventana que se va a abrir dale 'Import TMP Essentials' y luego vuelve a usar este menú.",
            "Ok");
        EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Import TMP Essential Resources");
        return false;
    }

    static void Register(GameObject go, string undoName) => Undo.RegisterCreatedObjectUndo(go, undoName);

    static GameObject NewSprite(string name, Sprite sprite, Color color, Vector3 pos, Vector3 scale)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos;
        go.transform.localScale = scale;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        Register(go, name);
        return go;
    }

    static void AssignCameraTarget(Transform t)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        CameraFollow f = cam.GetComponent<CameraFollow>();
        if (f != null)
        {
            Undo.RecordObject(f, "Target");
            f.target = t;
        }
    }

    static Camera GetOrCreateMainCamera()
    {
        Camera cam = Camera.main;
        if (cam != null) return cam;
        GameObject go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        go.tag = "MainCamera";
        Register(go, "Main Camera");
        return go.GetComponent<Camera>();
    }

    static void RemoveComponent<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        if (c != null) Undo.DestroyObjectImmediate(c);
    }

    // ----- Assets generados -----

    static Sprite Square() => GetOrCreateSprite("Cuadro", false);
    static Sprite Circle() => GetOrCreateSprite("Circulo", true);

    static Sprite GetOrCreateSprite(string name, bool circle)
    {
        string path = $"{SpritesFolder}/{name}.png";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        Directory.CreateDirectory(SpritesFolder);
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - r;
                float dy = y + 0.5f - r;
                bool inside = !circle || dx * dx + dy * dy <= r * r;
                tex.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = size;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static PhysicsMaterial2D NoFriction()
    {
        string path = $"{BaseFolder}/SinFriccion.physicsMaterial2D";
        PhysicsMaterial2D m = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (m != null) return m;
        m = new PhysicsMaterial2D("SinFriccion") { friction = 0f, bounciness = 0f };
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static Material Mat(string name, Color color)
    {
        string path = $"{MaterialsFolder}/{name}.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        Directory.CreateDirectory(MaterialsFolder);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        m = new Material(shader) { color = color };
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static GameObject GetOrCreatePrefab(string name, System.Func<GameObject> build)
    {
        string path = $"{PrefabsFolder}/{name}.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;
        Directory.CreateDirectory(PrefabsFolder);
        GameObject temp = build();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    // ----- UI -----

    static Canvas GetOrCreateCanvas()
    {
        Canvas c = Object.FindFirstObjectByType<Canvas>();
        return c != null ? c : CreateCanvas("Canvas");
    }

    static Canvas CreateCanvas(string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        Register(go, name);
        EnsureEventSystem();
        return canvas;
    }

    static void EnsureEventSystem()
    {
        EventSystem es = Object.FindFirstObjectByType<EventSystem>();
        if (es != null)
        {
            // El proyecto usa solo el Input System nuevo: el StandaloneInputModule da error.
            StandaloneInputModule old = es.GetComponent<StandaloneInputModule>();
            if (old != null)
            {
                Undo.DestroyObjectImmediate(old);
                Undo.AddComponent<InputSystemUIInputModule>(es.gameObject);
            }
            return;
        }
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        Register(go, "EventSystem");
    }

    static GameObject UIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    static void Stretch(GameObject go)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static GameObject Panel(Transform parent, string name, Color color)
    {
        GameObject go = UIObject(name, parent);
        Stretch(go);
        go.AddComponent<Image>().color = color;
        return go;
    }

    static TMP_Text MakeText(Transform parent, string name, string text, float size, Vector2 anchor, Vector2 pos, TextAlignmentOptions align)
    {
        GameObject go = UIObject(name, parent);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(900f, size * 1.6f);
        return t;
    }

    static Button MakeButton(Transform parent, string label, Vector2 pos)
    {
        GameObject go = UIObject("Botón " + label, parent);
        Image img = go.AddComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = new Color(1f, 1f, 1f, 0.95f);
        Button b = go.AddComponent<Button>();

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = Center;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(380f, 80f);

        TMP_Text t = MakeText(go.transform, "Texto", label, 38, Center, Vector2.zero, TextAlignmentOptions.Center);
        t.color = new Color(0.1f, 0.1f, 0.15f);
        Stretch(t.gameObject);
        return b;
    }
}
