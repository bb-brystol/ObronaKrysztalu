using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ProjectSetup
{
    const string ScenePath = "Assets/Scenes/Level_01_Defense.unity";
    const string OldScenePath = "Assets/Scenes/Game.unity";
    const string PrefabFolder = "Assets/Prefabs";
    const string MaterialFolder = "Assets/Materials";
    const string ModelFolder = "Assets/Art/Resources/Models/";

    [MenuItem("Obrona Krysztalu/Przygotuj scene")]
    public static void Run()
    {
        AssetDatabase.ImportAsset(ModelFolder + "tile.fbx", ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(ModelFolder + "snow-tile.fbx", ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(ModelFolder + "Textures/colormap.png", ImportAssetOptions.ForceUpdate);
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets", "Scenes");
        EnsureTagsAndLayers();
        SetupCollisionMatrix();
        Material baseMaterial = CreateMaterial("M_Base", "Standard", Color.white, 0.2f);
        Material lineMaterial = CreateMaterial("M_Line", "Sprites/Default", Color.white, 0f);
        CreatePrefab<Tower>("PF_Tower", ProjectLayers.TowerTag, null);
        CreatePrefab<Enemy>("PF_Enemy", ProjectLayers.EnemyTag, SetupEnemyPhysics);
        CreatePrefab<Projectile>("PF_Projectile", ProjectLayers.ProjectileTag, null);
        CreatePrefab<CrystalGate>("PF_Crystal", ProjectLayers.CrystalTag, SetupCrystalTrigger);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Transform environment = new GameObject("Environment").transform;
        Transform gameplay = new GameObject("Gameplay").transform;
        Transform lighting = new GameObject("Lighting").transform;
        environment.gameObject.layer = LayerMask.NameToLayer(ProjectLayers.Environment);
        gameplay.gameObject.layer = LayerMask.NameToLayer(ProjectLayers.Gameplay);
        Light sun = Game.CreateSun(lighting);
        GameObject pointObject = new GameObject("Point Light");
        pointObject.transform.SetParent(lighting, false);
        Light crystalLight = pointObject.AddComponent<Light>();
        crystalLight.type = LightType.Point;
        crystalLight.color = new Color(0.8f, 0.5f, 1f);
        crystalLight.intensity = 2.5f;
        crystalLight.range = 4f;
        crystalLight.shadows = LightShadows.None;
        new GameObject("LifecycleProbe").AddComponent<LifecycleProbe>();
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        CameraRig rig = cameraObject.AddComponent<CameraRig>();
        Tower tower = LoadPrefab<Tower>("PF_Tower");
        Enemy enemy = LoadPrefab<Enemy>("PF_Enemy");
        Projectile projectile = LoadPrefab<Projectile>("PF_Projectile");
        CrystalGate crystal = LoadPrefab<CrystalGate>("PF_Crystal");
        baseMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/M_Base.mat");
        lineMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/M_Line.mat");
        Game game = new GameObject("Game").AddComponent<Game>();
        SerializedObject settings = new SerializedObject(game);
        settings.FindProperty("cameraRig").objectReferenceValue = rig;
        settings.FindProperty("sun").objectReferenceValue = sun;
        settings.FindProperty("crystalLight").objectReferenceValue = crystalLight;
        settings.FindProperty("environmentRoot").objectReferenceValue = environment;
        settings.FindProperty("gameplayRoot").objectReferenceValue = gameplay;
        settings.FindProperty("towerPrefab").objectReferenceValue = tower;
        settings.FindProperty("enemyPrefab").objectReferenceValue = enemy;
        settings.FindProperty("projectilePrefab").objectReferenceValue = projectile;
        settings.FindProperty("crystalPrefab").objectReferenceValue = crystal;
        settings.FindProperty("baseMaterial").objectReferenceValue = baseMaterial;
        settings.FindProperty("lineMaterial").objectReferenceValue = lineMaterial;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(scene, ScenePath);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(OldScenePath) != null) AssetDatabase.DeleteAsset(OldScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.productName = "Obrona Krysztalu";
        PlayerSettings.companyName = "Henryk";
        AssetDatabase.SaveAssets();
        Debug.Log("ProjectSetup gotowe prefaby " + (tower != null) + " " + (enemy != null) + " " + (projectile != null) + " " + (crystal != null));
    }

    [MenuItem("Obrona Krysztalu/Zbuduj gre")]
    public static void Build()
    {
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Build/ObronaKrysztalu.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Wynik budowania: " + report.summary.result);
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }

    static void EnsureTagsAndLayers()
    {
        SerializedObject manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = manager.FindProperty("tags");
        foreach (string tag in ProjectLayers.Tags)
        {
            bool exists = false;
            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tag) exists = true;
            }
            if (exists) continue;
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        }
        SerializedProperty layers = manager.FindProperty("layers");
        for (int i = 0; i < ProjectLayers.Layers.Length; i++)
        {
            layers.GetArrayElementAtIndex(6 + i).stringValue = ProjectLayers.Layers[i];
        }
        manager.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
    }

    static void SetupCollisionMatrix()
    {
        int environment = LayerMask.NameToLayer(ProjectLayers.Environment);
        int gameplay = LayerMask.NameToLayer(ProjectLayers.Gameplay);
        int decoration = LayerMask.NameToLayer(ProjectLayers.Decoration);
        for (int layer = 0; layer < 32; layer++)
        {
            Physics.IgnoreLayerCollision(decoration, layer, true);
            Physics.IgnoreLayerCollision(environment, layer, true);
        }
        Physics.IgnoreLayerCollision(gameplay, gameplay, false);
    }

    static Material CreateMaterial(string name, string shaderName, Color color, float gloss)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(shaderName));
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = Shader.Find(shaderName);
        material.color = color;
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", gloss);
        EditorUtility.SetDirty(material);
        return material;
    }

    static T LoadPrefab<T>(string name) where T : Component
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + name + ".prefab");
        if (prefab == null) Debug.LogError("Brak prefabu: " + name);
        return prefab != null ? prefab.GetComponent<T>() : null;
    }

    static void CreatePrefab<T>(string name, string tag, System.Action<GameObject> extra) where T : Component
    {
        GameObject go = new GameObject(name);
        go.tag = tag;
        go.layer = LayerMask.NameToLayer(ProjectLayers.Gameplay);
        go.AddComponent<T>();
        if (extra != null) extra(go);
        PrefabUtility.SaveAsPrefabAsset(go, PrefabFolder + "/" + name + ".prefab");
        Object.DestroyImmediate(go);
    }

    static void SetupEnemyPhysics(GameObject go)
    {
        Rigidbody body = go.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        SphereCollider area = go.AddComponent<SphereCollider>();
        area.radius = 0.3f;
        area.center = new Vector3(0f, 0.25f, 0f);
    }

    static void SetupCrystalTrigger(GameObject go)
    {
        Transform spin = new GameObject("Spin").transform;
        spin.SetParent(go.transform, false);
        spin.gameObject.AddComponent<RotateMarker>();
        SerializedObject gate = new SerializedObject(go.GetComponent<CrystalGate>());
        gate.FindProperty("modelRoot").objectReferenceValue = spin;
        gate.ApplyModifiedPropertiesWithoutUndo();
        SphereCollider area = go.GetComponent<SphereCollider>();
        area.isTrigger = true;
        area.radius = 0.6f;
        area.center = new Vector3(0f, 0.4f, 0f);
    }
}
