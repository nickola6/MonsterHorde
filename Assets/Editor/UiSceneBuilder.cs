using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

public static class UiSceneBuilder
{
    public const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    public const string LevelScenePath = "Assets/Scenes/Level 1.unity";

    private const string SpritesFolder = "Assets/Sprites/UI/";
    private const string FontFolder = "Assets/Font/";
    private const string FontPath = FontFolder + "Localized/Nunito-SemiBold.ttf";
    private const string FontAssetPath = FontFolder + "Nunito SDF.asset";
    private const string FontAssetName = "Nunito SDF";
    private const string MissingGlyphsPath = FontFolder + "missing_glyphs.txt";

    private const int AtlasSamplingPointSize = 90;
    private const int AtlasPadding = 9;
    private const int AtlasSize = 1024;
    private const int SpriteMaxTextureSize = 1024;
    private const int BorderBottom = 0;
    private const int BorderLeft = 1;
    private const int BorderTop = 2;
    private const int BorderRight = 3;

    private const string Characters =
        "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyzıİşŞğĞçÇöÖüÜ" +
        "0123456789:/-–()!?%.,…×/ ";

    private static readonly string[] SpriteNames =
    {
        "Panel.png",
        "Panel Outer.png",
        "Panel Brown.png",
        "Long Square Back.png",
        "Long Square Outer.png",
        "Progress Bar.png",
        "Progress Bar Background.png",
        "Store Skyblue.png",
        "Divider.png",
        "Handle Inner.png"
    };

    public static void ConfigureAll()
    {
        ConfigureSpriteImporters();
        CreateFontAsset();
        UiSceneBuilderViews.BuildMainMenuScene();
        UiSceneBuilderViews.BuildLevelHud();
        ConfigureBuildSettings();
    }

    public static void BuildMainMenuScene()
    {
        UiSceneBuilderViews.BuildMainMenuScene();
    }

    public static void BuildLevelHud()
    {
        UiSceneBuilderViews.BuildLevelHud();
    }

    public static void ConfigureSpriteImporters()
    {
        for (int i = 0; i < SpriteNames.Length; i++)
            ConfigureSprite(SpriteNames[i]);
    }

    public static void CreateFontAsset()
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

        if (font == null)
            throw new InvalidDataException("UiSceneBuilder: не найден шрифт по пути " + FontPath);

        TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(font, AtlasSamplingPointSize, AtlasPadding,
            GlyphRenderMode.SDFAA, AtlasSize, AtlasSize, AtlasPopulationMode.Dynamic, true);

        if (created == null)
            throw new System.InvalidOperationException("UiSceneBuilder: не удалось создать Font Asset из " + FontPath);

        created.name = FontAssetName;
        AssetDatabase.DeleteAsset(FontAssetPath);
        AssetDatabase.CreateAsset(created, FontAssetPath);

        Texture2D atlas = created.atlasTexture;
        Material material = created.material;

        if (atlas != null)
        {
            atlas.name = FontAssetName + " Atlas";
            AssetDatabase.AddObjectToAsset(atlas, created);
        }

        if (material != null)
        {
            material.name = FontAssetName + " Material";
            AssetDatabase.AddObjectToAsset(material, created);
        }

        EditorUtility.SetDirty(created);
        AssetDatabase.SaveAssets();

        TMP_FontAsset asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        asset.TryAddCharacters(Characters, out string missingCharacters);
        asset.ReadFontAssetDefinition();

        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();

        if (string.IsNullOrEmpty(missingCharacters) == false)
            File.WriteAllText(MissingGlyphsPath, missingCharacters);
    }

    public static void ConfigureBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuScenePath, true),
            new EditorBuildSettingsScene(LevelScenePath, true)
        };
    }

    private static void ConfigureSprite(string spriteName)
    {
        string assetPath = SpritesFolder + spriteName;
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;

        if (importer == null)
            throw new InvalidDataException("UiSceneBuilder: не найден TextureImporter по пути " + assetPath);

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        Vector4 currentBorder = new Vector4(settings.spriteBorder[BorderLeft], settings.spriteBorder[BorderBottom],
            settings.spriteBorder[BorderRight], settings.spriteBorder[BorderTop]);

        settings.textureType = TextureImporterType.Sprite;
        settings.spriteMode = (int)SpriteImportMode.Single;
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteBorder = currentBorder;
        settings.mipmapEnabled = false;
        settings.maxTextureSize = SpriteMaxTextureSize;

        importer.SetTextureSettings(settings);
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
