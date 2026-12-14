using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class UiPreviewBuilder
{
    private const int PreviewWidth = 1920;
    private const int PreviewHeight = 1080;
    private const string PreviewFolder = "Preview";
    private const string MainMenuPreview = "main_menu.png";
    private const string UpgradesPreview = "upgrades.png";
    private const string SettingsPreview = "settings.png";
    private const string HudPreview = "hud.png";
    private const string PausePreview = "pause.png";
    private const string LevelSettingsPreview = "level_settings.png";
    private const string WeaponSelectPreview = "weapon_select.png";
    private const string RevivePreview = "revive.png";
    private const string DefeatPreview = "defeat.png";
    private const string UpgradesScreenName = "Screen_Upgrades";
    private const string SettingsScreenName = "Screen_Settings";
    private const string PauseScreenName = "PauseScreen";
    private const string WeaponSelectScreenName = "Screen_WeaponSelect";
    private const string ReviveScreenName = "Screen_Revive";
    private const string DefeatScreenName = "Screen_Defeat";
    private const string OverlayName = "Preview Overlay";
    private const string GuideName = "Guide";
    private const float GuideAlpha = 0.35f;

    private static readonly Color GuideColor = new Color(0f, 1f, 0.4f, GuideAlpha);

    [MenuItem("Tools/Build UI Previews")]
    public static void BuildPreviews()
    {
        Directory.CreateDirectory(PreviewFolder);

        Scene menu = EditorSceneManager.OpenScene(UiSceneBuilder.MainMenuScenePath, OpenSceneMode.Single);
        Capture(menu, MainMenuPreview, false);

        SetActive(menu, UpgradesScreenName, true);
        Capture(menu, UpgradesPreview, false);

        SetActive(menu, SettingsScreenName, true);
        Capture(menu, SettingsPreview, false);

        Scene level = EditorSceneManager.OpenScene(UiSceneBuilder.LevelScenePath, OpenSceneMode.Single);
        Capture(level, HudPreview, false);

        SetActive(level, PauseScreenName, true);
        Capture(level, PausePreview, false);

        SetActive(level, PauseScreenName, false);
        SetActive(level, SettingsScreenName, true);
        Capture(level, LevelSettingsPreview, false);

        SetActive(level, SettingsScreenName, false);
        SetActive(level, WeaponSelectScreenName, true);
        Capture(level, WeaponSelectPreview, false);

        SetActive(level, WeaponSelectScreenName, false);
        SetActive(level, ReviveScreenName, true);
        Capture(level, RevivePreview, false);

        SetActive(level, ReviveScreenName, false);
        SetActive(level, DefeatScreenName, true);
        Capture(level, DefeatPreview, false);

        Scene menuGuides = EditorSceneManager.OpenScene(UiSceneBuilder.MainMenuScenePath, OpenSceneMode.Single);
        Capture(menuGuides, "main_menu_guides.png", true);

        SetActive(menuGuides, UpgradesScreenName, true);
        Capture(menuGuides, "upgrades_guides.png", true);

        SetActive(menuGuides, SettingsScreenName, true);
        Capture(menuGuides, "settings_guides.png", true);
    }

    private static void SetActive(Scene scene, string objectName, bool active)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform found = FindByName(root.transform, objectName);

            if (found != null)
            {
                found.gameObject.SetActive(active);
                return;
            }
        }
    }

    private static Transform FindByName(Transform parent, string objectName)
    {
        if (parent.name == objectName)
            return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform found = FindByName(parent.GetChild(i), objectName);

            if (found != null)
                return found;
        }

        return null;
    }

    private static void Capture(Scene scene, string fileName, bool withGuides)
    {
        if (withGuides)
            BuildOverlay(scene);

        Camera camera = FindCamera(scene);

        if (camera == null)
            throw new System.InvalidOperationException("UiPreviewBuilder: в сцене нет камеры");

        RenderTexture target = new RenderTexture(PreviewWidth, PreviewHeight, 24);
        Texture2D image = new Texture2D(PreviewWidth, PreviewHeight, TextureFormat.RGB24, false);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        image.ReadPixels(new Rect(0, 0, PreviewWidth, PreviewHeight), 0, 0);
        image.Apply();
        RenderTexture.active = null;
        camera.targetTexture = null;
        File.WriteAllBytes(Path.Combine(PreviewFolder, fileName), image.EncodeToPNG());

        Object.DestroyImmediate(image);
        target.Release();
        Object.DestroyImmediate(target);
    }

    private static Camera FindCamera(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Camera camera = root.GetComponent<Camera>();

            if (camera != null)
                return camera;
        }

        return Camera.main;
    }

    private static void BuildOverlay(Scene scene)
    {
        GameObject canvasObject = new GameObject(OverlayName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = FindCamera(scene);
        canvas.sortingOrder = 500;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(PreviewWidth, PreviewHeight);
        scaler.matchWidthOrHeight = 0.5f;

        foreach (GameObject root in scene.GetRootGameObjects())
            AddGuides(root.transform, canvasObject.transform);
    }

    private static void AddGuides(Transform source, Transform target)
    {
        for (int i = 0; i < source.childCount; i++)
        {
            Transform child = source.GetChild(i);

            if (child.GetComponent<Graphic>() != null && child.gameObject.activeSelf)
                AddGuide(child, target);

            AddGuides(child, target);
        }
    }

    private static void AddGuide(Transform source, Transform target)
    {
        GameObject guide = new GameObject(source.name + "_guide", typeof(RectTransform), typeof(Image));
        guide.transform.SetParent(target, false);

        RectTransform rect = guide.GetComponent<RectTransform>();
        RectTransform sourceRect = source.GetComponent<RectTransform>();
        Vector3[] corners = new Vector3[4];
        sourceRect.GetWorldCorners(corners);
        Camera camera = target.GetComponent<Canvas>().worldCamera;
        Vector2 min = camera.WorldToScreenPoint(corners[0]);
        Vector2 max = camera.WorldToScreenPoint(corners[2]);
        float scale = PreviewHeight / (float)Screen.height;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(min.x * scale, min.y * scale);
        rect.sizeDelta = new Vector2((max.x - min.x) * scale, (max.y - min.y) * scale);

        Image image = guide.GetComponent<Image>();
        image.color = GuideColor;
        image.raycastTarget = false;
    }
}
