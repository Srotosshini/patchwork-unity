using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Menu: Patchwork > Build Game Scene. Turns the models into prefabs that fit the 1-unit grid,
// then puts the six levels, the start screen and the ending into one scene.
public static class GameBuilder
{
    const string Models = "Assets/Models/";
    const string Prefabs = "Assets/Prefabs/";
    static readonly string[] Friends = { "button", "spool", "ribbon", "safetypin", "bead", "thimble" };

    static Material wood, glow;

    [MenuItem("Patchwork/Build Game Scene")]
    public static void Build()
    {
        Directory.CreateDirectory(Prefabs);
        Directory.CreateDirectory("Assets/Materials");
        wood = Plain("Wood", "#8c6b52");
        glow = Plain("Sunlight", "#fff1c9");
        glow.EnableKeyword("_EMISSION");
        glow.SetColor("_EmissionColor", new Color(1.2f, 1.05f, 0.75f));
        MakeScene(MakePieces());
        AssetDatabase.SaveAssets();
    }

    // For making it from the command line, with a Windows build to record from.
    public static void BuildAll()
    {
        Build();
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.runInBackground = true;
        var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Builds/Game/Patchwork.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        Debug.Log("BUILD " + report.summary.result);
        EditorApplication.Exit(report.summary.totalErrors == 0 ? 0 : 1);
    }

    // Sets up the course website files, then fills them in from the scripts.
    public static void MakeSite()
    {
        CgddBootstrap.Bootstrap();
        TraceDocsExporter.Export();
        EditorApplication.Exit(0);
    }

    // ---------- Models to prefabs ----------

    static RoomPieces MakePieces()
    {
        string path = "Assets/Prefabs/GamePieces.asset";
        var pieces = AssetDatabase.LoadAssetAtPath<RoomPieces>(path);
        if (pieces == null)
        {
            pieces = ScriptableObject.CreateInstance<RoomPieces>();
            AssetDatabase.CreateAsset(pieces, path);
        }
        pieces.wormHead = Piece("worm_head", Vector3.one, scale: 1.22f, offset: new Vector3(0, 0.11f, -0.06f), bright: 1.1f);
        pieces.wormMiddle = Piece("worm_body1", Vector3.one * 0.9f, turn: -40, scale: 1.18f, offset: new Vector3(0, 0.02f, 0), bright: 1.1f);
        pieces.wormTail = Piece("worm_body2", Vector3.one * 0.82f, scale: 1.18f, offset: new Vector3(0, -0.05f, 0.05f), bright: 1.1f);
        pieces.thorns = Piece("thorns", new Vector3(1.06f, 0.62f, 0.62f), stretch: true, bottom: true, offset: new Vector3(0, -0.07f, 0), bright: 2f);
        pieces.creationSpot = Piece("creation_spot", new Vector3(1.2f, 1.5f, 0.6f), bottom: true, bright: 0.85f);
        pieces.ground = Piece("platform_block", Vector3.one, stretch: true, bright: 1.9f, tint: "#e3ecff");
        pieces.crate = MakeCrate();
        pieces.items = new GameObject[Friends.Length];
        pieces.friends = new GameObject[Friends.Length];
        for (int i = 0; i < Friends.Length; i++)
        {
            float turn = Friends[i] == "button" ? 90 : 0; // this one was made facing sideways
            float grow = Friends[i] == "ribbon" ? 1.24f : Friends[i] == "bead" ? 1.18f : 1.12f;
            pieces.items[i] = Piece($"friend_{Friends[i]}_object", Vector3.one * 0.9f, bottom: true, turn: turn, bright: 1.15f);
            pieces.friends[i] = Piece($"friend_{Friends[i]}_alive", Vector3.one * 0.9f, bottom: true, scale: grow, bright: 1.15f);
        }
        EditorUtility.SetDirty(pieces);
        return pieces;
    }

    // One model as a prefab. Its middle (or its base, with "bottom") sits where it should in the tile.
    static GameObject Piece(string model, Vector3 fit, bool bottom = false, bool stretch = false, float turn = 0,
        float scale = 1, Vector3 offset = default, float bright = 1, string tint = "#ffffff")
    {
        var root = new GameObject(model);
        GameObject source = Object.Instantiate(LoadModel(model));
        FitInside(source, root.transform, fit, bottom, stretch, turn, scale, offset);
        Dress(source, Cloth(model, "", bright, tint));
        return Save(root);
    }

    static GameObject LoadModel(string model)
    {
        string path = Models + model + ".fbx";
        var importer = (ModelImporter)AssetImporter.GetAtPath(path);
        if (importer.materialImportMode != ModelImporterMaterialImportMode.None || importer.importAnimation)
        {
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    static void FitInside(GameObject source, Transform root, Vector3 fit, bool bottom, bool stretch, float turn, float scale, Vector3 offset)
    {
        var turned = new GameObject("Turned").transform;
        source.transform.SetParent(turned, true);
        turned.rotation = Quaternion.Euler(0, 180 + turn, 0); // the models look away from the camera otherwise

        Bounds box = BoundsOf(source);
        Vector3 fits = new Vector3(fit.x / box.size.x, fit.y / box.size.y, fit.z / box.size.z);
        Vector3 size = stretch ? fits : Vector3.one * Mathf.Min(fits.x, fits.y, fits.z);
        size *= scale;

        var fitted = new GameObject("Fitted").transform;
        turned.SetParent(fitted, true);
        fitted.SetParent(root, false);
        fitted.localScale = size;
        Vector3 middle = Vector3.Scale(box.center, size);
        fitted.localPosition = -middle + offset;
        if (bottom) fitted.localPosition = new Vector3(-middle.x, -box.min.y * size.y - 0.5f, -middle.z) + offset;
    }

    static Bounds BoundsOf(GameObject thing)
    {
        bool first = true;
        Bounds box = default;
        foreach (MeshFilter filter in thing.GetComponentsInChildren<MeshFilter>())
        {
            foreach (Vector3 point in filter.sharedMesh.vertices)
            {
                Vector3 world = filter.transform.TransformPoint(point);
                if (first) box = new Bounds(world, Vector3.zero);
                else box.Encapsulate(world);
                first = false;
            }
        }
        return box;
    }

    static void Dress(GameObject thing, Material material)
    {
        foreach (Renderer renderer in thing.GetComponentsInChildren<Renderer>()) renderer.sharedMaterial = material;
    }

    static GameObject Save(GameObject root)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, Prefabs + root.name + ".prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    static Material Cloth(string model, string part, float bright, string tint)
    {
        Material material = Plain(model + part, tint);
        material.SetColor("_BaseColor", material.GetColor("_BaseColor") * bright);
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{Models}{model}{part}_color.jpg"));
        string bumps = $"{Models}{model}{part}_normal.jpg";
        if (File.Exists(bumps))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(bumps);
            if (importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.SaveAndReimport();
            }
            material.EnableKeyword("_NORMALMAP");
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(bumps));
            material.SetFloat("_BumpScale", 0.5f);
        }
        return material;
    }

    static Material Plain(string name, string hex, string shader = "Universal Render Pipeline/Lit")
    {
        string path = $"Assets/Materials/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        ColorUtility.TryParseHtmlString(hex, out Color colour);
        material.SetColor("_BaseColor", colour);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.15f);
        return material;
    }

    // There's no crate model yet, so it's a simple wooden box with planks.
    static GameObject MakeCrate()
    {
        Material light = Plain("CrateLight", "#c79a6b");
        Material dark = Plain("CrateDark", "#94683f");
        var root = new GameObject("crate");
        Box(root.transform, light, 0, -0.03f, 0, 0.86f, 0.86f, 0.86f);
        foreach (float side in new[] { -0.4f, 0.4f })
        {
            Box(root.transform, dark, side, -0.03f, 0, 0.14f, 0.94f, 0.94f);
            Box(root.transform, dark, 0, side - 0.03f, 0, 0.94f, 0.14f, 0.94f);
        }
        GameObject brace = Box(root.transform, dark, 0, -0.03f, 0, 0.12f, 0.95f, 0.9f);
        brace.transform.localRotation = Quaternion.Euler(0, 0, 45);
        return Save(root);
    }

    static GameObject Box(Transform parent, Material material, float x, float y, float z, float w, float h, float d)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(box.GetComponent<Collider>()); // the rules handle all bumping
        box.transform.SetParent(parent, false);
        box.transform.localPosition = new Vector3(x, y, z);
        box.transform.localScale = new Vector3(w, h, d);
        box.GetComponent<Renderer>().sharedMaterial = material;
        return box;
    }

    // ---------- The scene ----------

    static void MakeScene(RoomPieces pieces)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MakeLights();
        LevelCamera camera = MakeCamera();

        // Every level is in the same place. Only the one being played is switched on.
        Transform levels = RoomBuilder.NewGroup("Levels", null);
        var rooms = new LevelRoom[Levels.All.Length];
        for (int i = 0; i < rooms.Length; i++)
        {
            rooms[i] = RoomBuilder.Build(i, pieces, Vector3.zero, levels);
            rooms[i].gameObject.SetActive(false);
        }

        TitleStage title = MakeTitle(pieces);
        EndingStage ending = MakeEnding(pieces);
        ending.gameObject.SetActive(false);

        var player = new GameObject("Player").AddComponent<WormController>();
        var ui = new GameObject("UI").AddComponent<GameUI>();
        ui.font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/PatrickHand.ttf");
        new GameObject("Music", typeof(AudioSource), typeof(MusicPlayer));
        var sound = new GameObject("Sound", typeof(AudioSource)).AddComponent<SoundPlayer>();

        var manager = new GameObject("Game Manager").AddComponent<GameManager>();
        manager.rooms = rooms;
        manager.player = player;
        manager.cam = camera;
        manager.ui = ui;
        manager.sound = sound;
        manager.title = title;
        manager.ending = ending;
        manager.gameObject.AddComponent<GameRecorder>().manager = manager;

        string path = "Assets/Scenes/Patchwork.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
    }

    static void MakeLights()
    {
        Light sun = MakeLight("Sun", new Vector3(0.55f, 0.75f, -0.5f), "#ffe9cc", 1.55f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.75f;
        RenderSettings.sun = sun;
        MakeLight("Soft light on faces", new Vector3(-0.4f, 0.2f, -1f), "#f4f3ff", 0.55f);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        ColorUtility.TryParseHtmlString("#b9c9e2", out Color sky);
        ColorUtility.TryParseHtmlString("#8f9cb5", out Color side);
        ColorUtility.TryParseHtmlString("#59617a", out Color below);
        RenderSettings.ambientSkyColor = sky;
        RenderSettings.ambientEquatorColor = side;
        RenderSettings.ambientGroundColor = below;
    }

    static Light MakeLight(string name, Vector3 from, string hex, float strength)
    {
        var light = new GameObject(name, typeof(Light)).GetComponent<Light>();
        light.type = LightType.Directional;
        ColorUtility.TryParseHtmlString(hex, out Color colour);
        light.color = colour;
        light.intensity = strength;
        light.transform.rotation = Quaternion.LookRotation(-from);
        return light;
    }

    static LevelCamera MakeCamera()
    {
        var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" }.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.6f, 0.69f, 0.75f);
        cam.farClipPlane = 200;

        // The painted wall hangs far behind everything and always fills the view.
        Material paint = Plain("Wall", "#ffffff", "Universal Render Pipeline/Unlit");
        const string wallPath = "Assets/Art/wall.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(wallPath);
        importer.npotScale = TextureImporterNPOTScale.None; // keep its real shape
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        importer.SaveAndReimport();
        var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(wallPath);
        paint.SetTexture("_BaseMap", picture);
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(wall.GetComponent<Collider>());
        wall.name = "Painted wall";
        wall.transform.SetParent(cam.transform, false);
        wall.transform.localPosition = new Vector3(0, 0, 90);
        const float width = 76f;
        wall.transform.localScale = new Vector3(width, width * picture.height / picture.width, 1);
        wall.GetComponent<Renderer>().sharedMaterial = paint;
        wall.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        return cam.gameObject.AddComponent<LevelCamera>();
    }

    static TitleStage MakeTitle(RoomPieces pieces)
    {
        var title = new GameObject("Start Screen").AddComponent<TitleStage>();
        MakeFloor(title.transform, pieces.ground, -13, 13);

        // The name: nine models from one file, each in its own holder so it can twirl.
        GameObject word = Object.Instantiate(LoadModel("title_letters"));
        Material patch = Cloth("title_letters", "1", 1, "#ffffff");
        Material work = Cloth("title_letters", "2", 1, "#ffffff");
        const string name = "PATCHWORK";
        title.letters = new Transform[name.Length];
        for (int i = 0; i < name.Length; i++)
        {
            Transform letter = word.transform.Find(name[i].ToString());
            var holder = new GameObject("Letter " + name[i]).transform;
            holder.SetParent(title.transform, false);
            holder.localPosition = new Vector3((i - 4) * 1.5f, 6.3f, 0);
            Dress(letter.gameObject, i < 5 ? patch : work);
            FitInside(letter.gameObject, holder, new Vector3(1.45f, 1.6f, 1), false, false, 0, 1, Vector3.zero);
            title.letters[i] = holder;
        }
        Object.DestroyImmediate(word);

        title.worm = new[]
        {
            RoomBuilder.Place(pieces.wormHead, title.transform, -3.2f, 0).transform,
            RoomBuilder.Place(pieces.wormMiddle, title.transform, -4.2f, 0).transform,
            RoomBuilder.Place(pieces.wormTail, title.transform, -5.2f, 0).transform,
        };
        float[] places = { -6.9f, 3.2f, 4.4f, 5.6f, 6.8f, 8f };
        title.asleep = new GameObject[Friends.Length];
        title.awake = new GameObject[Friends.Length];
        for (int i = 0; i < Friends.Length; i++)
        {
            title.asleep[i] = RoomBuilder.Place(pieces.items[i], title.transform, places[i], 0);
            title.awake[i] = RoomBuilder.Place(pieces.friends[i], title.transform, places[i], 0);
        }
        return title;
    }

    static EndingStage MakeEnding(RoomPieces pieces)
    {
        var ending = new GameObject("Ending").AddComponent<EndingStage>();
        MakeFloor(ending.transform, pieces.ground, -9, 19);

        // The window. Its sill is exactly as high as six friends.
        Transform window = RoomBuilder.NewGroup("Window", ending.transform);
        window.localPosition = new Vector3(ending.windowX, 5.5f, 1.2f);
        Box(window, glow, 0, 2.2f, 0.2f, 4, 4.4f, 0.1f);
        Box(window, wood, 0, -0.15f, -0.8f, 4.8f, 0.3f, 2f);
        Box(window, wood, 0, 4.5f, 0, 4.8f, 0.35f, 0.4f);
        foreach (float x in new[] { -2.2f, 0f, 2.2f }) Box(window, wood, x, 2.2f, 0, x == 0 ? 0.15f : 0.4f, 4.4f, 0.4f);
        Box(window, wood, 0, 2.2f, 0, 4, 0.15f, 0.3f);

        ending.worm = new[]
        {
            RoomBuilder.Place(pieces.wormHead, ending.transform, 0, 0).transform,
            RoomBuilder.Place(pieces.wormMiddle, ending.transform, -1, 0).transform,
            RoomBuilder.Place(pieces.wormTail, ending.transform, -2, 0).transform,
        };
        ending.friends = new Transform[Friends.Length];
        for (int i = 0; i < Friends.Length; i++)
        {
            ending.friends[i] = RoomBuilder.Place(pieces.friends[i], ending.transform, 1.2f + i * 0.85f, 0, i % 2 == 0 ? 0.9f : 1.6f).transform;
        }
        return ending;
    }

    static void MakeFloor(Transform parent, GameObject ground, int from, int to)
    {
        Transform floor = RoomBuilder.NewGroup("Floor", parent);
        for (int x = from; x <= to; x++)
        {
            RoomBuilder.Place(ground, floor, x, -1);
            RoomBuilder.Place(ground, floor, x, -2);
            RoomBuilder.Place(ground, floor, x, -3);
            RoomBuilder.Place(ground, floor, x, -1, 1);
            RoomBuilder.Place(ground, floor, x, -1, 2);
        }
    }
}
