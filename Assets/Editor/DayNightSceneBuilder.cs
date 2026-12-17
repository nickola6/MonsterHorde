using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class DayNightSceneBuilder
{
    private const string ConfigFolder = "Assets/Configs/DayNight";
    private const string ConfigPath = ConfigFolder + "/DayNightConfig.asset";
    private const string EnemiesFolder = "Assets/Configs/Enemies/";
    private const string SpawnSpritesFolder = "Assets/Sprites/Spawn/";
    private const string FontAssetPath = "Assets/Font/Nunito SDF.asset";
    private const string DayNightRoot = "DayNight";
    private const string ResourceConfigsRoot = "ResourceConfigs";
    private const string EnemySpawnersRoot = "EnemySpawners";
    private const string TrapCrafterPath = "TrapConfigs/TrapCrafter";
    private const string TrapSpawnerPath = "TrapConfigs/TrapSpawner";
    private const string ResourceSpawnerPath = "ResourceConfigs/ResourceSpawner";
    private const string PlayerName = "Player";
    private const string ZombieSpawnerName = "ZombieSpawner";
    private const string NightOverlayObjectName = "NightOverlay";
    private const string NightOverlayImageName = "Image";
    private const string LegacyPlayerLightName = "NightLight";
    private const string LegacyNightMaskName = "NightMask";

    private const int LevelOneSpawnerCount = 3;
    private const int LevelOneZombiesPerSpawner = 2;
    private const float LevelOneSpawnInterval = 1f;
    private const float SpawnerCountHeight = 0.35f;
    private const float SpawnerCountFontSize = 3f;
    private const int SpawnerSortingOrder = 10;
    private const int NightOverlaySortingOrder = 90;
    private const float NightOverlayAlpha = 0.55f;
    private static readonly Color NightOverlayColor = new Color(0f, 0f, 0f, NightOverlayAlpha);

    private static readonly string[] EnemyConfigNames =
    {
        "ZombieSpawnConfig",
        "SkeletonSpawnConfig",
        "GhostSpawnConfig",
        "CreeperSpawnConfig",
        "VampireSpawnConfig"
    };

    private static readonly Vector2 DayNightPosition = new Vector2(0f, 0f);

    public static void ConfigureLevel()
    {
        EditorSceneManager.OpenScene(UiSceneBuilder.LevelScenePath, OpenSceneMode.Single);

        DayNightConfigSO config = EnsureConfig();
        FindRoot(ResourceConfigsRoot).SetActive(true);
        EnableRoot(EnemySpawnersRoot);
        SetupLevelOneSpawners();
        RemoveLegacyPlayerNightObjects(FindPlayer().transform);

        GameObject dayNightObject = EnsureDayNightObject();
        DayNightCycle cycle = dayNightObject.GetComponent<DayNightCycle>();
        WaveController waveController = dayNightObject.GetComponent<WaveController>();

        UiNode.SetField(cycle, "_config", config);
        UiNode.SetField(cycle, "_waveController", waveController);
        UiNode.SetField(cycle, "_resourceSpawner", FindComponent<ResourceSpawner>(ResourceSpawnerPath));
        UiNode.SetField(cycle, "_trapCrafter", FindComponent<TrapCrafter>(TrapCrafterPath));
        UiNode.SetField(cycle, "_trapPoints", FindTrapPoints());
        UiNode.SetField(cycle, "_damageWeapon", FindPlayerChild("DamageWeapon"));
        UiNode.SetField(cycle, "_harvestWeapon", FindPlayerChild("HarvestWeapon"));
        UiNode.SetField(cycle, "_nightLight", EnsureNightOverlay());

        EnemySpawner[] spawners = FindEnemySpawners();
        UiNode.SetField(waveController, "_config", config);
        UiNode.SetField(waveController, "_spawners", spawners);

        WireTrapPoints(FindComponent<TrapSpawner>(TrapSpawnerPath));
        WireSpawnerViews(config);
        UiNode.SetField(waveController, "_views", FindSpawnerViews());

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), UiSceneBuilder.LevelScenePath);
        UiSceneBuilderViews.BuildLevelHud();
        WireHudTimerRoot();
    }

    private static void WireHudTimerRoot()
    {
        GameObject dayTimer = FindByPath("HUD/DayTimer").gameObject;
        HudView hudView = Object.FindObjectOfType<HudView>();

        if (hudView == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет HudView в сцене");

        UiNode.SetField(hudView, "_timerRoot", dayTimer);
        EditorUtility.SetDirty(hudView);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), UiSceneBuilder.LevelScenePath);
    }

    private static void SetupLevelOneSpawners()
    {
        EnemySpawnConfigSO zombieConfig = LoadEnemyConfig("ZombieSpawnConfig");

        UiNode.SetField(zombieConfig, "_spawnCount", LevelOneZombiesPerSpawner);
        UiNode.SetField(zombieConfig, "_startDelay", 0f);
        UiNode.SetField(zombieConfig, "_spawnInterval", LevelOneSpawnInterval);
        UiNode.SetField(zombieConfig, "_initialPoolSize", LevelOneSpawnerCount * LevelOneZombiesPerSpawner);
        EditorUtility.SetDirty(zombieConfig);

        Transform root = FindByPath(EnemySpawnersRoot);
        Transform zombieTemplate = root.Find(ZombieSpawnerName);

        if (zombieTemplate == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет спавнера " + ZombieSpawnerName);

        int existingCount = 0;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);

            if (IsZombieSpawner(child))
            {
                child.gameObject.SetActive(true);
                existingCount++;
            }
            else
            {
                child.gameObject.SetActive(false);
            }
        }

        for (int i = existingCount; i < LevelOneSpawnerCount; i++)
            CreateZombieSpawner(root, zombieTemplate, i);

        RenameZombieSpawners(root, zombieTemplate);
        AssetDatabase.SaveAssets();
    }

    private static bool IsZombieSpawner(Transform child)
    {
        EnemySpawner spawner = child.GetComponent<EnemySpawner>();

        if (spawner == null)
            return false;

        EnemySpawnConfigSO spawnerConfig = GetSpawnerConfig(spawner);
        return spawnerConfig == LoadEnemyConfig("ZombieSpawnConfig");
    }

    private static void CreateZombieSpawner(Transform root, Transform template, int index)
    {
        GameObject created = Object.Instantiate(template.gameObject, root);
        Vector3 position = template.localPosition;
        position.x += index * 2f;
        created.transform.localPosition = position;
        created.gameObject.SetActive(true);
    }

    private static void RenameZombieSpawners(Transform root, Transform template)
    {
        int index = 0;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);

            if (IsZombieSpawner(child) == false)
                continue;

            index++;
            child.name = child == template ? ZombieSpawnerName : ZombieSpawnerName + " " + index;
        }
    }

    private static void RemoveLegacyPlayerNightObjects(Transform player)
    {
        RemoveChildIfExists(player, NightOverlayObjectName);
        RemoveChildIfExists(player, LegacyPlayerLightName);
        RemoveChildIfExists(player, LegacyNightMaskName);
    }

    private static void RemoveChildIfExists(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);

        if (child != null)
            Object.DestroyImmediate(child.gameObject);
    }

    private static DayNightConfigSO EnsureConfig()
    {
        DayNightConfigSO config = AssetDatabase.LoadAssetAtPath<DayNightConfigSO>(ConfigPath);

        if (config == null)
        {
            if (AssetDatabase.IsValidFolder(ConfigFolder) == false)
                AssetDatabase.CreateFolder("Assets/Configs", "DayNight");

            config = ScriptableObject.CreateInstance<DayNightConfigSO>();
            AssetDatabase.CreateAsset(config, ConfigPath);
        }

        UiNode.SetField(config, "_enemyConfigs", LoadEnemyConfigs());
        config.SetEnemyTypesPerWave(CreateEnemyTypesPerWave(config));
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();
        return config;
    }

    private static int[] CreateEnemyTypesPerWave(DayNightConfigSO config)
    {
        int[] typesPerWave = new int[config.WaveCount];
        int enemyConfigCount = EnemyConfigNames.Length;

        for (int i = 0; i < typesPerWave.Length; i++)
            typesPerWave[i] = Mathf.Min(i / 2 + 1, enemyConfigCount);

        return typesPerWave;
    }

    private static EnemySpawnConfigSO[] LoadEnemyConfigs()
    {
        EnemySpawnConfigSO[] configs = new EnemySpawnConfigSO[EnemyConfigNames.Length];

        for (int i = 0; i < EnemyConfigNames.Length; i++)
            configs[i] = LoadEnemyConfig(EnemyConfigNames[i]);

        return configs;
    }

    private static EnemySpawnConfigSO LoadEnemyConfig(string configName)
    {
        string path = EnemiesFolder + configName + ".asset";
        EnemySpawnConfigSO config = AssetDatabase.LoadAssetAtPath<EnemySpawnConfigSO>(path);

        if (config == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет конфига врага " + path);

        return config;
    }

    private static void EnableRoot(string rootName)
    {
        GameObject root = FindRoot(rootName);

        if (root == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет root " + rootName);

        root.SetActive(true);

        for (int i = 0; i < root.transform.childCount; i++)
            root.transform.GetChild(i).gameObject.SetActive(true);
    }

    private static GameObject EnsureDayNightObject()
    {
        GameObject root = FindRootOrNull(DayNightRoot);

        if (root == null)
        {
            root = new GameObject(DayNightRoot);
            root.transform.position = DayNightPosition;
        }

        UiNode.EnsureComponent<DayNightCycle>(root);
        UiNode.EnsureComponent<WaveController>(root);
        return root;
    }

    private static GameObject FindRootOrNull(string rootName)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            if (root.name == rootName) return root;

        return null;
    }

    private static T FindComponent<T>(string path) where T : Component
    {
        T component = FindByPath(path).GetComponent<T>();

        if (component == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет компонента " + typeof(T).Name + " по пути " + path);

        return component;
    }

    private static Transform FindByPath(string path)
    {
        string[] parts = path.Split('/');
        Transform current = FindRoot(parts[0]).transform;

        for (int i = 1; i < parts.Length; i++)
        {
            current = current.Find(parts[i]);

            if (current == null)
                throw new InvalidDataException("DayNightSceneBuilder: нет объекта " + path);
        }

        return current;
    }

    private static GameObject FindRoot(string rootName)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            if (root.name == rootName) return root;

        throw new InvalidDataException("DayNightSceneBuilder: нет root " + rootName);
    }

    private static EnemySpawner[] FindEnemySpawners()
    {
        Transform root = FindByPath(EnemySpawnersRoot);
        EnemySpawner[] spawners = new EnemySpawner[root.childCount];

        for (int i = 0; i < root.childCount; i++)
        {
            spawners[i] = root.GetChild(i).GetComponent<EnemySpawner>();

            if (spawners[i] == null)
                throw new InvalidDataException("DayNightSceneBuilder: нет EnemySpawner на " + root.GetChild(i).name);
        }

        return spawners;
    }

    private static EnemySpawnerView[] FindSpawnerViews()
    {
        Transform root = FindByPath(EnemySpawnersRoot);
        System.Collections.Generic.List<EnemySpawnerView> views = new();

        for (int i = 0; i < root.childCount; i++)
        {
            EnemySpawnerView view = root.GetChild(i).GetComponent<EnemySpawnerView>();

            if (view != null)
                views.Add(view);
        }

        return views.ToArray();
    }

    private static void WireTrapPoints(TrapSpawner spawner)
    {
        TrapCraftingPoint[] points = FindTrapPoints();

        for (int i = 0; i < points.Length; i++)
            UiNode.SetField(points[i], "_trapSpawner", spawner);
    }

    private static TrapCraftingPoint[] FindTrapPoints()
    {
        Transform crafter = FindByPath(TrapCrafterPath);
        TrapCraftingPoint[] points = new TrapCraftingPoint[crafter.childCount];

        for (int i = 0; i < crafter.childCount; i++)
        {
            points[i] = crafter.GetChild(i).GetComponent<TrapCraftingPoint>();

            if (points[i] == null)
                throw new InvalidDataException("DayNightSceneBuilder: нет TrapCraftingPoint на " + crafter.GetChild(i).name);
        }

        return points;
    }

    private static GameObject FindPlayer()
    {
        Transform player = FindByPath(PlayerName);
        return player.gameObject;
    }

    private static GameObject FindPlayerChild(string name)
    {
        Transform child = FindPlayer().transform.Find(name);

        if (child == null)
        {
            Transform[] all = FindPlayer().GetComponentsInChildren<Transform>(true);

            foreach (Transform candidate in all)
                if (candidate.name == name)
                    return candidate.gameObject;
        }

        if (child == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет объекта " + name + " у игрока");

        return child.gameObject;
    }

    private static NightLight EnsureNightOverlay()
    {
        GameObject root = EnsureRoot(NightOverlayObjectName);
        root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        root.transform.localScale = Vector3.one;

        Canvas canvas = UiNode.EnsureComponent<Canvas>(root);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = NightOverlaySortingOrder;
        canvas.pixelPerfect = false;

        CanvasScaler scaler = UiNode.EnsureComponent<CanvasScaler>(root);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        CanvasGroup group = UiNode.EnsureComponent<CanvasGroup>(root);
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        GameObject imageObject = EnsureChild(root.transform, NightOverlayImageName);
        UiNode.EnsureComponent<RectTransform>(imageObject);
        UiNode.Stretch(imageObject);

        Image image = UiNode.EnsureComponent<Image>(imageObject);
        image.sprite = null;
        image.color = NightOverlayColor;
        image.type = Image.Type.Simple;
        image.raycastTarget = false;

        NightLight nightLight = UiNode.EnsureComponent<NightLight>(root);
        UiNode.SetField(nightLight, "_canvasGroup", group);
        return nightLight;
    }

    private static GameObject EnsureRoot(string rootName)
    {
        GameObject root = FindRootOrNull(rootName);
        return root != null ? root : new GameObject(rootName);
    }

    private static void WireSpawnerViews(DayNightConfigSO config)
    {
        Transform root = FindByPath(EnemySpawnersRoot);

        for (int i = 0; i < root.childCount; i++)
        {
            Transform spawnerTransform = root.GetChild(i);
            EnemySpawner spawner = spawnerTransform.GetComponent<EnemySpawner>();
            EnemySpawnConfigSO spawnerConfig = GetSpawnerConfig(spawner);
            string enemyName = spawnerConfig.Prefab.name;

            GameObject ring = EnsureChild(spawnerTransform, "Area");
            SpriteRenderer ringRenderer = UiNode.EnsureComponent<SpriteRenderer>(ring);
            ringRenderer.sprite = LoadSprite(SpawnSpritesFolder + "Area.png");
            ringRenderer.color = Color.white;
            ringRenderer.sortingOrder = SpawnerSortingOrder;

            GameObject enemyObject = EnsureChild(spawnerTransform, "Enemy");
            SpriteRenderer enemyRenderer = UiNode.EnsureComponent<SpriteRenderer>(enemyObject);
            enemyRenderer.sprite = LoadSprite(SpawnSpritesFolder + enemyName + ".png");
            enemyRenderer.color = Color.white;
            enemyRenderer.sortingOrder = SpawnerSortingOrder + 1;

            GameObject countObject = EnsureChild(spawnerTransform, "Count");
            countObject.transform.localPosition = new Vector3(0.8f, 0.8f, 0f);
            TextMeshPro countText = countObject.GetComponent<TextMeshPro>();

            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);

            if (countText == null)
                countText = countObject.AddComponent<TextMeshPro>();

            if (font != null)
                countText.font = font;

            countText.text = spawnerConfig.SpawnCount.ToString();
            countText.fontSize = SpawnerCountFontSize;
            countText.alignment = TextAlignmentOptions.Center;
            countText.color = Color.white;
            countText.sortingOrder = SpawnerSortingOrder + 2;
            countText.rectTransform.sizeDelta = new Vector2(1.6f, SpawnerCountHeight);

            EnemySpawnerView view = UiNode.EnsureComponent<EnemySpawnerView>(spawnerTransform.gameObject);
            UiNode.SetField(view, "_areaRenderer", ringRenderer);
            UiNode.SetField(view, "_enemyRenderer", enemyRenderer);
            UiNode.SetField(view, "_countText", countText);
            UiNode.SetField(view, "_spawner", spawner);
        }
    }

    private static EnemySpawnConfigSO GetSpawnerConfig(EnemySpawner spawner)
    {
        SerializedObject serialized = new SerializedObject(spawner);
        EnemySpawnConfigSO spawnerConfig = serialized.FindProperty("_config").objectReferenceValue as EnemySpawnConfigSO;

        if (spawnerConfig == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет конфига врага у спавнера " + spawner.name);

        return spawnerConfig;
    }

    private static GameObject EnsureChild(Transform parent, string name)
    {
        Transform child = parent.Find(name);

        if (child != null)
            return child.gameObject;

        GameObject created = new GameObject(name);
        created.transform.SetParent(parent, false);
        created.transform.localPosition = Vector3.zero;
        return created;
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);

        if (sprite == null)
            throw new InvalidDataException("DayNightSceneBuilder: нет спрайта " + path);

        return sprite;
    }
}

