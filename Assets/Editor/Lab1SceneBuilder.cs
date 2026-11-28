#if UNITY_EDITOR
using System.IO;
using Lab1;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Меню Lab1 → Build Workshop Scene: автоматично будує сцену цеху,
/// матеріали URP, префаби деталі та ящика, гравця, зону-тригер,
/// і зберігає сцену в Assets/Scenes/Lab1_Workshop.unity.
/// Після побудови сцену можна вільно редагувати вручну.
/// </summary>
public static class Lab1SceneBuilder
{
    const string Root = "Assets/Lab1";
    const string MatDir = Root + "/Materials";
    const string PrefabDir = Root + "/Prefabs";
    const string PhysDir = Root + "/Physics";
    const string ScenePath = "Assets/Scenes/Lab1_Workshop.unity";

    // Розміри цеху, м
    const float RoomW = 14f, RoomL = 18f, RoomH = 4f, WallT = 0.3f;

    [MenuItem("Lab1/Build Workshop Scene", priority = 0)]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureFolder("Assets", "Lab1");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Prefabs");
        EnsureFolder(Root, "Physics");
        EnsureFolder("Assets", "Scenes");

        // ---------- Матеріали (URP/Lit) ----------
        var mFloor   = Mat("Floor_Concrete", new Color(0.42f, 0.43f, 0.45f), 0.1f, 0.25f);
        var mWall    = Mat("Wall_Painted",   new Color(0.78f, 0.80f, 0.82f), 0f, 0.15f);
        var mStripe  = Mat("Floor_Safety",   new Color(0.95f, 0.75f, 0.05f), 0f, 0.3f);
        var mWood    = Mat("Table_Wood",     new Color(0.55f, 0.38f, 0.22f), 0f, 0.35f);
        var mSteel   = Mat("Steel",          new Color(0.55f, 0.57f, 0.60f), 0.9f, 0.6f);
        var mBlue    = Mat("Stand_Blue",     new Color(0.12f, 0.33f, 0.62f), 0.3f, 0.4f);
        var mPart    = Mat("Part_Aluminium", new Color(0.80f, 0.82f, 0.85f), 0.85f, 0.7f);
        var mCrate   = Mat("Crate_Orange",   new Color(0.90f, 0.45f, 0.12f), 0f, 0.3f);
        var mBall    = Mat("Ball_Red",       new Color(0.85f, 0.12f, 0.12f), 0f, 0.6f);
        var mZone    = Mat("Zone_Trigger",   new Color(0.2f, 0.6f, 1f, 0.25f), 0f, 0.5f, transparent: true);

        // ---------- Фізичні матеріали ----------
        var pmBouncy = PhysMat("Bouncy", 0.3f, 0.3f, 0.7f);
        var pmMetal  = PhysMat("Metal", 0.35f, 0.3f, 0.05f);

        // ---------- Префаби ----------
        var partPrefab  = BuildPartPrefab(mPart, mSteel, pmMetal);
        var cratePrefab = BuildCratePrefab(mCrate);

        // ---------- Нова сцена ----------
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Освітлення
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.6f, 0.7f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.42f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);

        var sun = new GameObject("Directional Light").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;
        sun.color = new Color(1f, 0.96f, 0.9f);
        sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

        var lights = new GameObject("Workshop Lights").transform;
        for (int i = 0; i < 3; i++)
        {
            var l = new GameObject($"Ceiling Lamp {i + 1}").AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 9f;
            l.intensity = 2.5f;
            l.color = new Color(1f, 0.95f, 0.85f);
            l.shadows = LightShadows.None; // тіні дає лише Directional Light
            l.transform.SetParent(lights);
            l.transform.position = new Vector3(0f, RoomH - 0.3f, -6f + i * 6f);
            // Плафон лампи (без колайдера)
            var shade = Prim(PrimitiveType.Cylinder, "Shade", l.transform, Vector3.zero, new Vector3(0.6f, 0.05f, 0.6f), mSteel);
            Object.DestroyImmediate(shade.GetComponent<Collider>());
        }

        // Приміщення
        var room = new GameObject("Workshop").transform;
        Prim(PrimitiveType.Cube, "Floor", room, new Vector3(0, -0.05f, 0), new Vector3(RoomW, 0.1f, RoomL), mFloor);
        Prim(PrimitiveType.Cube, "Wall_North", room, new Vector3(0, RoomH / 2, RoomL / 2), new Vector3(RoomW, RoomH, WallT), mWall);
        Prim(PrimitiveType.Cube, "Wall_South", room, new Vector3(0, RoomH / 2, -RoomL / 2), new Vector3(RoomW, RoomH, WallT), mWall);
        Prim(PrimitiveType.Cube, "Wall_East", room, new Vector3(RoomW / 2, RoomH / 2, 0), new Vector3(WallT, RoomH, RoomL), mWall);
        Prim(PrimitiveType.Cube, "Wall_West", room, new Vector3(-RoomW / 2, RoomH / 2, 0), new Vector3(WallT, RoomH, RoomL), mWall);
        // Жовта розмітка робочої зони (тонкі смуги без колайдерів)
        foreach (var (pos, size) in new[]
        {
            (new Vector3(0, 0.005f, 2f),  new Vector3(8f, 0.01f, 0.1f)),
            (new Vector3(0, 0.005f, 8f),  new Vector3(8f, 0.01f, 0.1f)),
            (new Vector3(-4f, 0.005f, 5f), new Vector3(0.1f, 0.01f, 6f)),
            (new Vector3(4f, 0.005f, 5f),  new Vector3(0.1f, 0.01f, 6f)),
        })
        {
            var s = Prim(PrimitiveType.Cube, "Safety_Line", room, pos, size, mStripe);
            Object.DestroyImmediate(s.GetComponent<Collider>());
        }

        // Робочий стіл
        var table = new GameObject("Workbench").transform;
        table.position = new Vector3(0f, 0f, 5f);
        Prim(PrimitiveType.Cube, "Top", table, new Vector3(0, 0.9f, 0), new Vector3(3f, 0.08f, 1.2f), mWood);
        foreach (var x in new[] { -1.4f, 1.4f })
        foreach (var z in new[] { -0.5f, 0.5f })
            Prim(PrimitiveType.Cube, "Leg", table, new Vector3(x, 0.43f, z), new Vector3(0.08f, 0.86f, 0.08f), mSteel);

        // Зона-тригер на столі (зона контролю якості)
        var zoneGo = Prim(PrimitiveType.Cube, "Inspection_Zone (Trigger)", table, new Vector3(0.6f, 1.09f, 0), new Vector3(1.2f, 0.3f, 0.9f), mZone);
        zoneGo.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        zoneGo.GetComponent<BoxCollider>().isTrigger = true;
        var zone = zoneGo.AddComponent<TriggerZone>();
        zone.zoneName = "Зона контролю";
        zone.requiredParts = 2;

        // Стенд із деталями (стелаж)
        var stand = new GameObject("Parts_Stand").transform;
        stand.position = new Vector3(-5.5f, 0f, 5f);
        stand.rotation = Quaternion.Euler(0f, 90f, 0f);
        foreach (var x in new[] { -1f, 1f })
            Prim(PrimitiveType.Cube, "Post", stand, new Vector3(x, 1f, 0), new Vector3(0.08f, 2f, 0.5f), mBlue);
        for (int i = 0; i < 3; i++)
            Prim(PrimitiveType.Cube, $"Shelf_{i + 1}", stand, new Vector3(0, 0.4f + i * 0.6f, 0), new Vector3(2.1f, 0.05f, 0.5f), mSteel);
        // Деталі на полицях — екземпляри префаба
        for (int i = 0; i < 4; i++)
        {
            var p = (GameObject)PrefabUtility.InstantiatePrefab(partPrefab);
            p.name = $"Part_Bracket_{i + 1}";
            p.transform.SetParent(null);
            p.transform.position = stand.TransformPoint(new Vector3(-0.75f + i * 0.5f, 1.1f, 0f));
            p.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        }

        // Фізичні перешкоди: стос ящиків
        var crates = new GameObject("Crates").transform;
        for (int row = 0; row < 3; row++)
        for (int i = 0; i < 3 - row; i++)
        {
            var c = (GameObject)PrefabUtility.InstantiatePrefab(cratePrefab, crates);
            c.name = $"Crate_{row}_{i}";
            c.transform.position = new Vector3(3.5f + i * 0.62f + row * 0.31f, 0.3f + row * 0.6f, -3f);
        }

        // Похилий жолоб + кулька: гравітація та зіткнення одразу після запуску.
        // Верхній край жолоба біля південної стіни, нижній — у бік стосу ящиків.
        var ramp = Prim(PrimitiveType.Cube, "Ramp", room, new Vector3(3.5f, 0.9f, -6.2f), new Vector3(0.8f, 0.1f, 4f), mSteel);
        ramp.transform.rotation = Quaternion.Euler(22f, 0f, 0f);
        var ball = Prim(PrimitiveType.Sphere, "Ball", null, new Vector3(3.5f, 1.8f, -7.6f), Vector3.one * 0.4f, mBall);
        ball.GetComponent<Collider>().sharedMaterial = pmBouncy;
        var ballRb = ball.AddComponent<Rigidbody>();
        ballRb.mass = 2f;
        ballRb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        ball.AddComponent<CollisionReporter>().minImpactSpeed = 1.5f;

        // Колона-перешкода посеред цеху
        Prim(PrimitiveType.Cylinder, "Column", room, new Vector3(-4f, RoomH / 2, -5f), new Vector3(0.6f, RoomH / 2, 0.6f), mWall);

        // ---------- Гравець (тестова камера) ----------
        var player = new GameObject("Player");
        player.transform.position = new Vector3(1.5f, 1f, -2.5f);
        player.transform.rotation = Quaternion.Euler(0f, -15f, 0f);
        var cap = player.AddComponent<CapsuleCollider>();
        cap.height = 1.8f;
        cap.radius = 0.3f;
        cap.center = new Vector3(0f, -0.1f, 0f);
        var prb = player.AddComponent<Rigidbody>();
        prb.mass = 70f;
        var pc = player.AddComponent<PlayerController>();

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.fieldOfView = 70f;
        camGo.AddComponent<AudioListener>();
        pc.cameraPivot = camGo.transform;

        var grab = player.AddComponent<GrabInteractor>();
        grab.viewCamera = cam;
        var spawner = player.AddComponent<PrefabSpawner>();
        spawner.prefab = partPrefab;
        spawner.spawnOrigin = camGo.transform;

        var hud = new GameObject("HUD").AddComponent<HUD>();
        hud.zone = zone;
        hud.grabber = grab;

        // URP: додаткові дані камери створюються автоматично під час рендеру.

        // ---------- Збереження ----------
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuild(ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = player;
        Debug.Log("[Lab1] Сцену побудовано: " + ScenePath + ". Натисніть Play.");
    }

    // ===================== Префаби =====================

    /// Префаб «Кронштейн кутовий»: складений колайдер з кількох кубів +
    /// циліндр-втулка; Rigidbody на корені, скрипти PartInfo і CollisionReporter.
    static GameObject BuildPartPrefab(Material body, Material bolt, PhysicsMaterial pm)
    {
        var root = new GameObject("Part_Bracket");
        Prim(PrimitiveType.Cube, "Base",   root.transform, new Vector3(0, 0.02f, 0),       new Vector3(0.30f, 0.04f, 0.12f), body);
        Prim(PrimitiveType.Cube, "Flange", root.transform, new Vector3(-0.13f, 0.12f, 0),  new Vector3(0.04f, 0.20f, 0.12f), body);
        Prim(PrimitiveType.Cube, "Rib",    root.transform, new Vector3(-0.08f, 0.07f, 0),  new Vector3(0.08f, 0.06f, 0.02f), body);
        var bushing = Prim(PrimitiveType.Cylinder, "Bushing", root.transform, new Vector3(0.08f, 0.05f, 0), new Vector3(0.06f, 0.03f, 0.06f), bolt);
        // Циліндр-примітив має CapsuleCollider — замінюємо на опуклий MeshCollider
        Object.DestroyImmediate(bushing.GetComponent<Collider>());
        bushing.AddComponent<MeshCollider>().convex = true;

        foreach (var c in root.GetComponentsInChildren<Collider>()) c.sharedMaterial = pm;

        var rb = root.AddComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var info = root.AddComponent<PartInfo>();
        info.partId = "BR-001";
        info.displayName = "Кронштейн";
        info.massKg = 0.8f;
        root.AddComponent<CollisionReporter>();

        var path = PrefabDir + "/Part_Bracket.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static GameObject BuildCratePrefab(Material mat)
    {
        var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
        root.name = "Crate";
        root.transform.localScale = Vector3.one * 0.6f;
        root.GetComponent<Renderer>().sharedMaterial = mat;
        var rb = root.AddComponent<Rigidbody>();
        rb.mass = 8f;
        root.AddComponent<CollisionReporter>().minImpactSpeed = 2f;
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabDir + "/Crate.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    // ===================== Допоміжні =====================

    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static Material Mat(string name, Color color, float metallic, float smoothness, bool transparent = false)
    {
        string path = $"{MatDir}/{name}.mat";
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = shader;
        mat.SetColor("_BaseColor", color);
        mat.SetColor("_Color", color);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);
        mat.SetFloat("_Glossiness", smoothness);

        if (transparent)
        {
            mat.SetFloat("_Surface", 1f);   // Transparent
            mat.SetFloat("_Blend", 0f);     // Alpha
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static PhysicsMaterial PhysMat(string name, float dynamicFriction, float staticFriction, float bounciness)
    {
        string path = $"{PhysDir}/{name}.asset";
        var pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
        if (pm == null)
        {
            pm = new PhysicsMaterial(name);
            AssetDatabase.CreateAsset(pm, path);
        }
        pm.dynamicFriction = dynamicFriction;
        pm.staticFriction = staticFriction;
        pm.bounciness = bounciness;
        pm.bounceCombine = PhysicsMaterialCombine.Maximum;
        EditorUtility.SetDirty(pm);
        return pm;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }

    static void AddSceneToBuild(string path)
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == path);
        scenes.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
#endif
