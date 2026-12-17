using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal static class UiSceneBuilderViews
{
    private const string FontAssetPath = "Assets/Font/Nunito SDF.asset";
    private const string SpritesFolder = "Assets/Sprites/UI/";
    private const string IconsFolder = SpritesFolder + "Icons/";
    private const string OverlaysFolder = "Assets/Prefabs/UI/Overlays/";

    private const float ReferenceWidth = 1920f;
    private const float ReferenceHeight = 1080f;
    private const float Half = 0.5f;
    private const float EdgeOffset = 40f;
    private const float PanelInset = 24f;
    private const float RowHeight = 84f;
    private const float RowSpacing = 16f;
    private const float ButtonFontSize = 36f;
    private const float TitleFontSize = 56f;
    private const float ValueFontSize = 44f;

    private const int MainMenuSceneIndex = 0;
    private const int LevelSceneIndex = 1;
    private const int PanelSortingOrder = 50;
    private const int HudSortingOrder = 100;

    private static readonly Color PanelColor = new Color(0.12f, 0.12f, 0.14f, 0.88f);
    private static readonly Color ScrimColor = new Color(0f, 0f, 0f, 0.6f);
    private static readonly Color CameraColor = new Color(0.192f, 0.302f, 0.475f, 1f);
    private static readonly Color BadgeColor = new Color(0.9f, 0.15f, 0.15f, 1f);

    public static void BuildMainMenuScene()
    {
        UiNode.UseFont(LoadFont());
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera();
        CreateEventSystem();

        GameObject canvas = CreateUiCanvas("UI", PanelSortingOrder);
        GameObject services = CreatePlainObject("Services", null);

        GameObject settingsScreen = CreateSettingsScreen(canvas);
        GameObject upgradesScreen = CreateUpgradesScreen(canvas);
        GameObject mainScreen = CreateMainScreen(canvas);
        settingsScreen.transform.SetAsLastSibling();
        upgradesScreen.transform.SetAsLastSibling();

        WireMainMenu(mainScreen, settingsScreen, upgradesScreen, services);

        settingsScreen.SetActive(false);
        upgradesScreen.SetActive(false);

        UiPrefabExporter.Export(settingsScreen, OverlaysFolder + "Screen_Settings.prefab");
        EditorSceneManager.SaveScene(scene, UiSceneBuilder.MainMenuScenePath);
    }

    public static void BuildLevelHud()
    {
        UiNode.UseFont(LoadFont());
        Scene scene = EditorSceneManager.OpenScene(UiSceneBuilder.LevelScenePath, OpenSceneMode.Single);
        RemoveIfExists("HUD");
        RemoveIfExists("EventSystem");

        CreateEventSystem();

        GameObject hud = CreateUiCanvas("HUD", HudSortingOrder);
        GameObject services = CreatePlainObject("UI Services", hud.transform);
        GameObject pauseServiceObject = CreatePlainObject("PauseService", null);
        PauseService pauseService = pauseServiceObject.AddComponent<PauseService>();
        GameSettings settings = services.AddComponent<GameSettings>();

        GameObject settingsScreen = CreateSettingsScreen(hud);
        GameObject pauseScreen = CreatePauseScreen(hud);
        GameObject weaponScreen = CreateWeaponSelectScreen(hud);
        GameObject reviveScreen = CreateReviveScreen(hud);
        GameObject defeatScreen = CreateDefeatScreen(hud);
        HudBars bars = CreateHudBars(hud);

        PauseView pauseView = hud.AddComponent<PauseView>();
        UiNode.SetField(pauseView, "_pauseButton", bars.PauseButton);
        UiNode.SetField(pauseView, "_resumeButton", pauseScreen.transform.Find("Panel/ButtonResume").GetComponent<Button>());
        UiNode.SetField(pauseView, "_settingsButton", pauseScreen.transform.Find("Panel/ButtonSettings").GetComponent<Button>());
        UiNode.SetField(pauseView, "_homeButton", pauseScreen.transform.Find("Panel/ButtonHome").GetComponent<Button>());
        UiNode.SetField(pauseView, "_pauseScreen", pauseScreen);
        UiNode.SetField(pauseView, "_settingsScreen", settingsScreen.GetComponent<SettingsView>());
        UiNode.SetField(pauseView, "_pauseService", pauseService);
        UiNode.SetField(pauseView, "_mainMenuSceneIndex", MainMenuSceneIndex);
        UiNode.SetField(settingsScreen.GetComponent<SettingsView>(), "_settings", settings);

        settingsScreen.SetActive(false);
        pauseScreen.SetActive(false);
        weaponScreen.SetActive(false);
        reviveScreen.SetActive(false);
        defeatScreen.SetActive(false);

        UiPrefabExporter.Export(settingsScreen, OverlaysFolder + "Screen_Settings.prefab");
        UiPrefabExporter.Export(pauseScreen, OverlaysFolder + "PauseScreen.prefab");
        UiPrefabExporter.Export(weaponScreen, OverlaysFolder + "Screen_WeaponSelect.prefab");
        UiPrefabExporter.Export(reviveScreen, OverlaysFolder + "Screen_Revive.prefab");
        UiPrefabExporter.Export(defeatScreen, OverlaysFolder + "Screen_Defeat.prefab");
        EditorSceneManager.SaveScene(scene, UiSceneBuilder.LevelScenePath);
    }

    private static GameObject CreateMainScreen(GameObject parent)
    {
        GameObject screen = CreateOverlayRoot(parent, "Screen_Main");
        GameObject header = CreateHeader(screen);
        UiNode.CreateIcon(screen, "MapIcon", null, 420f, new Vector2(Half, Half), new Vector2(0f, 30f));
        UiNode.CreateButton(screen, "ArrowLeft", Sprite("Left.png"), new Vector2(120f, 120f), new Vector2(0f, Half), new Vector2(EdgeOffset, 30f), new Vector2(0f, Half));
        UiNode.CreateButton(screen, "ArrowRight", Sprite("Right.png"), new Vector2(120f, 120f), new Vector2(1f, Half), new Vector2(-EdgeOffset, 30f), new Vector2(1f, Half));

        GameObject coins = UiNode.CreateArea(screen, "Coins", Vector2.one, new Vector2(-EdgeOffset, -EdgeOffset), new Vector2(260f, 72f));
        UiNode.SetAnchored(coins, Vector2.one, Vector2.one, Vector2.one, new Vector4(-EdgeOffset, -EdgeOffset, 260f, 72f));
        CreateCoinReadout(coins);
        CreateSideButtons(screen);
        CreateStartButton(screen);
        return screen;
    }

    private static GameObject CreateHeader(GameObject parent)
    {
        GameObject header = UiNode.CreatePlain("Header", parent.transform);
        UiNode.SetAnchored(header, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(Half, 1f), new Vector4(0f, -PanelInset, -2f * EdgeOffset, 200f));
        UiNode.CreateLabel(header, "LevelCaption", "УРОВЕНЬ", 36f, new Vector2(320f, 60f), new Vector2(0f, -20f), new Vector2(Half, 1f), new Vector2(Half, 1f));
        UiNode.CreateLabel(header, "LevelNumber", "1", 64f, new Vector2(320f, 100f), new Vector2(0f, -82f), new Vector2(Half, 1f), new Vector2(Half, 1f));
        UiNode.CreateLabel(header, "LevelTitle", "ЛЕСНОЙ ОХОТНИК", 40f, new Vector2(900f, 70f), new Vector2(0f, -150f), new Vector2(Half, 1f), new Vector2(Half, 1f));
        return header;
    }

    private static void CreateSideButtons(GameObject parent)
    {
        GameObject settings = UiNode.CreateButton(parent, "ButtonSettings", Sprite("Settings.png"), new Vector2(100f, 100f), new Vector2(0f, 1f), new Vector2(EdgeOffset, -EdgeOffset), new Vector2(0f, 1f));
        settings.transform.SetAsFirstSibling();
        GameObject improvements = UiNode.CreateTextButton(parent, "ButtonImprovements", "Улучшения", Sprite("Up.png"), ButtonFontSize,
            new Vector2(360f, 96f), new Vector2(0f, 1f), new Vector2(EdgeOffset, -160f));
        GameObject badge = UiNode.CreateIcon(improvements, "AttentionBadge", Sprite("Question Mark.png"), 64f, Vector2.one, new Vector2(16f, 16f));
        badge.GetComponent<Image>().color = BadgeColor;
        badge.AddComponent<AttentionBadge>();
        GameObject leaderboard = UiNode.CreateTextButton(parent, "ButtonLeaderboard", "Лидерборд", Sprite("Rank - Copy.png"), ButtonFontSize,
            new Vector2(360f, 96f), new Vector2(0f, 1f), new Vector2(EdgeOffset, -272f));
        leaderboard.GetComponent<Button>().interactable = false;
    }

    private static void CreateStartButton(GameObject parent)
    {
        GameObject start = UiNode.CreateButton(parent, "ButtonStart", Sprite("Store Skyblue.png"), new Vector2(420f, 140f), Vector2.zero, new Vector2(EdgeOffset, EdgeOffset), Vector2.zero);
        UiNode.CreateIcon(start, "Icon", Sprite("Play.png"), 84f, new Vector2(0f, 0.5f), new Vector2(40f, 0f));
        UiNode.CreateLabel(start, "Label", "Начать Бой", 48f, new Vector2(260f, 90f), new Vector2(40f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
    }

    private static GameObject CreateCoinReadout(GameObject parent)
    {
        UiNode.CreateBackdrop(parent, UiNode.BackdropInset);
        UiNode.CreateIcon(parent, "Icon", LoadCoinIcon(), 64f, new Vector2(0f, 0.5f), new Vector2(4f, 0f));
        UiNode.CreateLabel(parent, "Amount", "0", ValueFontSize, new Vector2(170f, 64f), new Vector2(80f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        return parent;
    }

    private static GameObject CreateUpgradesScreen(GameObject parent)
    {
        GameObject screen = CreateOverlayRoot(parent, "Screen_Upgrades");
        UiNode.CreateLabel(screen, "Title", "Улучшения", TitleFontSize, new Vector2(700f, 90f), new Vector2(0f, -30f), new Vector2(Half, 1f), new Vector2(Half, 1f));

        GameObject grid = UiNode.CreatePlain("Grid", screen.transform);
        UiNode.SetAnchored(grid, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(Half, Half), new Vector4(0f, 30f, 1160f, 640f));
        GridLayoutGroup layout = grid.AddComponent<GridLayoutGroup>();
        layout.padding = new RectOffset(40, 40, 20, 20);
        layout.cellSize = new Vector2(250f, 150f);
        layout.spacing = new Vector2(24f, 24f);
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = 4;
        layout.childAlignment = TextAnchor.UpperCenter;

        for (int i = 0; i < 8; i++)
        {
            GameObject card = UiNode.CreateSolidPanel(grid, "Card_" + (i + 1), PanelColor, false);
            UiNode.CreateBackdrop(card, UiNode.BackdropInset);
            UiNode.CreateIcon(card, "Icon", null, 60f, new Vector2(Half, 1f), new Vector2(0f, -16f));
            UiNode.CreateLabel(card, "Title", string.Empty, 26f, new Vector2(210f, 40f), new Vector2(0f, -64f), new Vector2(Half, 1f), new Vector2(Half, 1f));
            UiNode.CreateLabel(card, "Level", "Ур. 1", 26f, new Vector2(210f, 36f), new Vector2(0f, 10f), new Vector2(Half, 0f), new Vector2(Half, 0f));
            UiNode.CreateIcon(card, "Lock", Sprite("Lock.png"), 52f, Vector2.one, new Vector2(-10f, -10f));
        }

        GameObject footer = UiNode.CreatePlain("Footer", screen.transform);
        UiNode.SetAnchored(footer, new Vector2(Half, 0f), new Vector2(Half, 0f), new Vector2(Half, 0f), new Vector4(0f, 30f, 1200f, 96f));
        HorizontalLayoutGroup footerLayout = footer.AddComponent<HorizontalLayoutGroup>();
        footerLayout.spacing = 24f;
        footerLayout.childAlignment = TextAnchor.MiddleCenter;
        footerLayout.childControlWidth = false;
        footerLayout.childControlHeight = false;
        footerLayout.childForceExpandWidth = false;
        footerLayout.childForceExpandHeight = false;

        GameObject upgrade = UiNode.CreateTextButton(footer, "ButtonUpgrade", "Прокачать", LoadCoinIcon(), ButtonFontSize, new Vector2(320f, 96f), Vector2.one, Vector2.zero);
        upgrade.GetComponent<Button>().interactable = false;
        GameObject free = UiNode.CreateTextButton(footer, "ButtonFree", "Бесплатно", Sprite("Ad.png"), ButtonFontSize, new Vector2(320f, 96f), Vector2.one, Vector2.zero);
        free.GetComponent<Button>().interactable = false;
        GameObject back = UiNode.CreateTextButton(footer, "ButtonBack", "Назад", Sprite("Return.png"), ButtonFontSize, new Vector2(240f, 96f), Vector2.one, Vector2.zero);

        UpgradesView view = screen.AddComponent<UpgradesView>();
        UiNode.SetField(view, "_backButton", back.GetComponent<Button>());
        return screen;
    }

    private static GameObject CreateSettingsScreen(GameObject parent)
    {
        GameObject screen = CreateOverlayRoot(parent, "Screen_Settings");
        GameObject panel = UiNode.CreateSolidPanel(screen, "Panel", PanelColor, true);
        UiNode.SetAnchored(panel, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(Half, Half), new Vector4(0f, 0f, 780f, 880f));
        UiNode.CreateBackdrop(panel, UiNode.BackdropInset);

        UiNode.CreateLabel(panel, "Title", "Настройки", TitleFontSize, new Vector2(640f, 76f), new Vector2(0f, -20f), new Vector2(Half, 1f), new Vector2(Half, 1f));

        GameObject rows = UiNode.CreatePlain("Rows", panel.transform);
        UiNode.SetAnchored(rows, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector4(0f, -110f, 680f, 520f));
        VerticalLayoutGroup layout = rows.AddComponent<VerticalLayoutGroup>();
        layout.spacing = RowSpacing;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        Toggle music = CreateToggleRow(rows, "Row_Music", "Музыка", Sprite("White Music.png"));
        Toggle sounds = CreateToggleRow(rows, "Row_Sounds", "Звуки", Sprite("Volume.png"));
        Toggle damage = CreateToggleRow(rows, "Row_DamageNumbers", "Цифры урона", Sprite("White Cross Arows.png"));
        Toggle joystick = CreateToggleRow(rows, "Row_Joystick", "Плавающий джойстик", Sprite("Handle Inner.png"));
        Button language = CreateLanguageRow(rows);

        GameObject footer = UiNode.CreatePlain("Footer", panel.transform);
        UiNode.SetAnchored(footer, new Vector2(Half, 0f), new Vector2(Half, 0f), new Vector2(Half, 0f), new Vector4(0f, 24f, 720f, 96f));
        Button close = UiNode.CreateTextButton(footer, "ButtonClose", "Закрыть", Sprite("Ok.png"), ButtonFontSize, new Vector2(220f, 96f), Vector2.one, Vector2.zero).GetComponent<Button>();
        Button home = UiNode.CreateTextButton(footer, "ButtonHome", "Главное меню", Sprite("Home.png"), ButtonFontSize, new Vector2(320f, 96f), Vector2.one, Vector2.zero).GetComponent<Button>();
        Button resume = UiNode.CreateTextButton(footer, "ButtonResume", "Продолжить", Sprite("Play.png"), ButtonFontSize, new Vector2(300f, 96f), Vector2.one, Vector2.zero).GetComponent<Button>();
        HorizontalLayoutGroup footerLayout = footer.AddComponent<HorizontalLayoutGroup>();
        footerLayout.spacing = 16f;
        footerLayout.childAlignment = TextAnchor.MiddleCenter;
        footerLayout.childControlWidth = false;
        footerLayout.childControlHeight = false;
        footerLayout.childForceExpandWidth = false;
        footerLayout.childForceExpandHeight = false;

        SettingsView view = screen.AddComponent<SettingsView>();
        UiNode.SetField(view, "_closeButton", close);
        UiNode.SetField(view, "_homeButton", home);
        UiNode.SetField(view, "_resumeButton", resume);
        UiNode.SetField(view, "_languageButton", language);
        UiNode.SetField(view, "_musicToggle", music);
        UiNode.SetField(view, "_soundsToggle", sounds);
        UiNode.SetField(view, "_damageNumbersToggle", damage);
        UiNode.SetField(view, "_joystickToggle", joystick);
        return screen;
    }

    private static Toggle CreateToggleRow(GameObject rows, string name, string label, Sprite icon)
    {
        GameObject row = UiNode.CreatePlain(name, rows.transform);
        UiNode.SetAnchored(row, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(Half, 1f), new Vector4(0f, 0f, 0f, RowHeight));
        LayoutElement element = row.AddComponent<LayoutElement>();
        element.preferredHeight = RowHeight;
        element.preferredWidth = 680f;

        GameObject graphic = UiNode.CreateImage(row, "ToggleGraphic", Sprite("Long Square Back.png"), Color.white, Image.Type.Sliced);
        UiNode.SetRect(graphic, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(112f, 56f));
        GameObject knob = UiNode.CreateImage(row, "Knob", Sprite("Handle Inner.png"), Color.white, Image.Type.Simple);
        UiNode.SetRect(knob, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(48f, 48f));
        UiNode.CreateIcon(row, "Icon", icon, 48f, new Vector2(0f, 0.5f), new Vector2(150f, 0f));
        UiNode.CreateLabel(row, "Label", label, 34f, new Vector2(440f, 60f), new Vector2(190f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));

        Toggle toggle = row.AddComponent<Toggle>();
        toggle.targetGraphic = graphic.GetComponent<Image>();
        toggle.graphic = knob.GetComponent<Image>();
        toggle.transition = Selectable.Transition.None;
        return toggle;
    }

    private static Button CreateLanguageRow(GameObject rows)
    {
        GameObject row = UiNode.CreateButton(rows, "ButtonLanguage", Sprite("Long Square Back.png"), new Vector2(680f, RowHeight), Vector2.one, Vector2.zero, Vector2.one);
        LayoutElement element = row.AddComponent<LayoutElement>();
        element.preferredHeight = RowHeight;
        element.preferredWidth = 680f;
        UiNode.CreateIcon(row, "Icon", null, 48f, new Vector2(0f, 0.5f), new Vector2(150f, 0f));
        UiNode.CreateLabel(row, "Label", "Язык: RU", 34f, new Vector2(440f, 60f), new Vector2(190f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));
        return row.GetComponent<Button>();
    }

    private static GameObject CreatePauseScreen(GameObject parent)
    {
        GameObject screen = CreateOverlayRoot(parent, "PauseScreen");
        GameObject panel = UiNode.CreateSolidPanel(screen, "Panel", PanelColor, true);
        UiNode.SetAnchored(panel, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(Half, Half), new Vector4(0f, 0f, 660f, 580f));
        UiNode.CreateBackdrop(panel, UiNode.BackdropInset);

        UiNode.CreateLabel(panel, "Title", "ПАУЗА", 64f, new Vector2(560f, 90f), new Vector2(0f, -20f), new Vector2(Half, 1f), new Vector2(Half, 1f));
        UiNode.CreateTextButton(panel, "ButtonResume", "Продолжить", Sprite("Play.png"), 40f, new Vector2(420f, 96f), new Vector2(Half, 1f), new Vector2(0f, -140f));
        UiNode.CreateTextButton(panel, "ButtonSettings", "Настройки", Sprite("Settings.png"), 40f, new Vector2(420f, 96f), new Vector2(Half, 1f), new Vector2(0f, -260f));
        UiNode.CreateTextButton(panel, "ButtonHome", "Главное меню", Sprite("Home.png"), 40f, new Vector2(420f, 96f), new Vector2(Half, 0f), new Vector2(0f, 30f));
        return screen;
    }

    private static GameObject CreateWeaponSelectScreen(GameObject parent)
    {
        GameObject screen = CreateOverlayRoot(parent, "Screen_WeaponSelect");
        GameObject panel = UiNode.CreateSolidPanel(screen, "Panel", PanelColor, true);
        UiNode.SetAnchored(panel, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(Half, Half), new Vector4(0f, 0f, 1000f, 620f));
        UiNode.CreateBackdrop(panel, UiNode.BackdropInset);
        UiNode.CreateLabel(panel, "Title", "Выберите Пушку", TitleFontSize, new Vector2(900f, 80f), new Vector2(0f, -20f), new Vector2(Half, 1f), new Vector2(Half, 1f));

        GameObject row = UiNode.CreatePlain("Cards", panel.transform);
        UiNode.SetAnchored(row, new Vector2(Half, 0.5f), new Vector2(Half, 0.5f), new Vector2(Half, 0.5f), new Vector4(0f, 0f, 930f, 360f));
        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 30f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        for (int i = 0; i < 3; i++)
            CreateWeaponCard(row, i + 1);

        UiNode.CreateTextButton(panel, "ButtonRefresh", "Обновить", Sprite("Ad.png"), 36f, new Vector2(360f, 90f), new Vector2(Half, 0f), new Vector2(0f, 30f));
        return screen;
    }

    private static void CreateWeaponCard(GameObject parent, int index)
    {
        GameObject card = UiNode.CreateButton(parent, "Weapon_" + index, Sprite("Long Square Back.png"), new Vector2(280f, 340f), Vector2.one, Vector2.zero, Vector2.one);
        UiNode.CreateBackdrop(card, UiNode.BackdropInset);
        UiNode.CreateIcon(card, "Icon", null, 140f, new Vector2(Half, 1f), new Vector2(0f, -50f));
        UiNode.CreateLabel(card, "Title", string.Empty, 34f, new Vector2(240f, 50f), new Vector2(0f, -190f), new Vector2(Half, 1f), new Vector2(Half, 1f));
        UiNode.CreateLabel(card, "Description", string.Empty, 24f, new Vector2(240f, 70f), new Vector2(0f, 20f), new Vector2(Half, 0f), new Vector2(Half, 0f));
    }

    private static GameObject CreateReviveScreen(GameObject parent)
    {
        GameObject screen = CreateOverlayRoot(parent, "Screen_Revive");
        GameObject panel = UiNode.CreateSolidPanel(screen, "Panel", PanelColor, true);
        UiNode.SetAnchored(panel, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(Half, Half), new Vector4(0f, 0f, 700f, 420f));
        UiNode.CreateBackdrop(panel, UiNode.BackdropInset);
        UiNode.CreateLabel(panel, "Title", "Возродить?", TitleFontSize, new Vector2(600f, 90f), new Vector2(0f, -30f), new Vector2(Half, 1f), new Vector2(Half, 1f));
        UiNode.CreateTextButton(panel, "ButtonDecline", "Отказаться", Sprite("Return.png"), 36f, new Vector2(300f, 90f), new Vector2(0f, 0f), new Vector2(30f, 30f));
        UiNode.CreateTextButton(panel, "ButtonRevive", "Возродить", Sprite("Play.png"), 36f, new Vector2(300f, 90f), new Vector2(1f, 0f), new Vector2(-30f, 30f));
        return screen;
    }

    private static GameObject CreateDefeatScreen(GameObject parent)
    {
        GameObject screen = CreateOverlayRoot(parent, "Screen_Defeat");
        GameObject panel = UiNode.CreateSolidPanel(screen, "Panel", PanelColor, true);
        UiNode.SetAnchored(panel, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(Half, Half), new Vector4(0f, 0f, 760f, 560f));
        UiNode.CreateBackdrop(panel, UiNode.BackdropInset);
        UiNode.CreateLabel(panel, "Title", "ПОРАЖЕНИЕ", 64f, new Vector2(660f, 90f), new Vector2(0f, -30f), new Vector2(Half, 1f), new Vector2(Half, 1f));

        GameObject reward = UiNode.CreatePlain("Reward", panel.transform);
        UiNode.SetAnchored(reward, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector4(0f, -140f, 300f, 80f));
        UiNode.CreateBackdrop(reward, UiNode.BackdropInset);
        UiNode.CreateIcon(reward, "Icon", LoadCoinIcon(), 64f, new Vector2(0f, 0.5f), new Vector2(10f, 0f));
        UiNode.CreateLabel(reward, "Amount", "0", ValueFontSize, new Vector2(200f, 64f), new Vector2(90f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f));

        UiNode.CreateTextButton(panel, "ButtonHome", "Домой", Sprite("Home.png"), 34f, new Vector2(220f, 88f), new Vector2(Half, 0f), new Vector2(-250f, 30f));
        UiNode.CreateTextButton(panel, "ButtonDouble", "Удвоить награду", Sprite("Ad.png"), 28f, new Vector2(300f, 88f), new Vector2(Half, 0f), new Vector2(0f, 30f));
        UiNode.CreateTextButton(panel, "ButtonRepeat", "Повторить", Sprite("Return.png"), 34f, new Vector2(240f, 88f), new Vector2(Half, 0f), new Vector2(250f, 30f));
        return screen;
    }

    private static HudBars CreateHudBars(GameObject hud)
    {
        HudBars bars = new HudBars();

        bars.PauseButton = UiNode.CreateButton(hud, "ButtonPause", Sprite("Pause.png"), new Vector2(96f, 96f), new Vector2(0f, 1f), new Vector2(EdgeOffset, -EdgeOffset), new Vector2(0f, 1f)).GetComponent<Button>();

        GameObject wave = UiNode.CreatePlain("Wave", hud.transform);
        UiNode.SetAnchored(wave, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector4(0f, -20f, 360f, 60f));
        bars.WaveCurrent = UiNode.CreateLabel(wave, "Current", "—", ValueFontSize, new Vector2(110f, 56f), new Vector2(100f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f)).GetComponent<TMP_Text>();
        UiNode.CreateLabel(wave, "Slash", "/", ValueFontSize, new Vector2(40f, 56f), Vector2.zero).GetComponent<TMP_Text>();
        bars.WaveMax = UiNode.CreateLabel(wave, "Max", "—", ValueFontSize, new Vector2(110f, 56f), new Vector2(-100f, 0f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f)).GetComponent<TMP_Text>();

        GameObject timer = UiNode.CreatePlain("DayTimer", hud.transform);
        UiNode.SetAnchored(timer, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector4(0f, -86f, 300f, 60f));
        bars.TimerRoot = timer;
        GameObject timerContent = UiNode.CreatePlain("Content", timer.transform);
        UiNode.Stretch(timerContent);
        UiNode.CreateBackdrop(timerContent, UiNode.BackdropInset);
        UiNode.CreateIcon(timerContent, "Icon", Sprite("Timer.png"), 48f, new Vector2(0f, 0.5f), new Vector2(10f, 0f));
        bars.TimerValue = UiNode.CreateLabel(timerContent, "Value", "--:--", ValueFontSize, new Vector2(200f, 56f), new Vector2(90f, 0f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f)).GetComponent<TMP_Text>();

        GameObject resources = UiNode.CreatePlain("Resources", hud.transform);
        UiNode.SetAnchored(resources, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector4(-EdgeOffset, -EdgeOffset, 420f, 64f));
        HorizontalLayoutGroup layout = resources.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 20f;
        layout.childAlignment = TextAnchor.MiddleRight;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        GameObject wood = UiNode.CreateResourceSlot(resources, "Slot_Wood", LoadWoodIcon(), 200f, 64f);
        GameObject coin = UiNode.CreateResourceSlot(resources, "Slot_Coin", LoadCoinIcon(), 200f, 64f);
        bars.Wood = wood.transform.Find("Value").GetComponent<TMP_Text>();
        bars.Coin = coin.transform.Find("Value").GetComponent<TMP_Text>();

        GameObject viewObject = UiNode.CreatePlain("HudView", hud.transform);
        HudView view = viewObject.AddComponent<HudView>();
        UiNode.SetField(view, "_waveCurrent", bars.WaveCurrent);
        UiNode.SetField(view, "_waveMax", bars.WaveMax);
        UiNode.SetField(view, "_timerValue", bars.TimerValue);
        UiNode.SetField(view, "_timerRoot", bars.TimerRoot);
        UiNode.SetField(view, "_woodValue", bars.Wood);
        UiNode.SetField(view, "_coinValue", bars.Coin);

        DayNightCycle cycle = UnityEngine.Object.FindObjectOfType<DayNightCycle>();

        if (cycle != null)
            UiNode.SetField(view, "_dayNightCycle", cycle);

        return bars;
    }

    private static void WireMainMenu(GameObject mainScreen, GameObject settingsScreen, GameObject upgradesScreen, GameObject services)
    {
        Transform root = mainScreen.transform;
        GameProgress progress = UiNode.EnsureComponent<GameProgress>(services);
        CoinWallet wallet = UiNode.EnsureComponent<CoinWallet>(services);
        GameSettings settings = UiNode.EnsureComponent<GameSettings>(services);

        MainMenuView view = mainScreen.AddComponent<MainMenuView>();
        UiNode.SetField(view, "_startButton", root.Find("ButtonStart").GetComponent<Button>());
        UiNode.SetField(view, "_settingsButton", root.Find("ButtonSettings").GetComponent<Button>());
        UiNode.SetField(view, "_improvementsButton", root.Find("ButtonImprovements").GetComponent<Button>());
        UiNode.SetField(view, "_leftArrowButton", root.Find("ArrowLeft").GetComponent<Button>());
        UiNode.SetField(view, "_rightArrowButton", root.Find("ArrowRight").GetComponent<Button>());
        UiNode.SetField(view, "_levelNumberText", root.Find("Header/LevelNumber").GetComponent<TMP_Text>());
        UiNode.SetField(view, "_coinsText", root.Find("Coins/Amount").GetComponent<TMP_Text>());
        UiNode.SetField(view, "_settingsScreen", settingsScreen.GetComponent<SettingsView>());
        UiNode.SetField(view, "_upgradesScreen", upgradesScreen);
        UiNode.SetField(view, "_attentionBadge", root.Find("ButtonImprovements/AttentionBadge").GetComponent<AttentionBadge>());
        UiNode.SetField(view, "_gameProgress", progress);
        UiNode.SetField(view, "_coinWallet", wallet);
        UiNode.SetField(view, "_levelSceneIndex", LevelSceneIndex);
        UiNode.SetField(settingsScreen.GetComponent<SettingsView>(), "_settings", settings);
    }

    private static GameObject CreateOverlayRoot(GameObject parent, string name)
    {
        GameObject screen = UiNode.CreatePlain(name, parent.transform);
        UiNode.Stretch(screen);
        GameObject scrim = UiNode.CreateImage(screen, "Scrim", null, ScrimColor, Image.Type.Simple);
        UiNode.Stretch(scrim);
        scrim.GetComponent<Image>().raycastTarget = true;
        return screen;
    }

    private static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = CameraColor;
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1000f;
        camera.allowHDR = false;
        camera.allowMSAA = false;
    }

    private static void CreateEventSystem()
    {
        GameObject events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        events.transform.SetAsFirstSibling();
    }

    private static GameObject CreateUiCanvas(string name, int sortingOrder)
    {
        GameObject canvasObject = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = Half;
        scaler.referencePixelsPerUnit = 100f;
        return canvasObject;
    }

    private static GameObject CreatePlainObject(string name, Transform parent)
    {
        GameObject plain = new GameObject(name);
        plain.transform.SetParent(parent, false);
        return plain;
    }

    private static void RemoveIfExists(string rootName)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == rootName)
            {
                Object.DestroyImmediate(root);
                return;
            }
        }
    }

    private static TMP_FontAsset LoadFont()
    {
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);

        if (font == null)
            throw new System.InvalidOperationException("UiSceneBuilder: нет Font Asset по пути " + FontAssetPath);

        return font;
    }

    private static Sprite Sprite(string fileName)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritesFolder + fileName);

        if (sprite == null)
            throw new System.InvalidOperationException("UiSceneBuilder: нет спрайта " + SpritesFolder + fileName);

        return sprite;
    }

    private static Sprite LoadCoinIcon()
    {
        return LoadMultipleIcon(IconsFolder + "Coin Gold.png", "Coin Gold");
    }

    private static Sprite LoadWoodIcon()
    {
        return LoadMultipleIcon(IconsFolder + "Wood.png", "Wood");
    }

    private static Sprite LoadMultipleIcon(string path, string spriteName)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);

        for (int i = 0; i < assets.Length; i++)
        {
            Sprite sprite = assets[i] as Sprite;

            if (sprite != null && sprite.name == spriteName)
                return sprite;
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private sealed class HudBars
    {
        public Button PauseButton;
        public TMP_Text WaveCurrent;
        public TMP_Text WaveMax;
        public TMP_Text TimerValue;
        public GameObject TimerRoot;
        public TMP_Text Wood;
        public TMP_Text Coin;
    }
}
