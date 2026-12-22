using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using Minesweeper.Core;
using Minesweeper.Audio;
using Minesweeper.UI;

namespace Minesweeper.Editor
{
    /// <summary>
    /// Генерирует сцену "Cyber HUD Sapper" с нуля.
    /// Раскладка повторяет макеты Stitch из
    /// stitch_cyberpunk_minesweeper_ui_system (игровой экран / таблица рекордов /
    /// настройки / победа / поражение) и токены дизайна из DESIGN.md.
    /// </summary>
    public static class CyberMinesweeperSceneBuilder
    {
        /// <summary>
        /// HUD рассчитан на нативное полотно 1920x1080 (NFR-001): одна единица полотна равна одному
        /// физическому пикселю при целевом разрешении, поэтому коэффициент Canvas Scaler равен ровно 1.0
        /// и ничего не пересэмплируется. Все литералы в этом файле заданы на сетке дизайна
        /// 1600x900 и умножаются на этот коэффициент внутри фабричных хелперов.
        /// </summary>
        private const float UI_SCALE = 1.2f;

        // ------------------------------------------------------------------
        // Токены дизайна (палитра tailwind из макетов + DESIGN.md)
        // ------------------------------------------------------------------
        private static readonly Color ColBackground = Hex("#0B0E17");
        private static readonly Color ColTopBar = Hex("#0D121C");
        private static readonly Color ColBottomBar = Hex("#0A0E16");
        private static readonly Color ColSurfaceLowest = Hex("#070A11");
        private static readonly Color ColSurfaceLow = Hex("#111622");
        private static readonly Color ColSurface = Hex("#181E2B");
        private static readonly Color ColSurfaceHigh = Hex("#222A3A");
        private static readonly Color ColSurfaceHighest = Hex("#2E374A");
        private static readonly Color ColOutline = Hex("#2B3548");
        private static readonly Color ColPrimary = Hex("#E0FDFF");
        private static readonly Color ColPrimaryContainer = Hex("#00F2FE");
        private static readonly Color ColOnPrimaryContainer = Hex("#003B40");
        private static readonly Color ColSecondary = Hex("#38BDF8");
        private static readonly Color ColError = Hex("#F87171");
        private static readonly Color ColOnSurface = Hex("#DFE4F0");
        private static readonly Color ColOnSurfaceVariant = Hex("#929DB2");
        private static readonly Color ColSuccess = Hex("#34D399");
        private static readonly Color ColAmber = Hex("#FBBF24");
        private static readonly Color ColCrimson = Hex("#FF0055");
        private static readonly Color ColRose = Hex("#F43F5E");

        // Геометрия колоды (сетка дизайна 1600x900; CreateUIObject применяет UI_SCALE)
        private const float DeckWidth = 1060f;
        private const float DeckHeight = 800f;
        private const float GridAvailableWidth = 1028f;
        private const float GridAvailableHeight = 604f;

        [MenuItem("Tools/Build Cyber Minesweeper Scene")]
        public static void BuildScene()
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
                Debug.LogWarning("Exited play mode before building scene. Please run again once stopped.");
                return;
            }

            Debug.Log("Starting Cyber Minesweeper Scene generation (CyberSapper HUD v1.0.6)...");
            Directory.CreateDirectory("Assets/Scenes");

            EnsureSpriteBorders();

            // 1. Загрузка шрифтов -------------------------------------------------
            var fontMono = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/JetBrainsMono SDF.asset");
            var fontSans = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SpaceGrotesk SDF.asset");
            if (fontMono == null) fontMono = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (fontSans == null) fontSans = fontMono;

            // Загрузка спрайтов --------------------------------------------------
            var sCellClosed = Load<Sprite>("Assets/Sprites/cell_closed.png");
            var sCellHover = Load<Sprite>("Assets/Sprites/cell_hover.png");
            var sCellPressed = Load<Sprite>("Assets/Sprites/cell_pressed.png");
            var sCellRevealed = Load<Sprite>("Assets/Sprites/cell_revealed.png");
            var sCellExploded = Load<Sprite>("Assets/Sprites/cell_exploded.png");
            var sIconFlag = Load<Sprite>("Assets/Sprites/icon_flag.png");
            var sIconMine = Load<Sprite>("Assets/Sprites/icon_mine.png");
            var sIconFalseFlag = Load<Sprite>("Assets/Sprites/icon_false_flag.png");

            var sFaceNormal = Load<Sprite>("Assets/Sprites/face_normal.png");
            var sFaceAlert = Load<Sprite>("Assets/Sprites/face_alert.png");
            var sFaceWin = Load<Sprite>("Assets/Sprites/face_win.png");
            var sFaceDefeat = Load<Sprite>("Assets/Sprites/face_defeat.png");

            var sPanelCyber = Load<Sprite>("Assets/Sprites/panel_cyber.png");
            var sPanelDanger = Load<Sprite>("Assets/Sprites/panel_danger.png");
            var sPanelDeck = Load<Sprite>("Assets/Sprites/panel_deck.png");
            var sPanelModal = Load<Sprite>("Assets/Sprites/panel_modal.png");
            var sBtnCyber = Load<Sprite>("Assets/Sprites/button_cyber.png");
            var sBtnDanger = Load<Sprite>("Assets/Sprites/button_danger.png");
            var sBtnAccent = Load<Sprite>("Assets/Sprites/button_accent.png");

            var sIconRestart = Load<Sprite>("Assets/Sprites/icon_restart.png");
            var sIconPause = Load<Sprite>("Assets/Sprites/icon_pause.png");
            var sIconPlay = Load<Sprite>("Assets/Sprites/icon_play.png");
            var sIconHint = Load<Sprite>("Assets/Sprites/icon_hint.png");
            var sIconSoundOn = Load<Sprite>("Assets/Sprites/icon_sound_on.png");
            var sIconSoundOff = Load<Sprite>("Assets/Sprites/icon_sound_off.png");
            var sIconFullscreen = Load<Sprite>("Assets/Sprites/icon_fullscreen.png");
            var sIconGamepad = Load<Sprite>("Assets/Sprites/icon_gamepad.png");
            var sIconTimer = Load<Sprite>("Assets/Sprites/icon_timer.png");
            var sIconChevron = Load<Sprite>("Assets/Sprites/icon_chevron_down.png");
            var sIconGrid = Load<Sprite>("Assets/Sprites/icon_grid.png");
            var sIconBarChart = Load<Sprite>("Assets/Sprites/icon_barchart.png");
            var sIconSliders = Load<Sprite>("Assets/Sprites/icon_sliders.png");
            var sIconAlertCircle = Load<Sprite>("Assets/Sprites/icon_alert_circle.png");
            var sIconTarget = Load<Sprite>("Assets/Sprites/icon_target.png");
            var sRingCyan = Load<Sprite>("Assets/Sprites/ring_cyan.png");
            var sIconClose = Load<Sprite>("Assets/Sprites/icon_close.png");
            var sIconRulesSprite = Load<Sprite>("Assets/Sprites/icon_rules.png");

            // 9-slice обвязка HUD
            var sTabActive = Load<Sprite>("Assets/Sprites/tab_active.png");
            var sCardActive = Load<Sprite>("Assets/Sprites/card_active.png");
            var sSlotCounter = Load<Sprite>("Assets/Sprites/slot_counter.png");
            var sSlotInset = Load<Sprite>("Assets/Sprites/slot_inset.png");
            var sSlotMini = Load<Sprite>("Assets/Sprites/slot_mini.png");
            var sDotSprite = Load<Sprite>("Assets/Sprites/badge_dot.png");
            var sReplaySprite = Load<Sprite>("Assets/Sprites/icon_replay.png");

            // Иконки бонусов и режимов (спринт 2)
            var sIconHeart = Load<Sprite>("Assets/Sprites/icon_heart.png");
            var sIconShield = Load<Sprite>("Assets/Sprites/icon_shield.png");
            var sIconPulse = Load<Sprite>("Assets/Sprites/icon_pulse.png");
            var sIconRadar = Load<Sprite>("Assets/Sprites/icon_radar.png");
            var sIconLoupe = Load<Sprite>("Assets/Sprites/icon_loupe.png");
            var sIconCompass = Load<Sprite>("Assets/Sprites/icon_compass.png");
            var sIconExit = Load<Sprite>("Assets/Sprites/icon_exit.png");

            // 2. Создание сцены ----------------------------------------------
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ColBackground;
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            camGo.transform.position = new Vector3(0, 0, -10);

            var managersGo = new GameObject("GameManagers", typeof(GameController), typeof(AudioManager));

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            // Режим Expand сохраняет полную логическую высоту 1080 px на окнах не 16:9, поэтому
            // тактическая колода фиксированного размера никогда не уезжает под верхнюю панель или за нижнюю.
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            var esGo = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(InputSystemUIInputModule));

            // Фоновая подложка
            var bgGo = CreateUIObject("Background", canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            bgGo.AddComponent<Image>().color = ColBackground;

            // 3. ЦЕНТРАЛЬНАЯ ТАКТИЧЕСКАЯ КОЛОДА --------------------------------------
            // Колода создаётся раньше панели навигации, чтобы системные выпадающие
            // меню верхней панели рисовались поверх неё.
            var consoleDeck = BuildTacticalDeck(canvasGo.transform, fontMono, fontSans,
                sPanelDeck, sBtnCyber, sBtnAccent, sBtnDanger,
                sIconRestart, sIconPause, sIconPlay, sIconHint, sIconFlag, sIconTimer,
                sIconGrid, sRingCyan, sDotSprite, sSlotCounter, sSlotInset,
                sFaceNormal, sFaceAlert, sFaceWin, sFaceDefeat,
                sCellClosed, sCellHover, sCellPressed, sCellRevealed, sCellExploded,
                sIconFlag, sIconMine, sIconFalseFlag, fontMono,
                sIconHeart, sIconShield, sIconPulse, sIconRadar, sIconLoupe, sIconCompass, sIconExit,
                out var headerStatusView);

            // 4. ВЕРХНЯЯ ПАНЕЛЬ НАВИГАЦИИ ----------------------------------------
            var topBar = BuildTopBar(canvasGo.transform, fontMono, sIconGamepad, sIconSoundOn, sIconSoundOff,
                sIconFullscreen, sIconChevron, sBtnCyber, sTabActive, sDotSprite, sPanelModal,
                out var btnGame, out var gameTabBg,
                out var btnRecords, out var recordsTabBg,
                out var btnSettings, out var settingsTabBg,
                out var btnHelp, out var helpTabBg,
                out var btnDiffPill, out var diffPillText,
                out var btnSound, out var soundIconImg,
                out var btnFullscreen);

            // 5. НИЖНЯЯ ПАНЕЛЬ СИСТЕМНОГО СТАТУСА ----------------------------------
            var bottomBar = BuildBottomStatusBar(canvasGo.transform, fontMono);

            // 6. СЛОЙ МОДАЛЬНЫХ ОКОН ----------------------------------------------
            var modalsLayer = CreateUIObject("ModalsLayer", canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var defeatModal = BuildDefeatModal(modalsLayer.transform, fontMono, sPanelModal, sBtnDanger, sBtnCyber, sIconAlertCircle, sSlotMini);
            var victoryModal = BuildVictoryModal(modalsLayer.transform, fontMono, sPanelModal, sBtnCyber, sBtnAccent, sIconTarget, sTabActive, sDotSprite);
            var settingsModal2 = BuildSettingsModal(modalsLayer.transform, fontMono, fontSans, sPanelModal, sBtnCyber, sBtnAccent, sIconSliders, sIconClose, sCardActive,
                sIconHeart, sIconShield, sIconPulse, sIconRadar, sIconLoupe, sIconCompass, sIconHint);
            var leaderboardsModal2 = BuildLeaderboardsModal(modalsLayer.transform, fontMono, sPanelModal, sBtnCyber, sBtnAccent, sIconBarChart, sIconClose, sReplaySprite, sDotSprite, sTabActive, sBtnCyber);
            var helpModal2 = BuildHelpModal(modalsLayer.transform, fontMono, fontSans, sPanelModal, sBtnCyber, sBtnDanger, sIconRulesSprite, sIconClose, sSlotMini, sTabActive);

            // 7. Подключение верхней панели ------------------------------------------
            var topMenuComp = topBar.AddComponent<TopMenuBar>();
            SetPrivateField(topMenuComp, "_btnNewGame", btnGame);
            SetPrivateField(topMenuComp, "_btnRecords", btnRecords);
            SetPrivateField(topMenuComp, "_btnSettings", btnSettings);
            SetPrivateField(topMenuComp, "_btnHelp", btnHelp);
            SetPrivateField(topMenuComp, "_gameTabBg", gameTabBg);
            SetPrivateField(topMenuComp, "_recordsTabBg", recordsTabBg);
            SetPrivateField(topMenuComp, "_settingsTabBg", settingsTabBg);
            SetPrivateField(topMenuComp, "_helpTabBg", helpTabBg);
            SetPrivateField(topMenuComp, "_btnDifficultyPill", btnDiffPill);
            SetPrivateField(topMenuComp, "_difficultyPillText", diffPillText);
            SetPrivateField(topMenuComp, "_btnSoundToggle", btnSound);
            SetPrivateField(topMenuComp, "_soundIconImage", soundIconImg);
            SetPrivateField(topMenuComp, "_btnFullscreen", btnFullscreen);
            SetPrivateField(topMenuComp, "_settingsModal", settingsModal2);
            SetPrivateField(topMenuComp, "_leaderboardsModal", leaderboardsModal2);
            SetPrivateField(topMenuComp, "_helpAboutModal", helpModal2);
            topMenuComp.SoundOnSprite = sIconSoundOn;
            topMenuComp.SoundOffSprite = sIconSoundOff;
            topMenuComp.ActiveTabSprite = sTabActive;
            topMenuComp.InactiveTabSprite = sBtnCyber;

            // 8. Новогодний оверлей и менеджер тем (Кибер / Классический / Мерри кристмас) --
            var christmasObjects = BuildChristmasDecorations(canvasGo.transform, consoleDeck.transform, modalsLayer.transform);
            var themeMgr = managersGo.AddComponent<ThemeManager>();
            themeMgr.CyberPalette = BuildCyberPalette(sPanelDeck, sPanelModal, sPanelDanger, sBtnCyber, sBtnAccent, sBtnDanger,
                sTabActive, sCardActive, sSlotCounter, sSlotInset, sSlotMini,
                sCellClosed, sCellHover, sCellPressed, sCellRevealed, sCellExploded,
                sIconFlag, sIconMine, sIconFalseFlag, sFaceNormal, sFaceAlert, sFaceWin, sFaceDefeat);
            themeMgr.ClassicPalette = LoadClassicPalette();
            themeMgr.ChristmasPalette = LoadChristmasPalette();
            themeMgr.LiquidGlassPalette = LoadLiquidGlassPalette();
            themeMgr.SetChristmasObjects(christmasObjects);
            themeMgr.AutoBindReferences();

            BindAllCustomScriptsInScene();

            string scenePath = "Assets/Scenes/CyberMinesweeper.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"Successfully updated and saved scene to {scenePath}!");

            var buildScenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
            EditorBuildSettings.scenes = buildScenes;
        }

        // ==================================================================
        // ВЕРХНЯЯ ПАНЕЛЬ
        // ==================================================================
        private static GameObject BuildTopBar(Transform parent, TMP_FontAsset fontMono,
            Sprite sGamepad, Sprite sSoundOn, Sprite sSoundOff, Sprite sFullscreen, Sprite sChevron,
            Sprite sBtnCyber, Sprite sTabActive, Sprite sDotSprite, Sprite sPanelModal,
            out Button btnGame, out Image gameTabBg,
            out Button btnRecords, out Image recordsTabBg,
            out Button btnSettings, out Image settingsTabBg,
            out Button btnHelp, out Image helpTabBg,
            out Button btnDiffPill, out TextMeshProUGUI diffPillText,
            out Button btnSound, out Image soundIconImg,
            out Button btnFullscreen)
        {
            var topBar = CreateUIObject("TopMenuBar", parent, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 56));
            var topRt = topBar.GetComponent<RectTransform>();
            topRt.pivot = new Vector2(0.5f, 1f);
            topRt.anchoredPosition = Vector2.zero;
            topBar.AddComponent<Image>().color = ColTopBar;

            // --- Левый кластер: бренд + вкладки навигации (привязан к левому краю) ---
            var leftCluster = CreateUIObject("LeftCluster", topBar.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(660, 34));
            var lcRt = leftCluster.GetComponent<RectTransform>();
            lcRt.pivot = new Vector2(0f, 0.5f);
            lcRt.anchoredPosition = new Vector2(28f * UI_SCALE, 0f * UI_SCALE);
            var lcLe = leftCluster.AddComponent<LayoutElement>();
            lcLe.ignoreLayout = true;

            var hlgTop = leftCluster.AddComponent<HorizontalLayoutGroup>();
            hlgTop.spacing = 18 * UI_SCALE;
            hlgTop.childAlignment = TextAnchor.MiddleLeft;
            hlgTop.childControlWidth = false;
            hlgTop.childControlHeight = false;
            hlgTop.childForceExpandWidth = false;

            // --- Группа бренда ---
            var brandGo = CreateUIObject("Brand", leftCluster.transform, Vector2.zero, Vector2.zero, new Vector2(210, 32));
            var hlgBrand = brandGo.AddComponent<HorizontalLayoutGroup>();
            hlgBrand.spacing = 8 * UI_SCALE;
            hlgBrand.childAlignment = TextAnchor.MiddleLeft;
            hlgBrand.childControlWidth = false;
            hlgBrand.childControlHeight = false;

            if (sGamepad != null)
            {
                var iconGo = CreateUIObject("GamepadIcon", brandGo.transform, Vector2.zero, Vector2.zero, new Vector2(20, 20));
                var gpImg = iconGo.AddComponent<Image>();
                gpImg.sprite = sGamepad;
                gpImg.color = ColPrimaryContainer;
                gpImg.raycastTarget = false;
            }

            var titleText = CreateText(brandGo.transform, "САПЁР", fontMono, 18, FontStyles.Bold, ColPrimary, tracking: 4);
            titleText.textWrappingMode = TextWrappingModes.NoWrap;
            titleText.GetComponent<RectTransform>().sizeDelta = new Vector2(74 * UI_SCALE, 26 * UI_SCALE);

            var badgeGo = CreateUIObject("BadgePro", brandGo.transform, Vector2.zero, Vector2.zero, new Vector2(64, 22));
            badgeGo.AddComponent<Image>().color = ColSurfaceHigh;
            var badgeText = CreateText(badgeGo.transform, "v1.0.6", fontMono, 10, FontStyles.Bold, ColOnSurfaceVariant, tracking: 3);
            badgeText.alignment = TextAlignmentOptions.Center;
            badgeText.textWrappingMode = TextWrappingModes.NoWrap;
            var btRt = badgeText.GetComponent<RectTransform>();
            btRt.anchorMin = Vector2.zero; btRt.anchorMax = Vector2.one; btRt.offsetMin = Vector2.zero; btRt.offsetMax = Vector2.zero;

            // --- Вкладки навигации ---
            var tabsGroup = CreateUIObject("NavTabs", leftCluster.transform, Vector2.zero, Vector2.zero, new Vector2(400, 34));
            var hlgTabs = tabsGroup.AddComponent<HorizontalLayoutGroup>();
            hlgTabs.spacing = 6 * UI_SCALE;
            hlgTabs.childAlignment = TextAnchor.MiddleLeft;
            hlgTabs.childControlHeight = false;
            hlgTabs.childControlWidth = false;

            btnGame = CreateNavTab(tabsGroup.transform, "Игра", fontMono, sBtnCyber, sTabActive, out gameTabBg, isPrimary: true);
            btnRecords = CreateNavTab(tabsGroup.transform, "Рекорды", fontMono, sBtnCyber, sTabActive, out recordsTabBg);
            btnSettings = CreateNavTab(tabsGroup.transform, "Параметры", fontMono, sBtnCyber, sTabActive, out settingsTabBg);
            btnHelp = CreateNavTab(tabsGroup.transform, "Справка", fontMono, sBtnCyber, sTabActive, out helpTabBg);
            // --- Правые элементы управления (привязаны к правому краю) ---
            var rightGroup = CreateUIObject("RightControls", topBar.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(430, 34));
            var rightRt = rightGroup.GetComponent<RectTransform>();
            rightRt.pivot = new Vector2(1f, 0.5f);
            rightRt.anchoredPosition = new Vector2(-28f * UI_SCALE, 0f * UI_SCALE);
            var rightLe = rightGroup.AddComponent<LayoutElement>();
            rightLe.ignoreLayout = true;
            var hlgRight = rightGroup.AddComponent<HorizontalLayoutGroup>();
            hlgRight.spacing = 10 * UI_SCALE;
            hlgRight.childAlignment = TextAnchor.MiddleRight;
            hlgRight.childControlWidth = false;
            hlgRight.childControlHeight = false;

            // Пилюля сложности
            var diffPillGo = CreateUIObject("DifficultyPill", rightGroup.transform, Vector2.zero, Vector2.zero, new Vector2(290, 34));
            diffPillGo.AddComponent<Image>().color = ColSurfaceLow;
            btnDiffPill = diffPillGo.AddComponent<Button>();
            var hlgDP = diffPillGo.AddComponent<HorizontalLayoutGroup>();
            hlgDP.padding = Pad(12, 10, 0, 0);
            hlgDP.spacing = 8 * UI_SCALE;
            hlgDP.childAlignment = TextAnchor.MiddleLeft;
            hlgDP.childControlWidth = false;
            hlgDP.childControlHeight = false;

            CreatePulseDot(diffPillGo.transform, ColSuccess, 8f, sDotSprite);
            diffPillText = CreateText(diffPillGo.transform, "Любитель (16×16) • 40 мин", fontMono, 11, FontStyles.Bold, ColPrimary, tracking: 2);
            diffPillText.textWrappingMode = TextWrappingModes.NoWrap;
            diffPillText.GetComponent<RectTransform>().sizeDelta = new Vector2(228 * UI_SCALE, 22 * UI_SCALE);

            var diffChevronGo = CreateUIObject("Chevron", diffPillGo.transform, Vector2.zero, Vector2.zero, new Vector2(14, 14));
            var diffChevronImg = diffChevronGo.AddComponent<Image>();
            diffChevronImg.sprite = sChevron;
            diffChevronImg.color = ColOnSurfaceVariant;
            diffChevronImg.raycastTarget = false;

            btnSound = CreateIconButton("BtnSound", rightGroup.transform, sSoundOn, out soundIconImg, 44f, 22f).GetComponent<Button>();
            btnFullscreen = CreateIconButton("BtnFullscreen", rightGroup.transform, sFullscreen, out _, 44f, 22f).GetComponent<Button>();
            // Шестерёнка дублировала вкладку «Параметры», поэтому осталась только вкладка.

            // Тонкий разделитель под панелью навигации
            var topDivider = CreateUIObject("TopDivider", topBar.transform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1));
            var tdLe = topDivider.AddComponent<LayoutElement>();
            tdLe.ignoreLayout = true;
            topDivider.AddComponent<Image>().color = ColOutline;

            return topBar;
        }

        // ==================================================================
        // НИЖНЯЯ ПАНЕЛЬ СИСТЕМНОГО СТАТУСА
        // ==================================================================
        private static GameObject BuildBottomStatusBar(Transform parent, TMP_FontAsset fontMono)
        {
            var bar = CreateUIObject("SystemStatusBar", parent, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 30));
            var rt = bar.GetComponent<RectTransform>();
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = Vector2.zero;
            bar.AddComponent<Image>().color = ColBottomBar;

            var left = CreateText(bar.transform, "Сапёр Desktop  •  Режим тактического сканирования", fontMono, 11, FontStyles.Bold, ColOnSurfaceVariant, tracking: 3);
            left.textWrappingMode = TextWrappingModes.NoWrap;
            var leftRt = left.GetComponent<RectTransform>();
            leftRt.anchorMin = new Vector2(0f, 0.5f);
            leftRt.anchorMax = new Vector2(0f, 0.5f);
            leftRt.pivot = new Vector2(0f, 0.5f);
            leftRt.sizeDelta = new Vector2(460 * UI_SCALE, 20 * UI_SCALE);
            leftRt.anchoredPosition = new Vector2(28f * UI_SCALE, 0f * UI_SCALE);

            var right = CreateText(bar.transform, "Движок: CyberSapper 1.0.6    FPS: 60", fontMono, 11, FontStyles.Bold, ColOnSurfaceVariant, tracking: 3);
            right.textWrappingMode = TextWrappingModes.NoWrap;
            right.alignment = TextAlignmentOptions.Right;
            var rightRt = right.GetComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(1f, 0.5f);
            rightRt.anchorMax = new Vector2(1f, 0.5f);
            rightRt.pivot = new Vector2(1f, 0.5f);
            rightRt.sizeDelta = new Vector2(320 * UI_SCALE, 20 * UI_SCALE);
            rightRt.anchoredPosition = new Vector2(-28f * UI_SCALE, 0f * UI_SCALE);
            var rightLe = right.gameObject.AddComponent<LayoutElement>();
            rightLe.ignoreLayout = true;

            var statusBar = bar.AddComponent<SystemStatusBar>();
            SetPrivateField(statusBar, "_fpsText", right);
            SetPrivateField(statusBar, "_engineLabel", "Движок: CyberSapper 1.0.6");
            // Не позволяет ужать окно до нечитаемого размера (см. WindowSizeGuard).
            bar.AddComponent<WindowSizeGuard>();
            return bar;
        }

        // ==================================================================
        // ТАКТИЧЕСКАЯ КОЛОДА
        // ==================================================================
        private static GameObject BuildTacticalDeck(Transform parent, TMP_FontAsset fontMono, TMP_FontAsset fontSans,
            Sprite sPanel, Sprite sBtnCyber, Sprite sBtnAccent, Sprite sBtnDanger,
            Sprite sIconRestart, Sprite sIconPause, Sprite sIconPlay, Sprite sIconHint,
            Sprite sIconFlag, Sprite sIconTimer, Sprite sIconGrid,
            Sprite sRing, Sprite sDot, Sprite sSlotCounter, Sprite sSlotInset,
            Sprite sFaceNormal, Sprite sFaceAlert, Sprite sFaceWin, Sprite sFaceDefeat,
            Sprite sCellClosed, Sprite sCellHover, Sprite sCellPressed, Sprite sCellRevealed, Sprite sCellExploded,
            Sprite sIconFlag2, Sprite sIconMine, Sprite sIconFalseFlag, TMP_FontAsset cellFont,
            Sprite sIconHeart, Sprite sIconShield, Sprite sIconPulse, Sprite sIconRadar, Sprite sIconLoupe, Sprite sIconCompass, Sprite sIconExit,
            out HeaderStatusView headerStatusView)
        {
            var deck = CreateUIObject("TacticalDeck", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(DeckWidth, DeckHeight));
            deck.GetComponent<RectTransform>().anchoredPosition = new Vector2(0 * UI_SCALE, 10 * UI_SCALE);
            var deckImg = deck.AddComponent<Image>();
            deckImg.sprite = sPanel;
            deckImg.type = Image.Type.Sliced;
            deckImg.color = Color.white;

            AddCornerBracket(deck.transform, new Vector2(0, 1), new Vector2(10, -10), ColPrimaryContainer);
            AddCornerBracket(deck.transform, new Vector2(1, 1), new Vector2(-10, -10), ColPrimaryContainer);
            AddCornerBracket(deck.transform, new Vector2(0, 0), new Vector2(10, 10), ColPrimaryContainer);
            AddCornerBracket(deck.transform, new Vector2(1, 0), new Vector2(-10, 10), ColPrimaryContainer);

            var screenShake = deck.AddComponent<ScreenShake>();
            SetPrivateField(screenShake, "_targetTransform", deck.GetComponent<RectTransform>());

            var vlg = deck.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(16, 16, 12, 12);
            vlg.spacing = 8 * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // ---------- 1. ПАНЕЛЬ СТАТУСА В ЗАГОЛОВКЕ (якорная вёрстка: смайлик всегда строго по центру) ----------
            var headerDeck = CreateUIObject("HeaderStatusDeck", deck.transform, Vector2.zero, Vector2.zero, new Vector2(0, 78));
            headerDeck.AddComponent<Image>().color = ColSurfaceLow;
            var hsdLe = headerDeck.AddComponent<LayoutElement>();
            hsdLe.preferredHeight = 78 * UI_SCALE;
            hsdLe.minHeight = 78 * UI_SCALE;

            // LED-отсек счётчика мин (прибит к левому краю)
            var mineBay = CreateUIObject("MineBay", headerDeck.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(148, 48));
            var mineBayRt = mineBay.GetComponent<RectTransform>();
            mineBayRt.pivot = new Vector2(0f, 0.5f);
            mineBayRt.anchoredPosition = new Vector2(16f * UI_SCALE, 0f);
            var mineBayImg = mineBay.AddComponent<Image>();
            if (sSlotCounter != null) { mineBayImg.sprite = sSlotCounter; mineBayImg.type = Image.Type.Sliced; }
            else mineBayImg.color = ColSurfaceLowest;
            var hlgMB = mineBay.AddComponent<HorizontalLayoutGroup>();
            hlgMB.padding = Pad(14, 12, 0, 0);
            hlgMB.spacing = 10 * UI_SCALE;
            hlgMB.childAlignment = TextAnchor.MiddleLeft;
            hlgMB.childControlWidth = false;
            hlgMB.childControlHeight = false;

            if (sIconFlag != null)
            {
                var flagIconGo = CreateUIObject("Icon", mineBay.transform, Vector2.zero, Vector2.zero, new Vector2(20, 20));
                var flagIconImg = flagIconGo.AddComponent<Image>();
                flagIconImg.sprite = sIconFlag;
                flagIconImg.color = ColError;
                flagIconImg.raycastTarget = false;
            }

            var mineCounterText = CreateText(mineBay.transform, "040", fontMono, 26, FontStyles.Bold, ColError, tracking: 7);
            mineCounterText.textWrappingMode = TextWrappingModes.NoWrap;
            mineCounterText.GetComponent<RectTransform>().sizeDelta = new Vector2(96 * UI_SCALE, 32 * UI_SCALE);

            // Левый слот для бейджей (строго между счётчиком мин и центральным смайликом)
            var leftBadgeSlot = CreateUIObject("LeftBadgeSlot", headerDeck.transform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero);
            var lbsRt = leftBadgeSlot.GetComponent<RectTransform>();
            lbsRt.offsetMin = new Vector2(172f * UI_SCALE, -24f * UI_SCALE);
            lbsRt.offsetMax = new Vector2(-42f * UI_SCALE, 24f * UI_SCALE);
            var hlgLeftSlot = leftBadgeSlot.AddComponent<HorizontalLayoutGroup>();
            hlgLeftSlot.spacing = 8 * UI_SCALE;
            hlgLeftSlot.childAlignment = TextAnchor.MiddleCenter;
            hlgLeftSlot.childControlWidth = false;
            hlgLeftSlot.childControlHeight = false;

            // Бейдж жизней (показывается только при включённом режиме жизней)
            var livesContainer = CreateUIObject("LivesContainer", leftBadgeSlot.transform, Vector2.zero, Vector2.zero, new Vector2(118, 34));
            var hlgLives = livesContainer.AddComponent<HorizontalLayoutGroup>();
            hlgLives.spacing = 4 * UI_SCALE;
            hlgLives.childAlignment = TextAnchor.MiddleCenter;
            hlgLives.childControlWidth = false;
            hlgLives.childControlHeight = false;
            var heartIcons = new Image[GameModeOptions.MaxLives];
            for (int i = 0; i < GameModeOptions.MaxLives; i++)
            {
                var hGo = CreateUIObject($"Heart_{i}", livesContainer.transform, Vector2.zero, Vector2.zero, new Vector2(18, 18));
                var hImg = hGo.AddComponent<Image>();
                hImg.sprite = sIconHeart;
                hImg.preserveAspect = true;
                hImg.raycastTarget = false;
                hImg.color = ColRose;
                heartIcons[i] = hImg;
            }
            livesContainer.SetActive(false);

            // Бейдж щита (показывается при игре без жизней, если есть заряд щита)
            var shieldBadge = CreateUIObject("ShieldBadge", leftBadgeSlot.transform, Vector2.zero, Vector2.zero, new Vector2(86, 34));
            var shieldBg = shieldBadge.AddComponent<Image>();
            if (sSlotCounter != null) { shieldBg.sprite = sSlotCounter; shieldBg.type = Image.Type.Sliced; }
            else shieldBg.color = ColSurfaceLowest;
            var hlgShield = shieldBadge.AddComponent<HorizontalLayoutGroup>();
            hlgShield.padding = Pad(10, 10, 0, 0);
            hlgShield.spacing = 6 * UI_SCALE;
            hlgShield.childAlignment = TextAnchor.MiddleCenter;
            hlgShield.childControlWidth = false;
            hlgShield.childControlHeight = false;
            var shieldIconGo = CreateUIObject("Icon", shieldBadge.transform, Vector2.zero, Vector2.zero, new Vector2(20, 20));
            var shieldIconImg = shieldIconGo.AddComponent<Image>();
            shieldIconImg.sprite = sIconShield;
            shieldIconImg.preserveAspect = true;
            shieldIconImg.raycastTarget = false;
            var shieldCountText = CreateText(shieldBadge.transform, "×1", fontMono, 14, FontStyles.Bold, ColSecondary, tracking: 1);
            shieldCountText.textWrappingMode = TextWrappingModes.NoWrap;
            shieldCountText.GetComponent<RectTransform>().sizeDelta = new Vector2(38 * UI_SCALE, 22 * UI_SCALE);
            shieldBadge.SetActive(false);

            // Кнопка лица статуса (ЗАФИКСИРОВАНА строго по центру панели, x = 0)
            var faceBtnGo = CreateUIObject("StatusFaceButton", headerDeck.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(64, 64));
            var faceRt = faceBtnGo.GetComponent<RectTransform>();
            faceRt.pivot = new Vector2(0.5f, 0.5f);
            faceRt.anchoredPosition = Vector2.zero;
            faceBtnGo.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
            var faceBtn = faceBtnGo.AddComponent<Button>();

            var faceIconGo = CreateUIObject("FaceIcon", faceBtnGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(62, 62));
            var faceIconImg = faceIconGo.AddComponent<Image>();
            faceIconImg.sprite = sFaceNormal;
            faceIconImg.raycastTarget = false;

            if (sDot != null)
            {
                var ledGo = CreateUIObject("StatusLed", faceBtnGo.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(10, 10));
                ledGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(2 * UI_SCALE, 2 * UI_SCALE);
                var ledImg = ledGo.AddComponent<Image>();
                ledImg.sprite = sDot;
                ledImg.color = ColPrimaryContainer;
                ledImg.raycastTarget = false;
            }

            var sfb = faceBtnGo.AddComponent<StatusFaceButton>();
            SetPrivateField(sfb, "_faceImage", faceIconImg);
            SetPrivateField(sfb, "_button", faceBtn);
            sfb.FaceNormal = sFaceNormal;
            sfb.FaceAlert = sFaceAlert;
            sfb.FaceWin = sFaceWin;
            sfb.FaceDefeat = sFaceDefeat;

            // Правый слот для бейджей (строго между центральным смайликом и таймером)
            var rightBadgeSlot = CreateUIObject("RightBadgeSlot", headerDeck.transform, new Vector2(0.5f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero);
            var rbsRt = rightBadgeSlot.GetComponent<RectTransform>();
            rbsRt.offsetMin = new Vector2(42f * UI_SCALE, -32f * UI_SCALE);
            rbsRt.offsetMax = new Vector2(-172f * UI_SCALE, 32f * UI_SCALE);
            var vlgRightSlot = rightBadgeSlot.AddComponent<VerticalLayoutGroup>();
            vlgRightSlot.spacing = 4 * UI_SCALE;
            vlgRightSlot.childAlignment = TextAnchor.MiddleCenter;
            vlgRightSlot.childControlWidth = false;
            vlgRightSlot.childControlHeight = false;
            vlgRightSlot.childForceExpandWidth = false;
            vlgRightSlot.childForceExpandHeight = false;

            // Бейдж режима «Спасение» (показывается только при включённом RescueMode)
            var rescueBadge = CreateUIObject("RescueBadge", rightBadgeSlot.transform, Vector2.zero, Vector2.zero, new Vector2(154, 28));
            var rescueBg = rescueBadge.AddComponent<Image>();
            if (sSlotCounter != null) { rescueBg.sprite = sSlotCounter; rescueBg.type = Image.Type.Sliced; }
            else rescueBg.color = ColSurfaceLowest;
            var hlgRescue = rescueBadge.AddComponent<HorizontalLayoutGroup>();
            hlgRescue.padding = Pad(8, 8, 0, 0);
            hlgRescue.spacing = 5 * UI_SCALE;
            hlgRescue.childAlignment = TextAnchor.MiddleCenter;
            hlgRescue.childControlWidth = false;
            hlgRescue.childControlHeight = false;
            var exitIconGo = CreateUIObject("Icon", rescueBadge.transform, Vector2.zero, Vector2.zero, new Vector2(15, 15));
            var exitIconImg = exitIconGo.AddComponent<Image>();
            exitIconImg.sprite = sIconExit;
            exitIconImg.preserveAspect = true;
            exitIconImg.raycastTarget = false;
            var rescueStatusText = CreateText(rescueBadge.transform, "ВЫХОД: СКРЫТ", fontMono, 9, FontStyles.Bold, ColSuccess, tracking: 1);
            rescueStatusText.textWrappingMode = TextWrappingModes.NoWrap;
            rescueStatusText.alignment = TextAlignmentOptions.MidlineLeft;
            rescueStatusText.GetComponent<RectTransform>().sizeDelta = new Vector2(114 * UI_SCALE, 18 * UI_SCALE);
            rescueBadge.SetActive(false);

            // Бейдж режима «Туман войны» (показывается только при включённом FogOfWar)
            var fogBadge = CreateUIObject("FogBadge", rightBadgeSlot.transform, Vector2.zero, Vector2.zero, new Vector2(126, 28));
            var fogBg = fogBadge.AddComponent<Image>();
            if (sSlotCounter != null) { fogBg.sprite = sSlotCounter; fogBg.type = Image.Type.Sliced; }
            else fogBg.color = ColSurfaceLowest;
            var hlgFog = fogBadge.AddComponent<HorizontalLayoutGroup>();
            hlgFog.padding = Pad(8, 8, 0, 0);
            hlgFog.spacing = 6 * UI_SCALE;
            hlgFog.childAlignment = TextAnchor.MiddleCenter;
            hlgFog.childControlWidth = false;
            hlgFog.childControlHeight = false;
            var fogDotGo = CreateUIObject("Dot", fogBadge.transform, Vector2.zero, Vector2.zero, new Vector2(8, 8));
            var fogDotImg = fogDotGo.AddComponent<Image>();
            if (sDot != null) fogDotImg.sprite = sDot;
            fogDotImg.color = new Color(168f / 255f, 85f / 255f, 247f / 255f, 1f);
            fogDotImg.raycastTarget = false;
            var fogStatusText = CreateText(fogBadge.transform, "ТУМАН: 6с", fontMono, 9, FontStyles.Bold, new Color(192f / 255f, 132f / 255f, 252f / 255f), tracking: 1);
            fogStatusText.textWrappingMode = TextWrappingModes.NoWrap;
            fogStatusText.alignment = TextAlignmentOptions.MidlineLeft;
            fogStatusText.GetComponent<RectTransform>().sizeDelta = new Vector2(88 * UI_SCALE, 18 * UI_SCALE);
            fogBadge.SetActive(false);

            // LED-отсек таймера (прибит к правому краю)
            var timerBay = CreateUIObject("TimerBay", headerDeck.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(148, 48));
            var timerBayRt = timerBay.GetComponent<RectTransform>();
            timerBayRt.pivot = new Vector2(1f, 0.5f);
            timerBayRt.anchoredPosition = new Vector2(-16f * UI_SCALE, 0f);
            var timerBayImg = timerBay.AddComponent<Image>();
            if (sSlotCounter != null) { timerBayImg.sprite = sSlotCounter; timerBayImg.type = Image.Type.Sliced; }
            else timerBayImg.color = ColSurfaceLowest;
            var hlgTB = timerBay.AddComponent<HorizontalLayoutGroup>();
            hlgTB.padding = Pad(12, 14, 0, 0);
            hlgTB.spacing = 10 * UI_SCALE;
            hlgTB.childAlignment = TextAnchor.MiddleRight;
            hlgTB.childControlWidth = false;
            hlgTB.childControlHeight = false;

            var timerCounterText = CreateText(timerBay.transform, "045", fontMono, 26, FontStyles.Bold, ColPrimaryContainer, tracking: 7);
            timerCounterText.textWrappingMode = TextWrappingModes.NoWrap;
            timerCounterText.GetComponent<RectTransform>().sizeDelta = new Vector2(96 * UI_SCALE, 32 * UI_SCALE);

            if (sIconTimer != null)
            {
                var timerIconGo = CreateUIObject("Icon", timerBay.transform, Vector2.zero, Vector2.zero, new Vector2(18, 18));
                var timerIconImg = timerIconGo.AddComponent<Image>();
                timerIconImg.sprite = sIconTimer;
                timerIconImg.color = ColPrimaryContainer;
                timerIconImg.raycastTarget = false;
            }

            // ---------- 2. РЯД ДЕЙСТВИЙ ----------
            var actionRow = CreateUIObject("ActionRow", deck.transform, Vector2.zero, Vector2.zero, new Vector2(0, 38));
            var arLe = actionRow.AddComponent<LayoutElement>();
            arLe.preferredHeight = 38 * UI_SCALE;
            arLe.minHeight = 38 * UI_SCALE;
            var hlgAction = actionRow.AddComponent<HorizontalLayoutGroup>();
            hlgAction.spacing = 10 * UI_SCALE;
            hlgAction.childAlignment = TextAnchor.MiddleLeft;
            hlgAction.childControlWidth = false;
            hlgAction.childControlHeight = false;

            var btnRestart = CreateActionButtonWithIcon("BtnRestart", actionRow.transform, "Заново", sIconRestart, 58f, fontMono, sBtnCyber).GetComponent<Button>();
            var btnPause = CreateActionButtonWithIcon("BtnPause", actionRow.transform, "Пауза", sIconPause, 52f, fontMono, sBtnCyber, out var pauseText, out var pauseIcon).GetComponent<Button>();
            var btnHint = CreateActionButtonWithIcon("BtnHint", actionRow.transform, "Подсказка", sIconHint, 82f, fontMono, sBtnCyber, out _, out var hintIcon).GetComponent<Button>();
            if (hintIcon != null) hintIcon.color = Color.white;

            var btnScanner = CreateActionButtonWithIcon("BtnScanner", actionRow.transform, "Лупа ×0", sIconLoupe, 108f, fontMono, sBtnCyber, out var scannerText, out var scannerIcon).GetComponent<Button>();
            if (scannerIcon != null) scannerIcon.color = Color.white;
            btnScanner.gameObject.SetActive(false);

            var actionSpacer = CreateUIObject("Spacer", actionRow.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            actionSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var mouseHint = CreateText(actionRow.transform, "ЛКМ — Открыть  •  ПКМ — Флаг", fontMono, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            mouseHint.textWrappingMode = TextWrappingModes.NoWrap;
            mouseHint.GetComponent<RectTransform>().sizeDelta = new Vector2(215 * UI_SCALE, 22 * UI_SCALE);

            // ---------- 3. СЕТКА МИННОГО ПОЛЯ ----------
            var gridWrapper = CreateUIObject("GridWrapper", deck.transform, Vector2.zero, Vector2.zero, new Vector2(0, 0));
            var gridWrapperImg = gridWrapper.AddComponent<Image>();
            if (sSlotInset != null) { gridWrapperImg.sprite = sSlotInset; gridWrapperImg.type = Image.Type.Sliced; }
            else gridWrapperImg.color = ColSurfaceLowest;
            var gwLe = gridWrapper.AddComponent<LayoutElement>();
            gwLe.preferredHeight = GridAvailableHeight * UI_SCALE;
            gwLe.flexibleHeight = 1;

            var gridContainerGo = CreateUIObject("GridContainer", gridWrapper.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(440, 440));
            var gridLayout = gridContainerGo.AddComponent<GridLayoutGroup>();
            gridLayout.childAlignment = TextAnchor.MiddleCenter;

            var boardView = gridContainerGo.AddComponent<BoardGridView>();
            SetPrivateField(boardView, "_gridContainer", gridContainerGo.GetComponent<RectTransform>());
            SetPrivateField(boardView, "_gridLayout", gridLayout);
            SetPrivateField(boardView, "_consoleFrame", deck.GetComponent<RectTransform>());
            boardView.ConfigureResources(sCellClosed, sCellHover, sCellPressed, sCellRevealed, sCellExploded,
                sIconFlag2, sIconMine, sIconFalseFlag, cellFont);
            boardView.ConfigureBonusSprites(sIconExit, sIconHeart, sIconShield, sIconPulse, sIconRadar, sIconLoupe, sIconCompass, sIconHint);
            SetPrivateField(boardView, "_availableWidth", GridAvailableWidth * UI_SCALE);
            SetPrivateField(boardView, "_availableHeight", GridAvailableHeight * UI_SCALE);

            // Всплывающий тост для уведомлений о бонусах / жизнях / компасе
            var toastGo = CreateUIObject("StatusToast", gridWrapper.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(390, 32));
            var toastRt = toastGo.GetComponent<RectTransform>();
            toastRt.anchoredPosition = new Vector2(0f, -10f * UI_SCALE);
            var toastBg = toastGo.AddComponent<Image>();
            toastBg.color = new Color(10f / 255f, 14f / 255f, 23f / 255f, 0.92f);
            toastBg.raycastTarget = false;
            var toastText = CreateText(toastGo.transform, "", fontMono, 11, FontStyles.Bold, ColPrimaryContainer, tracking: 2);
            toastText.alignment = TextAlignmentOptions.Center;
            toastText.textWrappingMode = TextWrappingModes.NoWrap;
            toastText.raycastTarget = false;
            var tTextRt = toastText.GetComponent<RectTransform>();
            tTextRt.anchorMin = Vector2.zero; tTextRt.anchorMax = Vector2.one;
            tTextRt.offsetMin = Vector2.zero; tTextRt.offsetMax = Vector2.zero;
            toastGo.SetActive(false);

            // ---------- 4. ПАНЕЛЬ СТАТУСА В НИЖНЕМ КОЛОНТИТУЛЕ ----------
            var footerDeck = CreateUIObject("FooterDeck", deck.transform, Vector2.zero, Vector2.zero, new Vector2(0, 32));
            footerDeck.AddComponent<Image>().color = ColSurfaceLow;
            footerDeck.AddComponent<RectMask2D>();
            var fdLe = footerDeck.AddComponent<LayoutElement>();
            fdLe.preferredHeight = 32 * UI_SCALE;
            fdLe.minHeight = 32 * UI_SCALE;

            var hlgFd = footerDeck.AddComponent<HorizontalLayoutGroup>();
            hlgFd.padding = Pad(16, 16, 0, 0);
            hlgFd.spacing = 8 * UI_SCALE;
            hlgFd.childAlignment = TextAnchor.MiddleCenter;
            hlgFd.childControlWidth = true;
            hlgFd.childControlHeight = true;
            hlgFd.childForceExpandWidth = false;
            hlgFd.childForceExpandHeight = true;

            // 4.1 Кластер флагов (иконка + текст)
            var flagsCluster = CreateUIObject("FlagsCluster", footerDeck.transform, Vector2.zero, Vector2.zero, new Vector2(110, 24));
            var fcLe = flagsCluster.AddComponent<LayoutElement>();
            fcLe.minWidth = 80 * UI_SCALE;
            fcLe.preferredWidth = 110 * UI_SCALE;
            fcLe.flexibleWidth = 0f;
            var hlgFlags = flagsCluster.AddComponent<HorizontalLayoutGroup>();
            hlgFlags.spacing = 6 * UI_SCALE;
            hlgFlags.childAlignment = TextAnchor.MiddleLeft;
            hlgFlags.childControlWidth = false;
            hlgFlags.childControlHeight = false;

            if (sIconFlag != null)
            {
                var fIconGo = CreateUIObject("Icon", flagsCluster.transform, Vector2.zero, Vector2.zero, new Vector2(14, 14));
                var fIconImg = fIconGo.AddComponent<Image>();
                fIconImg.sprite = sIconFlag;
                fIconImg.color = ColError;
                fIconImg.raycastTarget = false;
            }

            var flagsCountText = CreateText(flagsCluster.transform, "Флаги: 10 / 40", fontMono, 10, FontStyles.Normal, ColOnSurface, tracking: 2);
            flagsCountText.textWrappingMode = TextWrappingModes.NoWrap;
            flagsCountText.alignment = TextAlignmentOptions.MidlineLeft;
            flagsCountText.GetComponent<RectTransform>().sizeDelta = new Vector2(90 * UI_SCALE, 20 * UI_SCALE);

            // Распорка 1
            var fs1 = CreateUIObject("Spacer1", footerDeck.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            var fs1Le = fs1.AddComponent<LayoutElement>();
            fs1Le.minWidth = 0f;
            fs1Le.preferredWidth = 0f;
            fs1Le.flexibleWidth = 1f;

            // 4.2 Кластер сложности (иконка + текст)
            var diffCluster = CreateUIObject("DiffCluster", footerDeck.transform, Vector2.zero, Vector2.zero, new Vector2(180, 24));
            var dcLe = diffCluster.AddComponent<LayoutElement>();
            dcLe.minWidth = 140 * UI_SCALE;
            dcLe.preferredWidth = 180 * UI_SCALE;
            dcLe.flexibleWidth = 0f;
            var hlgDiff = diffCluster.AddComponent<HorizontalLayoutGroup>();
            hlgDiff.spacing = 6 * UI_SCALE;
            hlgDiff.childAlignment = TextAnchor.MiddleLeft;
            hlgDiff.childControlWidth = false;
            hlgDiff.childControlHeight = false;

            if (sIconGrid != null)
            {
                var gIconGo = CreateUIObject("Icon", diffCluster.transform, Vector2.zero, Vector2.zero, new Vector2(14, 14));
                var gIconImg = gIconGo.AddComponent<Image>();
                gIconImg.sprite = sIconGrid;
                gIconImg.color = ColOnSurfaceVariant;
                gIconImg.raycastTarget = false;
            }

            var bottomDiffText = CreateText(diffCluster.transform, "Сложность: 16×16 • 40 мин", fontMono, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            bottomDiffText.textWrappingMode = TextWrappingModes.NoWrap;
            bottomDiffText.alignment = TextAlignmentOptions.MidlineLeft;
            bottomDiffText.GetComponent<RectTransform>().sizeDelta = new Vector2(158 * UI_SCALE, 20 * UI_SCALE);

            // Распорка 2
            var fs2 = CreateUIObject("Spacer2", footerDeck.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            var fs2Le = fs2.AddComponent<LayoutElement>();
            fs2Le.minWidth = 0f;
            fs2Le.preferredWidth = 0f;
            fs2Le.flexibleWidth = 1f;

            // 4.3 Кластер статуса (PulseDot + метка)
            var statusCluster = CreateUIObject("StatusCluster", footerDeck.transform, Vector2.zero, Vector2.zero, new Vector2(118, 24));
            var scLe = statusCluster.AddComponent<LayoutElement>();
            scLe.minWidth = 70 * UI_SCALE;
            scLe.preferredWidth = 118 * UI_SCALE;
            scLe.flexibleWidth = 0f;
            var hlgStatus = statusCluster.AddComponent<HorizontalLayoutGroup>();
            hlgStatus.spacing = 6 * UI_SCALE;
            hlgStatus.childAlignment = TextAnchor.MiddleLeft;
            hlgStatus.childControlWidth = false;
            hlgStatus.childControlHeight = false;

            var statusDot = CreatePulseDot(statusCluster.transform, ColPrimaryContainer, 8f, sDot).GetComponent<Image>();
            var statusLabel = CreateText(statusCluster.transform, "В процессе", fontMono, 10, FontStyles.Bold, ColOnSurface, tracking: 2);
            statusLabel.textWrappingMode = TextWrappingModes.NoWrap;
            statusLabel.alignment = TextAlignmentOptions.MidlineLeft;
            statusLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(102 * UI_SCALE, 20 * UI_SCALE);

            // Распорка 3
            var fs3 = CreateUIObject("Spacer3", footerDeck.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            var fs3Le = fs3.AddComponent<LayoutElement>();
            fs3Le.minWidth = 0f;
            fs3Le.preferredWidth = 0f;
            fs3Le.flexibleWidth = 1f;

            // 4.4 Подсказка по горячим клавишам
            var shortcutCluster = CreateUIObject("ShortcutCluster", footerDeck.transform, Vector2.zero, Vector2.zero, new Vector2(160, 24));
            var shLe = shortcutCluster.AddComponent<LayoutElement>();
            shLe.minWidth = 120 * UI_SCALE;
            shLe.preferredWidth = 160 * UI_SCALE;
            shLe.flexibleWidth = 0f;
            var hlgShortcut = shortcutCluster.AddComponent<HorizontalLayoutGroup>();
            hlgShortcut.childAlignment = TextAnchor.MiddleRight;
            hlgShortcut.childControlWidth = false;
            hlgShortcut.childControlHeight = false;

            var shortcutText = CreateText(shortcutCluster.transform, "[Пробел / F2 — Рестарт]", fontMono, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            shortcutText.textWrappingMode = TextWrappingModes.NoWrap;
            shortcutText.alignment = TextAlignmentOptions.MidlineRight;
            shortcutText.GetComponent<RectTransform>().sizeDelta = new Vector2(158 * UI_SCALE, 20 * UI_SCALE);

            // ---------- Подключение HeaderStatusView ----------
            headerStatusView = headerDeck.AddComponent<HeaderStatusView>();
            SetPrivateField(headerStatusView, "_mineCounterText", mineCounterText);
            SetPrivateField(headerStatusView, "_timerText", timerCounterText);
            SetPrivateField(headerStatusView, "_btnRestart", btnRestart);
            SetPrivateField(headerStatusView, "_btnPause", btnPause);
            SetPrivateField(headerStatusView, "_btnHint", btnHint);
            SetPrivateField(headerStatusView, "_btnScanner", btnScanner);
            SetPrivateField(headerStatusView, "_pauseText", pauseText);
            SetPrivateField(headerStatusView, "_pauseIcon", pauseIcon);
            SetPrivateField(headerStatusView, "_hintIcon", hintIcon);
            SetPrivateField(headerStatusView, "_scannerIcon", scannerIcon);
            SetPrivateField(headerStatusView, "_scannerText", scannerText);
            SetPrivateField(headerStatusView, "_livesContainer", livesContainer);
            SetPrivateField(headerStatusView, "_heartIcons", heartIcons);
            SetPrivateField(headerStatusView, "_shieldBadge", shieldBadge);
            SetPrivateField(headerStatusView, "_shieldCountText", shieldCountText);
            SetPrivateField(headerStatusView, "_rescueBadge", rescueBadge);
            SetPrivateField(headerStatusView, "_rescueStatusText", rescueStatusText);
            SetPrivateField(headerStatusView, "_fogBadge", fogBadge);
            SetPrivateField(headerStatusView, "_fogStatusText", fogStatusText);
            SetPrivateField(headerStatusView, "_toastContainer", toastGo);
            SetPrivateField(headerStatusView, "_toastText", toastText);
            SetPrivateField(headerStatusView, "_toastBg", toastBg);
            SetPrivateField(headerStatusView, "_flagsCountText", flagsCountText);
            SetPrivateField(headerStatusView, "_bottomDifficultyText", bottomDiffText);
            SetPrivateField(headerStatusView, "_statusDot", statusDot);
            SetPrivateField(headerStatusView, "_statusLabel", statusLabel);
            headerStatusView.PauseSprite = sIconPause;
            headerStatusView.PlaySprite = sIconPlay;

            return deck;
        }

        // ==================================================================
        // МОДАЛЬНЫЕ ОКНА
        // ==================================================================
        private static DefeatModal BuildDefeatModal(Transform parent, TMP_FontAsset font, Sprite sPanel, Sprite sBtnDanger, Sprite sBtnCyber, Sprite sIconAlert, Sprite sSlotMini)
        {
            var modalRoot = CreateUIObject("DefeatModalRoot", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var backdrop = CreateModalBackdrop("Backdrop", modalRoot.transform, new Color(0.02f, 0.03f, 0.05f, 0.86f));
            var panel = CreateUIObject("Panel", backdrop.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(560, 470));
            var pImg = panel.AddComponent<Image>();
            pImg.sprite = sPanel;
            pImg.type = Image.Type.Sliced;

            var vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(28, 28, 22, 22);
            vlg.spacing = 10 * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Эмблема (центрированный ряд, чтобы VLG её не растягивал)
            var emblemRow = CreateUIObject("EmblemRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 62));
            var erLe = emblemRow.AddComponent<LayoutElement>();
            erLe.preferredHeight = 62 * UI_SCALE;
            var hlgEmblem = emblemRow.AddComponent<HorizontalLayoutGroup>();
            hlgEmblem.childAlignment = TextAnchor.MiddleCenter;
            hlgEmblem.childControlWidth = false;
            hlgEmblem.childControlHeight = false;

            var emblemGo = CreateUIObject("Emblem", emblemRow.transform, Vector2.zero, Vector2.zero, new Vector2(58, 58));
            emblemGo.AddComponent<Image>().color = new Color(0.08f, 0.05f, 0.08f, 0.9f);
            if (sIconAlert != null)
            {
                var iconGo = CreateUIObject("Icon", emblemGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(34, 34));
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.sprite = sIconAlert;
                iconImg.color = ColError;
                iconImg.raycastTarget = false;
            }

            // Ряд заголовка: "Детонация" + бейдж
            var titleRow = CreateUIObject("TitleRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 38));
            var trLe = titleRow.AddComponent<LayoutElement>();
            trLe.preferredHeight = 38 * UI_SCALE;
            var hlgTitle = titleRow.AddComponent<HorizontalLayoutGroup>();
            hlgTitle.spacing = 12 * UI_SCALE;
            hlgTitle.childAlignment = TextAnchor.MiddleCenter;
            hlgTitle.childControlWidth = false;
            hlgTitle.childControlHeight = false;

            var title = CreateText(titleRow.transform, "Детонация", font, 30, FontStyles.Bold, ColPrimary, tracking: 2);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(168 * UI_SCALE, 38 * UI_SCALE);

            var badgeGo = CreateUIObject("Badge", titleRow.transform, Vector2.zero, Vector2.zero, new Vector2(104, 26));
            badgeGo.AddComponent<Image>().color = new Color(0.35f, 0.05f, 0.12f, 0.9f);
            var badge = CreateText(badgeGo.transform, "ПОРАЖЕНИЕ", font, 10, FontStyles.Bold, ColError, tracking: 5);
            badge.alignment = TextAlignmentOptions.Center;
            var bRt = badge.GetComponent<RectTransform>();
            bRt.anchorMin = Vector2.zero; bRt.anchorMax = Vector2.one; bRt.offsetMin = Vector2.zero; bRt.offsetMax = Vector2.zero;

            var subtitle = CreateText(panel.transform, "Сектор подорван на мине", font, 13, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            subtitle.alignment = TextAlignmentOptions.Center;
            var leSub = subtitle.gameObject.AddComponent<LayoutElement>();
            leSub.preferredHeight = 22 * UI_SCALE;

            // Статистика
            var statsRow = CreateUIObject("StatsRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 74));
            var leStats = statsRow.AddComponent<LayoutElement>();
            leStats.preferredHeight = 74 * UI_SCALE;
            var hlgStats = statsRow.AddComponent<HorizontalLayoutGroup>();
            hlgStats.spacing = 12 * UI_SCALE;
            hlgStats.childAlignment = TextAnchor.MiddleCenter;
            hlgStats.childControlWidth = true;
            hlgStats.childControlHeight = true;
            hlgStats.childForceExpandWidth = true;

            CreateStatTile(statsRow.transform, "ВРЕМЯ", "02:08", font, ColPrimaryContainer, out var tTime);
            CreateStatTile(statsRow.transform, "ОТКРЫТО", "68%", font, ColPrimaryContainer, out var tOpened);
            CreateStatTile(statsRow.transform, "ОСТАЛОСЬ МИН", "12", font, ColError, out var tMines);

            // Кнопки
            var btnRow = CreateUIObject("ButtonRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 44));
            var leBtns = btnRow.AddComponent<LayoutElement>();
            leBtns.preferredHeight = 44 * UI_SCALE;
            var hlg = btnRow.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14 * UI_SCALE;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;

            var btnRetry = CreateActionButton(btnRow.transform, "Попробовать снова", font, sBtnDanger, 220, 44);
            var btnInspect = CreateActionButton(btnRow.transform, "Обзор поля", font, sBtnCyber, 200, 44);

            // Ссылка возврата в меню
            var linkRow = CreateUIObject("LinkRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 24));
            var leLink = linkRow.AddComponent<LayoutElement>();
            leLink.preferredHeight = 24 * UI_SCALE;
            var btnMenu = CreateActionButton(linkRow.transform, "← В главное меню", font, null, 220, 24);
            // Ссылка лежит прямо под layout-группой панели, поэтому её rect нужно
            // прижать к левому краю, а не центрировать по точке привязки.
            var menuRt = btnMenu.GetComponent<RectTransform>();
            menuRt.pivot = new Vector2(0f, 0.5f);
            menuRt.anchoredPosition = Vector2.zero;
            var linkText = btnMenu.GetComponentInChildren<TextMeshProUGUI>();
            if (linkText != null)
            {
                linkText.color = ColOnSurfaceVariant;
                linkText.fontStyle = FontStyles.Normal;
            }

            var dm = modalRoot.AddComponent<DefeatModal>();
            SetPrivateField(dm, "_panel", backdrop);
            SetPrivateField(dm, "_sectorSubtitleText", subtitle);
            SetPrivateField(dm, "_timeStatText", tTime);
            SetPrivateField(dm, "_openedPercentText", tOpened);
            SetPrivateField(dm, "_remainingMinesText", tMines);
            SetPrivateField(dm, "_retryButton", btnRetry);
            SetPrivateField(dm, "_inspectButton", btnInspect);
            SetPrivateField(dm, "_menuButton", btnMenu);
            backdrop.SetActive(false);
            return dm;
        }

        private static VictoryModal BuildVictoryModal(Transform parent, TMP_FontAsset font, Sprite sPanel, Sprite sBtnCyber, Sprite sBtnAccent, Sprite sIconTarget, Sprite sTabActive, Sprite sDotSprite)
        {
            var modalRoot = CreateUIObject("VictoryModalRoot", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var backdrop = CreateModalBackdrop("Backdrop", modalRoot.transform, new Color(0.02f, 0.03f, 0.05f, 0.86f));
            var panel = CreateUIObject("Panel", backdrop.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(560, 560));
            var pImg = panel.AddComponent<Image>();
            pImg.sprite = sPanel;
            pImg.type = Image.Type.Sliced;

            var vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(28, 28, 24, 24);
            vlg.spacing = 10 * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Пилюля бейджа миссии (центрированный ряд, чтобы VLG её не растягивал)
            var badgeRow = CreateUIObject("BadgeRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 36));
            var badgeLe = badgeRow.AddComponent<LayoutElement>();
            badgeLe.preferredHeight = 36 * UI_SCALE;
            var hlgBadgeRow = badgeRow.AddComponent<HorizontalLayoutGroup>();
            hlgBadgeRow.childAlignment = TextAnchor.MiddleCenter;
            hlgBadgeRow.childControlWidth = false;
            hlgBadgeRow.childControlHeight = false;

            var badgeGo = CreateUIObject("Badge", badgeRow.transform, Vector2.zero, Vector2.zero, new Vector2(236, 30));
            if (sTabActive != null)
            {
                var badgeImg = badgeGo.AddComponent<Image>();
                badgeImg.sprite = sTabActive;
                badgeImg.type = Image.Type.Sliced;
            }
            else
            {
                badgeGo.AddComponent<Image>().color = new Color(0f, 0.95f, 1f, 0.14f);
            }
            var hlgBadge = badgeGo.AddComponent<HorizontalLayoutGroup>();
            hlgBadge.spacing = 10 * UI_SCALE;
            hlgBadge.childAlignment = TextAnchor.MiddleCenter;
            hlgBadge.childControlWidth = false;
            hlgBadge.childControlHeight = false;
            CreatePulseDot(badgeGo.transform, ColPrimaryContainer, 8f, sDotSprite);
            var badge = CreateText(badgeGo.transform, "МИССИЯ ВЫПОЛНЕНА", font, 11, FontStyles.Bold, ColPrimaryContainer, tracking: 6);
            badge.textWrappingMode = TextWrappingModes.NoWrap;
            badge.alignment = TextAlignmentOptions.Center;
            badge.GetComponent<RectTransform>().sizeDelta = new Vector2(176 * UI_SCALE, 20 * UI_SCALE);

            var title = CreateText(panel.transform, "Победа!", font, 34, FontStyles.Bold, ColPrimary, tracking: 1);
            title.alignment = TextAlignmentOptions.Center;
            var leTitle = title.gameObject.AddComponent<LayoutElement>();
            leTitle.preferredHeight = 44 * UI_SCALE;

            var subtitle = CreateText(panel.transform, "Все мины успешно обезврежены", font, 13, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            subtitle.alignment = TextAlignmentOptions.Center;
            var leSub = subtitle.gameObject.AddComponent<LayoutElement>();
            leSub.preferredHeight = 22 * UI_SCALE;

            // Статистика
            var statsRow = CreateUIObject("StatsRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 74));
            var leStats = statsRow.AddComponent<LayoutElement>();
            leStats.preferredHeight = 74 * UI_SCALE;
            var hlgStats = statsRow.AddComponent<HorizontalLayoutGroup>();
            hlgStats.spacing = 12 * UI_SCALE;
            hlgStats.childAlignment = TextAnchor.MiddleCenter;
            hlgStats.childControlWidth = true;
            hlgStats.childControlHeight = true;
            hlgStats.childForceExpandWidth = true;

            CreateStatTile(statsRow.transform, "ВРЕМЯ", "42 сек", font, ColPrimaryContainer, out var tTime);
            CreateStatTile(statsRow.transform, "СЛОЖНОСТЬ", "16×16 • 40м", font, ColPrimaryContainer, out var tDiff);
            CreateStatTile(statsRow.transform, "РЕКОРД", "Новый!", font, ColSuccess, out var tRecord);

            // Позывной
            var nameLabel = CreateText(panel.transform, "Имя игрока", font, 11, FontStyles.Bold, ColOnSurfaceVariant, tracking: 4);
            nameLabel.alignment = TextAlignmentOptions.MidlineLeft;
            nameLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(200 * UI_SCALE, 20 * UI_SCALE);
            var leName = nameLabel.gameObject.AddComponent<LayoutElement>();
            leName.preferredHeight = 20 * UI_SCALE;

            var inputRow = CreateUIObject("InputRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 44));
            var leInput = inputRow.AddComponent<LayoutElement>();
            leInput.preferredHeight = 44 * UI_SCALE;
            var inputGo = CreateUIObject("CallsignInput", inputRow.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            inputGo.AddComponent<Image>().color = ColSurfaceLow;
            var tmpInput = inputGo.AddComponent<TMP_InputField>();

            var textCompGo = CreateUIObject("Text", inputGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var textComp = textCompGo.AddComponent<TextMeshProUGUI>();
            if (font != null) textComp.font = font;
            textComp.fontSize = 14 * UI_SCALE;
            textComp.color = ColPrimaryContainer;
            textComp.alignment = TextAlignmentOptions.MidlineLeft;
            tmpInput.textComponent = textComp;
            tmpInput.text = "Игрок 1";

            // Основной CTA
            var btnSave = CreateActionButton(panel.transform, "Сохранить результат", font, sBtnAccent, 0, 46);
            var saveBtnTxt = btnSave.GetComponentInChildren<TextMeshProUGUI>();
            if (saveBtnTxt != null)
            {
                saveBtnTxt.color = ColOnPrimaryContainer;
                saveBtnTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(0 * UI_SCALE, 46 * UI_SCALE);
            }

            // Второстепенные действия
            var btnRow = CreateUIObject("ActionsRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 44));
            var leBtns = btnRow.AddComponent<LayoutElement>();
            leBtns.preferredHeight = 44 * UI_SCALE;
            var hlgBtn = btnRow.AddComponent<HorizontalLayoutGroup>();
            hlgBtn.spacing = 14 * UI_SCALE;
            hlgBtn.childAlignment = TextAnchor.MiddleCenter;
            hlgBtn.childControlWidth = true;
            hlgBtn.childControlHeight = true;

            var btnNew = CreateActionButton(btnRow.transform, "Новая игра", font, sBtnCyber, 0, 44);
            var btnMenu = CreateActionButton(btnRow.transform, "В меню", font, sBtnCyber, 0, 44);

            var vm = modalRoot.AddComponent<VictoryModal>();
            SetPrivateField(vm, "_panel", backdrop);
            SetPrivateField(vm, "_timeText", tTime);
            SetPrivateField(vm, "_difficultyText", tDiff);
            SetPrivateField(vm, "_recordStatusText", tRecord);
            SetPrivateField(vm, "_callsignInput", tmpInput);
            SetPrivateField(vm, "_saveRecordButton", btnSave);
            SetPrivateField(vm, "_saveButtonText", saveBtnTxt);
            SetPrivateField(vm, "_newGameButton", btnNew);
            SetPrivateField(vm, "_menuButton", btnMenu);
            backdrop.SetActive(false);
            return vm;
        }

        private static SettingsModal BuildSettingsModal(Transform parent, TMP_FontAsset font, TMP_FontAsset fontSans,
            Sprite sPanel, Sprite sBtnCyber, Sprite sBtnAccent, Sprite sIconSliders, Sprite sIconClose, Sprite sCardActive,
            Sprite sIconHeart, Sprite sIconShield, Sprite sIconPulse, Sprite sIconRadar, Sprite sIconLoupe, Sprite sIconCompass, Sprite sIconHint)
        {
            var modalRoot = CreateUIObject("SettingsModalRoot", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var backdrop = CreateModalBackdrop("Backdrop", modalRoot.transform, new Color(0.02f, 0.03f, 0.05f, 0.86f));
            var panel = CreateUIObject("Panel", backdrop.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(790, 526));
            var pImg = panel.AddComponent<Image>();
            pImg.sprite = sPanel;
            pImg.type = Image.Type.Sliced;

            var vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(26, 26, 18, 18);
            vlg.spacing = 10 * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // ---------- Заголовок ----------
            var headerRow = CreateUIObject("ModalHeader", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 54));
            var leHeader = headerRow.AddComponent<LayoutElement>();
            leHeader.preferredHeight = 54 * UI_SCALE;
            var hlgHeader = headerRow.AddComponent<HorizontalLayoutGroup>();
            hlgHeader.spacing = 14 * UI_SCALE;
            hlgHeader.childAlignment = TextAnchor.MiddleLeft;
            hlgHeader.childControlWidth = false;
            hlgHeader.childControlHeight = false;

            var iconBox = CreateUIObject("IconBox", headerRow.transform, Vector2.zero, Vector2.zero, new Vector2(42, 42));
            iconBox.AddComponent<Image>().color = new Color(0f, 0.95f, 1f, 0.14f);
            if (sIconSliders != null)
            {
                var slGo = CreateUIObject("Icon", iconBox.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22, 22));
                var slImg = slGo.AddComponent<Image>();
                slImg.sprite = sIconSliders;
                slImg.color = ColPrimaryContainer;
                slImg.raycastTarget = false;
            }

            var headerTextCol = CreateUIObject("Titles", headerRow.transform, Vector2.zero, Vector2.zero, new Vector2(430, 46));
            var vlgTitles = headerTextCol.AddComponent<VerticalLayoutGroup>();
            vlgTitles.spacing = 2 * UI_SCALE;
            vlgTitles.childAlignment = TextAnchor.MiddleLeft;
            vlgTitles.childControlWidth = false;
            vlgTitles.childControlHeight = false;

            var title = CreateText(headerTextCol.transform, "Параметры игры", font, 18, FontStyles.Bold, ColPrimary, tracking: 2);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(430 * UI_SCALE, 24 * UI_SCALE);

            var subtitle = CreateText(headerTextCol.transform, "Конфигурация игрового поля и зарядов", font, 11, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            subtitle.textWrappingMode = TextWrappingModes.NoWrap;
            subtitle.GetComponent<RectTransform>().sizeDelta = new Vector2(430 * UI_SCALE, 20 * UI_SCALE);

            var headerSpacer = CreateUIObject("Spacer", headerRow.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            headerSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var btnClose = CreateIconButton("BtnClose", headerRow.transform, sIconClose, out _).GetComponent<Button>();

            // Разделитель
            var divider = CreateUIObject("Divider", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 1));
            var leDiv = divider.AddComponent<LayoutElement>();
            leDiv.preferredHeight = 1 * UI_SCALE;
            divider.AddComponent<Image>().color = ColOutline;

            // ---------- Сегментированные вкладки настроек (Поле / Режимы / Вид и звук) ----------
            var tabBar = CreateUIObject("SettingsTabBar", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 38));
            var leTabBar = tabBar.AddComponent<LayoutElement>();
            leTabBar.preferredHeight = 38 * UI_SCALE;
            tabBar.AddComponent<Image>().color = ColSurfaceLowest;
            var hlgTabs = tabBar.AddComponent<HorizontalLayoutGroup>();
            hlgTabs.padding = Pad(4, 4, 4, 4);
            hlgTabs.spacing = 4 * UI_SCALE;
            hlgTabs.childControlWidth = true;
            hlgTabs.childControlHeight = true;
            hlgTabs.childForceExpandWidth = true;
            hlgTabs.childForceExpandHeight = true;

            var tabBoardBtn = CreateSettingsTabButton(tabBar.transform, "Поле", font, out var tabBoardBg, out var tabBoardLbl);
            var tabModesBtn = CreateSettingsTabButton(tabBar.transform, "Режимы", font, out var tabModesBg, out var tabModesLbl);
            var tabAppearBtn = CreateSettingsTabButton(tabBar.transform, "Вид и звук", font, out var tabAppearBg, out var tabAppearLbl);

            // Фиксированный контейнер содержимого вкладок, чтобы окно не прыгало по высоте
            var tabsContent = CreateUIObject("SettingsTabsContent", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 294));
            var leTabsContent = tabsContent.AddComponent<LayoutElement>();
            leTabsContent.preferredHeight = 294 * UI_SCALE;
            leTabsContent.minHeight = 294 * UI_SCALE;

            var boardTabContent = CreateSettingsTabPage("Tab_Board", tabsContent.transform, 8);
            var modesTabContent = CreateSettingsTabPage("Tab_Modes", tabsContent.transform, 10);
            var appearanceTabContent = CreateSettingsTabPage("Tab_Appearance", tabsContent.transform, 10);

            // ---------- Вкладка 1: Поле (сложность + ручная сетка + плотность) ----------
            var secLabel = CreateSectionLabel(boardTabContent.transform, "ВЫБЕРИТЕ СЛОЖНОСТЬ", font);
            var presetsRow = CreateUIObject("PresetsRow", boardTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 68));
            var lePresets = presetsRow.AddComponent<LayoutElement>();
            lePresets.preferredHeight = 68 * UI_SCALE;
            var hlgPresets = presetsRow.AddComponent<HorizontalLayoutGroup>();
            hlgPresets.spacing = 10 * UI_SCALE;
            hlgPresets.childAlignment = TextAnchor.MiddleLeft;
            hlgPresets.childControlWidth = true;
            hlgPresets.childControlHeight = true;
            hlgPresets.childForceExpandWidth = true;

            var btnBeg = CreatePresetCard(presetsRow.transform, "LVL 1", "Новичок", "9 × 9 • 10 мин", font, sBtnCyber, out var indBeg);
            var btnInt = CreatePresetCard(presetsRow.transform, "LVL 2", "Любитель", "16 × 16 • 40 мин", font, sBtnCyber, out var indInt);
            var btnExp = CreatePresetCard(presetsRow.transform, "LVL 3", "Профессионал", "30 × 16 • 99 мин", font, sBtnCyber, out var indExp);
            var btnCust = CreatePresetCard(presetsRow.transform, "ОСОБЫЙ", "Особый", "Настраиваемый", font, sBtnCyber, out var indCust);

            // ---------- Секция: своя сетка ----------
            var secRow = CreateUIObject("CustomSectionHeader", boardTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 22));
            var leSec = secRow.AddComponent<LayoutElement>();
            leSec.preferredHeight = 22 * UI_SCALE;
            var hlgSec = secRow.AddComponent<HorizontalLayoutGroup>();
            hlgSec.childAlignment = TextAnchor.MiddleLeft;
            hlgSec.childControlWidth = false;
            hlgSec.childControlHeight = false;

            var secLeft = CreateText(secRow.transform, "ТОЧНАЯ НАСТРОЙКА СЕТКИ", font, 11, FontStyles.Bold, ColOnSurfaceVariant, tracking: 5);
            secLeft.textWrappingMode = TextWrappingModes.NoWrap;
            secLeft.GetComponent<RectTransform>().sizeDelta = new Vector2(300 * UI_SCALE, 20 * UI_SCALE);

            var secSpacer = CreateUIObject("Spacer", secRow.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            secSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var secRight = CreateText(secRow.transform, "Ручной ввод параметров", font, 11, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            secRight.textWrappingMode = TextWrappingModes.NoWrap;
            secRight.GetComponent<RectTransform>().sizeDelta = new Vector2(200 * UI_SCALE, 20 * UI_SCALE);

            var customCont = CreateUIObject("CustomContainer", boardTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 114));
            var leCust = customCont.AddComponent<LayoutElement>();
            leCust.preferredHeight = 114 * UI_SCALE;
            var hlgCust = customCont.AddComponent<HorizontalLayoutGroup>();
            hlgCust.spacing = 10 * UI_SCALE;
            hlgCust.childAlignment = TextAnchor.MiddleLeft;
            hlgCust.childControlWidth = true;
            hlgCust.childControlHeight = true;
            hlgCust.childForceExpandWidth = true;

            CreateStepperWithSlider(customCont.transform, "Высота", "16", 9, 24, font, out var txtH, out var btnHMinus, out var btnHPlus, out var sldH, out _);
            CreateStepperWithSlider(customCont.transform, "Ширина", "30", 9, 30, font, out var txtW, out var btnWMinus, out var btnWPlus, out var sldW, out _);
            CreateStepperWithSlider(customCont.transform, "Число мин", "99", 10, 432, font, out var txtM, out var btnMMinus, out var btnMPlus, out var sldM, out var minesRangeText);

            // ---------- Итоговая карточка ----------
            var summaryCard = CreateUIObject("SummaryCard", boardTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 38));
            var leSum = summaryCard.AddComponent<LayoutElement>();
            leSum.preferredHeight = 38 * UI_SCALE;
            summaryCard.AddComponent<Image>().color = ColSurfaceLowest;
            var hlgSummary = summaryCard.AddComponent<HorizontalLayoutGroup>();
            hlgSummary.padding = Pad(14, 14, 0, 0);
            hlgSummary.spacing = 10 * UI_SCALE;
            hlgSummary.childAlignment = TextAnchor.MiddleLeft;
            hlgSummary.childControlWidth = false;
            hlgSummary.childControlHeight = true;

            var densityText = CreateText(summaryCard.transform, "Плотность мин: 20.6%", font, 12, FontStyles.Bold, ColPrimary, tracking: 2);
            densityText.textWrappingMode = TextWrappingModes.NoWrap;
            densityText.GetComponent<RectTransform>().sizeDelta = new Vector2(200 * UI_SCALE, 20 * UI_SCALE);

            var densityBadge = CreateText(summaryCard.transform, "[ОПТИМАЛЬНО]", font, 10, FontStyles.Bold, ColPrimaryContainer, tracking: 4);
            densityBadge.textWrappingMode = TextWrappingModes.NoWrap;
            densityBadge.GetComponent<RectTransform>().sizeDelta = new Vector2(130 * UI_SCALE, 20 * UI_SCALE);

            var spacerSC = CreateUIObject("Spacer", summaryCard.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            spacerSC.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var totalCellsText = CreateText(summaryCard.transform, "Всего ячеек: 480 • 1-й клик: 100% безопасен", font, 11, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            totalCellsText.textWrappingMode = TextWrappingModes.NoWrap;
            totalCellsText.GetComponent<RectTransform>().sizeDelta = new Vector2(330 * UI_SCALE, 20 * UI_SCALE);

            // ---------- Вкладка 3: Вид и звук (сетка тем 2×2 + громкость) ----------
            CreateSectionLabel(appearanceTabContent.transform, "ТЕМА ОФОРМЛЕНИЯ", font);
            var themesRow1 = CreateUIObject("ThemesRow1", appearanceTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 68));
            themesRow1.AddComponent<LayoutElement>().preferredHeight = 68 * UI_SCALE;
            var hlgThemes1 = themesRow1.AddComponent<HorizontalLayoutGroup>();
            hlgThemes1.spacing = 10 * UI_SCALE;
            hlgThemes1.childAlignment = TextAnchor.MiddleLeft;
            hlgThemes1.childControlWidth = true;
            hlgThemes1.childControlHeight = true;
            hlgThemes1.childForceExpandWidth = true;

            var btnThemeCyber = CreatePresetCard(themesRow1.transform, "ПО УМОЛЧАНИЮ", "Кибер", "Неоновый тёмный HUD", font, sBtnCyber, out var indThemeCyber);
            var btnThemeClassic = CreatePresetCard(themesRow1.transform, "RETRO 95", "Классический", "Стиль Windows 95/XP", font, sBtnCyber, out var indThemeClassic);

            var themesRow2 = CreateUIObject("ThemesRow2", appearanceTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 68));
            themesRow2.AddComponent<LayoutElement>().preferredHeight = 68 * UI_SCALE;
            var hlgThemes2 = themesRow2.AddComponent<HorizontalLayoutGroup>();
            hlgThemes2.spacing = 10 * UI_SCALE;
            hlgThemes2.childAlignment = TextAnchor.MiddleLeft;
            hlgThemes2.childControlWidth = true;
            hlgThemes2.childControlHeight = true;
            hlgThemes2.childForceExpandWidth = true;

            var btnThemeChristmas = CreatePresetCard(themesRow2.transform, "ЗИМА • ИНЕЙ", "Мерри кристмас", "Декор, иней и звуки", font, sBtnCyber, out var indThemeChristmas);
            var btnThemeGlass = CreatePresetCard(themesRow2.transform, "СТЕКЛО", "Liquid Glass", "Матовое стекло и свет", font, sBtnCyber, out var indThemeGlass);
            foreach (var tb in new[] { btnThemeCyber, btnThemeClassic, btnThemeChristmas, btnThemeGlass })
            {
                var leT = tb.GetComponent<LayoutElement>();
                if (leT != null) leT.preferredHeight = 68 * UI_SCALE;
            }

            // ---------- Вкладка 2: Режимы игры и модификаторы (сетка 2×2 с воздухом) ----------
            var modesBox = CreateUIObject("ModeSettingsBox", modesTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 260));
            var leModes = modesBox.AddComponent<LayoutElement>();
            leModes.preferredHeight = 260 * UI_SCALE;
            modesBox.AddComponent<Image>().color = ColSurfaceLow;
            var vlgModes = modesBox.AddComponent<VerticalLayoutGroup>();
            vlgModes.padding = Pad(16, 16, 14, 14);
            vlgModes.spacing = 12 * UI_SCALE;
            vlgModes.childControlWidth = true;
            vlgModes.childControlHeight = true;
            vlgModes.childForceExpandWidth = true;
            vlgModes.childForceExpandHeight = false;

            var modesTitle = CreateText(modesBox.transform, "РЕЖИМЫ И МОДИФИКАТОРЫ", font, 10, FontStyles.Bold, ColOnSurfaceVariant, tracking: 5);
            modesTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 16 * UI_SCALE;
            modesTitle.textWrappingMode = TextWrappingModes.NoWrap;
            modesTitle.alignment = TextAlignmentOptions.MidlineLeft;

            // Ряд 1: Система жизней + Бонусы на поле
            var modesCardsRow1 = CreateUIObject("ModesCardsRow1", modesBox.transform, Vector2.zero, Vector2.zero, new Vector2(0, 82));
            modesCardsRow1.AddComponent<LayoutElement>().preferredHeight = 82 * UI_SCALE;
            var hlgMCR1 = modesCardsRow1.AddComponent<HorizontalLayoutGroup>();
            hlgMCR1.spacing = 10 * UI_SCALE;
            hlgMCR1.childAlignment = TextAnchor.MiddleCenter;
            hlgMCR1.childControlWidth = true;
            hlgMCR1.childControlHeight = true;
            hlgMCR1.childForceExpandWidth = true;
            hlgMCR1.childForceExpandHeight = true;

            // --- Карточка 1: Система жизней ---
            var livesCard = CreateModeCard("LivesCard", modesCardsRow1.transform);
            var livesToggle = CreateCompactToggle(livesCard.transform, "Система жизней", font);

            var livesStepper = CreateUIObject("LivesStepper", livesCard.transform, Vector2.zero, Vector2.zero, new Vector2(0, 24));
            livesStepper.AddComponent<CanvasGroup>();
            livesStepper.AddComponent<LayoutElement>().preferredHeight = 24 * UI_SCALE;
            var hlgLS = livesStepper.AddComponent<HorizontalLayoutGroup>();
            hlgLS.spacing = 6 * UI_SCALE;
            hlgLS.childAlignment = TextAnchor.MiddleLeft;
            hlgLS.childControlWidth = false;
            hlgLS.childControlHeight = false;
            hlgLS.childForceExpandWidth = false;
            hlgLS.childForceExpandHeight = false;

            var livesPrefix = CreateText(livesStepper.transform, "Старт:", font, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            livesPrefix.textWrappingMode = TextWrappingModes.NoWrap;
            livesPrefix.alignment = TextAlignmentOptions.MidlineLeft;
            livesPrefix.GetComponent<RectTransform>().sizeDelta = new Vector2(54 * UI_SCALE, 22 * UI_SCALE);

            var livesMinusBtn = CreateActionButton(livesStepper.transform, "-", font, sBtnCyber, 26, 22);
            var livesCountText = CreateText(livesStepper.transform, "3", font, 12, FontStyles.Bold, ColPrimaryContainer, tracking: 1);
            livesCountText.alignment = TextAlignmentOptions.Center;
            livesCountText.GetComponent<RectTransform>().sizeDelta = new Vector2(28 * UI_SCALE, 22 * UI_SCALE);
            var livesPlusBtn = CreateActionButton(livesStepper.transform, "+", font, sBtnCyber, 26, 22);

            // --- Карточка 2: Бонусы на поле ---
            var bonusesCard = CreateModeCard("BonusesCard", modesCardsRow1.transform);
            var bonusesToggle = CreateCompactToggle(bonusesCard.transform, "Бонусы на поле", font);

            var btnBonusDropdown = CreateActionButton(bonusesCard.transform, "Пул (5/5)", font, sBtnCyber, 220, 24);
            btnBonusDropdown.gameObject.AddComponent<CanvasGroup>();
            var ddLe = btnBonusDropdown.gameObject.AddComponent<LayoutElement>();
            ddLe.preferredHeight = 24 * UI_SCALE;
            ddLe.preferredWidth = 220 * UI_SCALE;
            var bonusDropdownLabel = btnBonusDropdown.GetComponentInChildren<TextMeshProUGUI>();
            if (bonusDropdownLabel != null)
            {
                bonusDropdownLabel.fontSize = 10f * UI_SCALE;
                bonusDropdownLabel.color = ColPrimaryContainer;
                bonusDropdownLabel.rectTransform.offsetMax = new Vector2(-20f * UI_SCALE, 0f);
            }
            var sChevron = Load<Sprite>("Assets/Sprites/icon_chevron_down.png");
            if (sChevron != null)
            {
                var chGo = CreateUIObject("Chevron", btnBonusDropdown.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(12, 12));
                var chRt = chGo.GetComponent<RectTransform>();
                chRt.pivot = new Vector2(1f, 0.5f);
                chRt.anchoredPosition = new Vector2(-10f * UI_SCALE, 0f);
                var chImg = chGo.AddComponent<Image>();
                chImg.sprite = sChevron;
                chImg.color = ColPrimaryContainer;
                chImg.preserveAspect = true;
                chImg.raycastTarget = false;
            }

            // Ряд 2: Режим «Спасение» + Туман войны (спринт 3)
            var modesCardsRow2 = CreateUIObject("ModesCardsRow2", modesBox.transform, Vector2.zero, Vector2.zero, new Vector2(0, 82));
            modesCardsRow2.AddComponent<LayoutElement>().preferredHeight = 82 * UI_SCALE;
            var hlgMCR2 = modesCardsRow2.AddComponent<HorizontalLayoutGroup>();
            hlgMCR2.spacing = 10 * UI_SCALE;
            hlgMCR2.childAlignment = TextAnchor.MiddleCenter;
            hlgMCR2.childControlWidth = true;
            hlgMCR2.childControlHeight = true;
            hlgMCR2.childForceExpandWidth = true;
            hlgMCR2.childForceExpandHeight = true;

            // --- Карточка 3: Режим «Спасение» ---
            var rescueCard = CreateModeCard("RescueCard", modesCardsRow2.transform);
            var rescueToggle = CreateCompactToggle(rescueCard.transform, "Режим «Спасение»", font);

            var rescueHintText = CreateText(rescueCard.transform, "Найди скрытый выход на поле", font, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            rescueHintText.gameObject.AddComponent<LayoutElement>().preferredHeight = 24 * UI_SCALE;
            rescueHintText.textWrappingMode = TextWrappingModes.NoWrap;
            rescueHintText.overflowMode = TextOverflowModes.Ellipsis;
            rescueHintText.alignment = TextAlignmentOptions.MidlineLeft;

            // --- Карточка 4: Туман войны (спринт 3) ---
            var fogCard = CreateModeCard("FogOfWarCard", modesCardsRow2.transform);
            var fogToggle = CreateCompactToggle(fogCard.transform, "Туман войны", font);

            var fogStepper = CreateUIObject("FogStepper", fogCard.transform, Vector2.zero, Vector2.zero, new Vector2(0, 24));
            fogStepper.AddComponent<CanvasGroup>();
            fogStepper.AddComponent<LayoutElement>().preferredHeight = 24 * UI_SCALE;
            var hlgFS = fogStepper.AddComponent<HorizontalLayoutGroup>();
            hlgFS.spacing = 6 * UI_SCALE;
            hlgFS.childAlignment = TextAnchor.MiddleLeft;
            hlgFS.childControlWidth = false;
            hlgFS.childControlHeight = false;
            hlgFS.childForceExpandWidth = false;
            hlgFS.childForceExpandHeight = false;

            var fogPrefix = CreateText(fogStepper.transform, "Затухание:", font, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            fogPrefix.textWrappingMode = TextWrappingModes.NoWrap;
            fogPrefix.alignment = TextAlignmentOptions.MidlineLeft;
            fogPrefix.GetComponent<RectTransform>().sizeDelta = new Vector2(82 * UI_SCALE, 22 * UI_SCALE);

            var fogMinusBtn = CreateActionButton(fogStepper.transform, "-", font, sBtnCyber, 26, 22);
            var fogSecondsText = CreateText(fogStepper.transform, "6с", font, 12, FontStyles.Bold, new Color(192f / 255f, 132f / 255f, 252f / 255f), tracking: 1);
            fogSecondsText.alignment = TextAlignmentOptions.Center;
            fogSecondsText.GetComponent<RectTransform>().sizeDelta = new Vector2(36 * UI_SCALE, 22 * UI_SCALE);
            var fogPlusBtn = CreateActionButton(fogStepper.transform, "+", font, sBtnCyber, 26, 22);

            var modeSummaryText = CreateText(modesBox.transform, "Бонусы выключены", font, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            var leMS = modeSummaryText.gameObject.AddComponent<LayoutElement>();
            leMS.preferredHeight = 16 * UI_SCALE;
            modeSummaryText.textWrappingMode = TextWrappingModes.NoWrap;
            modeSummaryText.overflowMode = TextOverflowModes.Ellipsis;
            modeSummaryText.alignment = TextAlignmentOptions.MidlineLeft;

            // ---------- Звук (во вкладке «Вид и звук») ----------
            var audioBox = CreateUIObject("AudioSettingsBox", appearanceTabContent.transform, Vector2.zero, Vector2.zero, new Vector2(0, 96));
            var leAudio = audioBox.AddComponent<LayoutElement>();
            leAudio.preferredHeight = 96 * UI_SCALE;
            audioBox.AddComponent<Image>().color = ColSurfaceLow;
            var vlgAudio = audioBox.AddComponent<VerticalLayoutGroup>();
            vlgAudio.padding = Pad(16, 16, 10, 10);
            vlgAudio.spacing = 8 * UI_SCALE;
            vlgAudio.childControlWidth = true;
            vlgAudio.childControlHeight = true;
            vlgAudio.childForceExpandHeight = false;

            var audioTitle = CreateText(audioBox.transform, "ЗВУКОВОЕ СОПРОВОЖДЕНИЕ", font, 10, FontStyles.Bold, ColOnSurfaceVariant, tracking: 5);
            audioTitle.textWrappingMode = TextWrappingModes.NoWrap;
            audioTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(300 * UI_SCALE, 16 * UI_SCALE);

            var volRow = CreateUIObject("VolRow", audioBox.transform, Vector2.zero, Vector2.zero, new Vector2(0, 24));
            var leVR = volRow.AddComponent<LayoutElement>();
            leVR.preferredHeight = 24 * UI_SCALE;
            var hlgVR = volRow.AddComponent<HorizontalLayoutGroup>();
            hlgVR.spacing = 14 * UI_SCALE;
            hlgVR.childAlignment = TextAnchor.MiddleLeft;
            hlgVR.childControlWidth = false;
            hlgVR.childControlHeight = true;
            var volLbl = CreateText(volRow.transform, "Громкость звука:", font, 11, FontStyles.Bold, ColOnSurface, tracking: 2);
            volLbl.textWrappingMode = TextWrappingModes.NoWrap;
            volLbl.GetComponent<RectTransform>().sizeDelta = new Vector2(160 * UI_SCALE, 20 * UI_SCALE);
            var slider = CreateCyberSlider("VolumeSlider", volRow.transform, new Vector2(300, 18), 0f, 1f, 0.8f);

            var togglesRow = CreateUIObject("TogglesRow", audioBox.transform, Vector2.zero, Vector2.zero, new Vector2(0, 24));
            var leTR = togglesRow.AddComponent<LayoutElement>();
            leTR.preferredHeight = 24 * UI_SCALE;
            var hlgToggles = togglesRow.AddComponent<HorizontalLayoutGroup>();
            hlgToggles.spacing = 26 * UI_SCALE;
            hlgToggles.childAlignment = TextAnchor.MiddleLeft;
            hlgToggles.childControlWidth = false;
            hlgToggles.childControlHeight = true;

            // Выключение звука управляется кнопкой динамика в верхней панели, поэтому блок звука
            // предоставляет только опцию тиканья таймера.
            var tickTgl = CreateToggle(togglesRow.transform, "Тиканье таймера", font);

            // ---------- Колонтитул ----------
            var btnRow = CreateUIObject("ButtonRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 46));
            var leBtns = btnRow.AddComponent<LayoutElement>();
            leBtns.preferredHeight = 46 * UI_SCALE;
            var hlgBtn = btnRow.AddComponent<HorizontalLayoutGroup>();
            hlgBtn.spacing = 14 * UI_SCALE;
            hlgBtn.childAlignment = TextAnchor.MiddleRight;
            hlgBtn.childControlWidth = false;
            hlgBtn.childControlHeight = false;

            var footerNote = CreateText(btnRow.transform, "Новая игра начнется с выбранными параметрами", font, 11, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            footerNote.textWrappingMode = TextWrappingModes.NoWrap;
            footerNote.GetComponent<RectTransform>().sizeDelta = new Vector2(360 * UI_SCALE, 20 * UI_SCALE);

            var btnSpacer = CreateUIObject("Spacer", btnRow.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            btnSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var btnCancel = CreateActionButton(btnRow.transform, "Отмена", font, sBtnCyber, 140, 44);
            var btnOk = CreateActionButton(btnRow.transform, "Применить", font, sBtnAccent, 160, 44);
            var okText = btnOk.GetComponentInChildren<TextMeshProUGUI>();
            if (okText != null) okText.color = ColOnPrimaryContainer;

            // ---------- Выпадающее окно выбора бонусов ----------
            var bonusBlocker = CreateUIObject("BonusDropdownBlocker", backdrop.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            bonusBlocker.AddComponent<Image>().color = new Color(0.01f, 0.02f, 0.04f, 0.55f);
            var btnBonusBlockerClose = bonusBlocker.AddComponent<Button>();
            bonusBlocker.SetActive(false);

            var bonusPopup = CreateUIObject("BonusDropdownPanel", backdrop.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(400, 390));
            var bpImg = bonusPopup.AddComponent<Image>();
            bpImg.sprite = sPanel;
            bpImg.type = Image.Type.Sliced;
            bpImg.color = Color.white;
            var vlgBp = bonusPopup.AddComponent<VerticalLayoutGroup>();
            vlgBp.padding = Pad(20, 20, 16, 16);
            vlgBp.spacing = 8 * UI_SCALE;
            vlgBp.childControlWidth = true;
            vlgBp.childControlHeight = true;
            vlgBp.childForceExpandWidth = true;
            vlgBp.childForceExpandHeight = false;

            var bpHeader = CreateUIObject("PopupHeader", bonusPopup.transform, Vector2.zero, Vector2.zero, new Vector2(0, 26));
            bpHeader.AddComponent<LayoutElement>().preferredHeight = 26 * UI_SCALE;
            var hlgBpH = bpHeader.AddComponent<HorizontalLayoutGroup>();
            hlgBpH.spacing = 8 * UI_SCALE;
            hlgBpH.childAlignment = TextAnchor.MiddleLeft;
            hlgBpH.childControlWidth = false;
            hlgBpH.childControlHeight = false;

            var bpTitle = CreateText(bpHeader.transform, "ВЫБОР БОНУСОВ", font, 12, FontStyles.Bold, ColPrimary, tracking: 3);
            bpTitle.textWrappingMode = TextWrappingModes.NoWrap;
            bpTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(180 * UI_SCALE, 20 * UI_SCALE);

            var bpSpacer = CreateUIObject("Spacer", bpHeader.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            bpSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var btnBonusAll = CreateActionButton(bpHeader.transform, "Все", font, sBtnCyber, 58, 24);
            var btnBonusNone = CreateActionButton(bpHeader.transform, "Сброс", font, sBtnCyber, 72, 24);

            var bpDiv = CreateUIObject("Divider", bonusPopup.transform, Vector2.zero, Vector2.zero, new Vector2(0, 1));
            bpDiv.AddComponent<LayoutElement>().preferredHeight = 1 * UI_SCALE;
            bpDiv.AddComponent<Image>().color = ColOutline;

            var tglExtraLife = CreateBonusPoolToggle(bonusPopup.transform, "Доп. жизнь (режим жизней)", sIconHeart, font);
            var tglShield = CreateBonusPoolToggle(bonusPopup.transform, "Щит (без жизней)", sIconShield, font);
            var tglAreaReveal = CreateBonusPoolToggle(bonusPopup.transform, "Импульс 3×3 (раскрытие)", sIconPulse, font);
            var tglMineRadar = CreateBonusPoolToggle(bonusPopup.transform, "Радар (флаг на мину)", sIconRadar, font);
            var tglScanner = CreateBonusPoolToggle(bonusPopup.transform, "Лупа (сканер клетки)", sIconLoupe, font);
            var tglExitCompass = CreateBonusPoolToggle(bonusPopup.transform, "Компас выхода (Спасение)", sIconCompass, font);
            var tglFreeHint = CreateBonusPoolToggle(bonusPopup.transform, "Бесплатная подсказка", sIconHint, font);

            var bpFooter = CreateUIObject("PopupFooter", bonusPopup.transform, Vector2.zero, Vector2.zero, new Vector2(0, 36));
            bpFooter.AddComponent<LayoutElement>().preferredHeight = 36 * UI_SCALE;
            var hlgBpF = bpFooter.AddComponent<HorizontalLayoutGroup>();
            hlgBpF.childAlignment = TextAnchor.MiddleRight;
            hlgBpF.childControlWidth = false;
            hlgBpF.childControlHeight = false;
            var btnBonusDone = CreateActionButton(bpFooter.transform, "Готово", font, sBtnAccent, 120, 32);
            var bdTxt = btnBonusDone.GetComponentInChildren<TextMeshProUGUI>();
            if (bdTxt != null) bdTxt.color = ColOnPrimaryContainer;

            bonusPopup.SetActive(false);

            var sm = modalRoot.AddComponent<SettingsModal>();
            SetPrivateField(sm, "_panel", backdrop);
            SetPrivateField(sm, "_btnBeginner", btnBeg);
            SetPrivateField(sm, "_btnIntermediate", btnInt);
            SetPrivateField(sm, "_btnExpert", btnExp);
            SetPrivateField(sm, "_btnCustom", btnCust);
            SetPrivateField(sm, "_indicatorBeginner", indBeg);
            SetPrivateField(sm, "_indicatorIntermediate", indInt);
            SetPrivateField(sm, "_indicatorExpert", indExp);
            SetPrivateField(sm, "_indicatorCustom", indCust);
            SetPrivateField(sm, "_customContainer", customCont);
            SetPrivateField(sm, "_widthInput", txtW);
            SetPrivateField(sm, "_widthMinus", btnWMinus);
            SetPrivateField(sm, "_widthPlus", btnWPlus);
            SetPrivateField(sm, "_widthSlider", sldW);
            SetPrivateField(sm, "_heightInput", txtH);
            SetPrivateField(sm, "_heightMinus", btnHMinus);
            SetPrivateField(sm, "_heightPlus", btnHPlus);
            SetPrivateField(sm, "_heightSlider", sldH);
            SetPrivateField(sm, "_minesInput", txtM);
            SetPrivateField(sm, "_minesMinus", btnMMinus);
            SetPrivateField(sm, "_minesPlus", btnMPlus);
            SetPrivateField(sm, "_minesSlider", sldM);
            SetPrivateField(sm, "_minesRangeText", minesRangeText);
            SetPrivateField(sm, "_densityText", densityText);
            SetPrivateField(sm, "_densityStatusBadge", densityBadge);
            SetPrivateField(sm, "_totalCellsText", totalCellsText);
            SetPrivateField(sm, "_volumeSlider", slider);
            SetPrivateField(sm, "_timerTickToggle", tickTgl);
            SetPrivateField(sm, "_livesToggle", livesToggle);
            SetPrivateField(sm, "_livesStepperContainer", livesStepper);
            SetPrivateField(sm, "_livesMinusBtn", livesMinusBtn);
            SetPrivateField(sm, "_livesPlusBtn", livesPlusBtn);
            SetPrivateField(sm, "_livesCountText", livesCountText);
            SetPrivateField(sm, "_bonusesToggle", bonusesToggle);
            SetPrivateField(sm, "_btnBonusDropdown", btnBonusDropdown);
            SetPrivateField(sm, "_bonusDropdownLabel", bonusDropdownLabel);
            SetPrivateField(sm, "_rescueToggle", rescueToggle);
            SetPrivateField(sm, "_rescueHintText", rescueHintText);
            SetPrivateField(sm, "_fogToggle", fogToggle);
            SetPrivateField(sm, "_fogStepperContainer", fogStepper);
            SetPrivateField(sm, "_fogMinusBtn", fogMinusBtn);
            SetPrivateField(sm, "_fogPlusBtn", fogPlusBtn);
            SetPrivateField(sm, "_fogSecondsText", fogSecondsText);
            SetPrivateField(sm, "_modeSummaryText", modeSummaryText);
            SetPrivateField(sm, "_bonusDropdownBlocker", bonusBlocker);
            SetPrivateField(sm, "_bonusDropdownPanel", bonusPopup);
            SetPrivateField(sm, "_btnBonusBlockerClose", btnBonusBlockerClose);
            SetPrivateField(sm, "_btnBonusSelectAll", btnBonusAll);
            SetPrivateField(sm, "_btnBonusClearAll", btnBonusNone);
            SetPrivateField(sm, "_btnBonusDropdownDone", btnBonusDone);
            SetPrivateField(sm, "_bonusExtraLifeToggle", tglExtraLife);
            SetPrivateField(sm, "_bonusShieldToggle", tglShield);
            SetPrivateField(sm, "_bonusAreaRevealToggle", tglAreaReveal);
            SetPrivateField(sm, "_bonusMineRadarToggle", tglMineRadar);
            SetPrivateField(sm, "_bonusScannerToggle", tglScanner);
            SetPrivateField(sm, "_bonusExitCompassToggle", tglExitCompass);
            SetPrivateField(sm, "_bonusFreeHintToggle", tglFreeHint);
            modesTabContent.SetActive(false);
            appearanceTabContent.SetActive(false);

            SetPrivateField(sm, "_tabBoardBtn", tabBoardBtn);
            SetPrivateField(sm, "_tabModesBtn", tabModesBtn);
            SetPrivateField(sm, "_tabAppearanceBtn", tabAppearBtn);
            SetPrivateField(sm, "_tabBoardBg", tabBoardBg);
            SetPrivateField(sm, "_tabModesBg", tabModesBg);
            SetPrivateField(sm, "_tabAppearanceBg", tabAppearBg);
            SetPrivateField(sm, "_tabBoardLabel", tabBoardLbl);
            SetPrivateField(sm, "_tabModesLabel", tabModesLbl);
            SetPrivateField(sm, "_tabAppearanceLabel", tabAppearLbl);
            SetPrivateField(sm, "_boardTabContent", boardTabContent);
            SetPrivateField(sm, "_modesTabContent", modesTabContent);
            SetPrivateField(sm, "_appearanceTabContent", appearanceTabContent);

            SetPrivateField(sm, "_btnThemeCyber", btnThemeCyber);
            SetPrivateField(sm, "_btnThemeClassic", btnThemeClassic);
            SetPrivateField(sm, "_btnThemeChristmas", btnThemeChristmas);
            SetPrivateField(sm, "_btnThemeGlass", btnThemeGlass);
            SetPrivateField(sm, "_indicatorThemeCyber", indThemeCyber);
            SetPrivateField(sm, "_indicatorThemeClassic", indThemeClassic);
            SetPrivateField(sm, "_indicatorThemeChristmas", indThemeChristmas);
            SetPrivateField(sm, "_indicatorThemeGlass", indThemeGlass);
            SetPrivateField(sm, "_okButton", btnOk);
            SetPrivateField(sm, "_cancelButton", btnCancel);
            SetPrivateField(sm, "_closeButton", btnClose);
            SetPrivateField(sm, "_headerCloseButton", btnClose);
            sm.ActiveCardSprite = sCardActive;
            sm.NormalCardSprite = sBtnCyber;
            backdrop.SetActive(false);
            return sm;
        }

        private static LeaderboardsModal BuildLeaderboardsModal(Transform parent, TMP_FontAsset font, Sprite sPanel, Sprite sBtnCyber, Sprite sBtnAccent, Sprite sIconBarChart, Sprite sIconClose, Sprite sReplaySprite, Sprite sDotSprite, Sprite sTabActive, Sprite sTabInactive)
        {
            var modalRoot = CreateUIObject("LeaderboardsModalRoot", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var backdrop = CreateModalBackdrop("Backdrop", modalRoot.transform, new Color(0.02f, 0.03f, 0.05f, 0.86f));
            var panel = CreateUIObject("Panel", backdrop.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(900, 620));
            var pImg = panel.AddComponent<Image>();
            pImg.sprite = sPanel;
            pImg.type = Image.Type.Sliced;

            var vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(26, 26, 20, 20);
            vlg.spacing = 10 * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // ---------- Заголовок ----------
            var headerRow = CreateUIObject("ModalHeader", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 54));
            var leHeader = headerRow.AddComponent<LayoutElement>();
            leHeader.preferredHeight = 54 * UI_SCALE;
            var hlgHeader = headerRow.AddComponent<HorizontalLayoutGroup>();
            hlgHeader.spacing = 14 * UI_SCALE;
            hlgHeader.childAlignment = TextAnchor.MiddleLeft;
            hlgHeader.childControlWidth = false;
            hlgHeader.childControlHeight = false;

            var iconBox = CreateUIObject("IconBox", headerRow.transform, Vector2.zero, Vector2.zero, new Vector2(42, 42));
            iconBox.AddComponent<Image>().color = new Color(0f, 0.95f, 1f, 0.14f);
            if (sIconBarChart != null)
            {
                var bcGo = CreateUIObject("Icon", iconBox.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22, 22));
                var bcImg = bcGo.AddComponent<Image>();
                bcImg.sprite = sIconBarChart;
                bcImg.color = ColPrimaryContainer;
                bcImg.raycastTarget = false;
            }

            var headerTextCol = CreateUIObject("Titles", headerRow.transform, Vector2.zero, Vector2.zero, new Vector2(560, 46));
            var vlgTitles = headerTextCol.AddComponent<VerticalLayoutGroup>();
            vlgTitles.spacing = 2 * UI_SCALE;
            vlgTitles.childAlignment = TextAnchor.MiddleLeft;
            vlgTitles.childControlWidth = false;
            vlgTitles.childControlHeight = false;

            var titleRow = CreateUIObject("TitleRow", headerTextCol.transform, Vector2.zero, Vector2.zero, new Vector2(560, 26));
            var hlgTitleRow = titleRow.AddComponent<HorizontalLayoutGroup>();
            hlgTitleRow.spacing = 10 * UI_SCALE;
            hlgTitleRow.childAlignment = TextAnchor.MiddleLeft;
            hlgTitleRow.childControlWidth = false;
            hlgTitleRow.childControlHeight = false;

            var title = CreateText(titleRow.transform, "Таблица рекордов", font, 18, FontStyles.Bold, ColPrimary, tracking: 2);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(260 * UI_SCALE, 26 * UI_SCALE);

            var syncBadgeGo = CreateUIObject("SyncBadge", titleRow.transform, Vector2.zero, Vector2.zero, new Vector2(120, 22));
            if (sTabActive != null)
            {
                var syncImg = syncBadgeGo.AddComponent<Image>();
                syncImg.sprite = sTabActive;
                syncImg.type = Image.Type.Sliced;
            }
            else
            {
                syncBadgeGo.AddComponent<Image>().color = new Color(0f, 0.95f, 1f, 0.16f);
            }
            var syncBadge = CreateText(syncBadgeGo.transform, "GLOBAL_SYNC", font, 9, FontStyles.Bold, ColPrimaryContainer, tracking: 4);
            syncBadge.alignment = TextAlignmentOptions.Center;
            var sRt = syncBadge.GetComponent<RectTransform>();
            sRt.anchorMin = Vector2.zero; sRt.anchorMax = Vector2.one; sRt.offsetMin = Vector2.zero; sRt.offsetMax = Vector2.zero;

            var subtitle = CreateText(headerTextCol.transform, "Локальные и глобальные результаты очистки секторов", font, 11, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            subtitle.textWrappingMode = TextWrappingModes.NoWrap;
            subtitle.GetComponent<RectTransform>().sizeDelta = new Vector2(560 * UI_SCALE, 20 * UI_SCALE);

            var headerSpacer = CreateUIObject("Spacer", headerRow.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            headerSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var btnClose = CreateIconButton("BtnClose", headerRow.transform, sIconClose, out _).GetComponent<Button>();

            var divider = CreateUIObject("Divider", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 1));
            var leDiv = divider.AddComponent<LayoutElement>();
            leDiv.preferredHeight = 1 * UI_SCALE;
            divider.AddComponent<Image>().color = ColOutline;

            // ---------- Вкладки ----------
            var tabsRow = CreateUIObject("TabsRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 40));
            var leTabs = tabsRow.AddComponent<LayoutElement>();
            leTabs.preferredHeight = 40 * UI_SCALE;
            tabsRow.AddComponent<Image>().color = ColSurfaceLow;
            var hlgTabs = tabsRow.AddComponent<HorizontalLayoutGroup>();
            hlgTabs.padding = Pad(8, 8, 5, 5);
            hlgTabs.spacing = 6 * UI_SCALE;
            hlgTabs.childAlignment = TextAnchor.MiddleLeft;
            hlgTabs.childControlWidth = false;
            hlgTabs.childControlHeight = false;

            var tBeg = CreateNavTab(tabsRow.transform, "Новичок (9×9)", font, sTabInactive, sTabActive, out var bgBeg, isPrimary: true, width: 150);
            var tInt = CreateNavTab(tabsRow.transform, "Любитель (16×16)", font, sTabInactive, sTabActive, out var bgInt, width: 170);
            var tExp = CreateNavTab(tabsRow.transform, "Профессионал (30×16)", font, sTabInactive, sTabActive, out var bgExp, width: 200);
            // Свои игры не учитываются в реестре рекордов (FR-026), поэтому вкладки «Особый» нет.

            // ---------- Заголовок таблицы ----------
            var headerTable = CreateUIObject("TableHeader", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 30));
            var leHdr = headerTable.AddComponent<LayoutElement>();
            leHdr.preferredHeight = 30 * UI_SCALE;
            headerTable.AddComponent<Image>().color = ColSurface;
            var hlgHdr = headerTable.AddComponent<HorizontalLayoutGroup>();
            hlgHdr.padding = Pad(22, 22, 0, 0);
            hlgHdr.spacing = 10 * UI_SCALE;
            hlgHdr.childAlignment = TextAnchor.MiddleLeft;
            hlgHdr.childControlWidth = false;
            hlgHdr.childControlHeight = true;

            CreateLabel(headerTable.transform, "РАНГ", 34, ColOnSurfaceVariant, font).alignment = TextAlignmentOptions.MidlineLeft;
            CreateLabel(headerTable.transform, "ИГРОК", 381, ColOnSurfaceVariant, font).alignment = TextAlignmentOptions.MidlineLeft;
            CreateLabel(headerTable.transform, "ВРЕМЯ", 100, ColOnSurfaceVariant, font).alignment = TextAlignmentOptions.MidlineRight;
            CreateLabel(headerTable.transform, "ТОЧНОСТЬ", 104, ColOnSurfaceVariant, font).alignment = TextAlignmentOptions.MidlineLeft;
            CreateLabel(headerTable.transform, "ДАТА", 130, ColOnSurfaceVariant, font).alignment = TextAlignmentOptions.MidlineLeft;

            // ---------- Строки ----------
            var rowsCont = CreateUIObject("RowsContainer", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 240));
            var leRows = rowsCont.AddComponent<LayoutElement>();
            leRows.preferredHeight = 240 * UI_SCALE;
            leRows.flexibleHeight = 1;
            var vlgRows = rowsCont.AddComponent<VerticalLayoutGroup>();
            vlgRows.spacing = 4 * UI_SCALE;
            vlgRows.childControlWidth = true;
            vlgRows.childControlHeight = true;
            vlgRows.childForceExpandHeight = false;

            // ---------- Баннер лучшего результата ----------
            var bestBanner = CreateUIObject("BestBanner", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 46));
            var leBest = bestBanner.AddComponent<LayoutElement>();
            leBest.preferredHeight = 46 * UI_SCALE;
            bestBanner.AddComponent<Image>().color = ColSurfaceLowest;
            var hlgBest = bestBanner.AddComponent<HorizontalLayoutGroup>();
            hlgBest.padding = Pad(14, 14, 0, 0);
            hlgBest.spacing = 10 * UI_SCALE;
            hlgBest.childAlignment = TextAnchor.MiddleLeft;
            hlgBest.childControlWidth = false;
            hlgBest.childControlHeight = true;

            var bestTxt = CreateText(bestBanner.transform, "ВАШ ЛУЧШИЙ РЕЗУЛЬТАТ: 028.5s [РАНГ #1 — CYBER_VIPER]", font, 11, FontStyles.Bold, ColPrimaryContainer, tracking: 2);
            bestTxt.textWrappingMode = TextWrappingModes.NoWrap;
            bestTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(520 * UI_SCALE, 24 * UI_SCALE);

            var bestSpacer = CreateUIObject("Spacer", bestBanner.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            bestSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var bestStat = CreateText(bestBanner.transform, "Точность: 98.4%", font, 11, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            bestStat.textWrappingMode = TextWrappingModes.NoWrap;
            bestStat.alignment = TextAlignmentOptions.MidlineRight;
            bestStat.GetComponent<RectTransform>().sizeDelta = new Vector2(280 * UI_SCALE, 24 * UI_SCALE);

            // ---------- Кнопки колонтитула ----------
            var btnRow = CreateUIObject("ButtonRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 44));
            var leBtns = btnRow.AddComponent<LayoutElement>();
            leBtns.preferredHeight = 44 * UI_SCALE;
            var hlgBtn = btnRow.AddComponent<HorizontalLayoutGroup>();
            hlgBtn.spacing = 14 * UI_SCALE;
            hlgBtn.childAlignment = TextAnchor.MiddleRight;
            hlgBtn.childControlWidth = false;
            hlgBtn.childControlHeight = false;

            var btnReset = CreateActionButton(btnRow.transform, "Сбросить рекорды", font, sBtnCyber, 180, 42);
            var btnClose2 = CreateActionButton(btnRow.transform, "Закрыть", font, sBtnAccent, 150, 42);
            var closeText = btnClose2.GetComponentInChildren<TextMeshProUGUI>();
            if (closeText != null) closeText.color = ColOnPrimaryContainer;

            var lm = modalRoot.AddComponent<LeaderboardsModal>();
            SetPrivateField(lm, "_panel", backdrop);
            SetPrivateField(lm, "_tabBeginner", tBeg);
            SetPrivateField(lm, "_tabIntermediate", tInt);
            SetPrivateField(lm, "_tabExpert", tExp);
            SetPrivateField(lm, "_tabBeginnerBg", bgBeg);
            SetPrivateField(lm, "_tabIntermediateBg", bgInt);
            SetPrivateField(lm, "_tabExpertBg", bgExp);
            SetPrivateField(lm, "_rowsContainer", rowsCont.transform);
            SetPrivateField(lm, "_bestResultText", bestTxt);
            SetPrivateField(lm, "_bestStatsText", bestStat);
            SetPrivateField(lm, "_resetScoresButton", btnReset);
            SetPrivateField(lm, "_closeButton", btnClose2);
            SetPrivateField(lm, "_headerCloseButton", btnClose);
            SetPrivateField(lm, "_fontAsset", font);
            SetPrivateField(lm, "_rowHeight", 42f);
            SetPrivateField(lm, "_avatarSprite", sDotSprite);
            SetPrivateField(lm, "_replaySprite", sReplaySprite);
            SetPrivateField(lm, "_playSprite", Load<Sprite>("Assets/Sprites/icon_play.png"));
            lm.ActiveTabSprite = sTabActive;
            lm.InactiveTabSprite = sTabInactive;
            backdrop.SetActive(false);
            return lm;
        }

        private static HelpAboutModal BuildHelpModal(Transform parent, TMP_FontAsset font, TMP_FontAsset fontSans, Sprite sPanel, Sprite sBtnCyber, Sprite sBtnDanger, Sprite sIconRules, Sprite sIconClose, Sprite sSlotMini, Sprite sTabActive)
        {
            var modalRoot = CreateUIObject("HelpAboutModalRoot", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var backdrop = CreateModalBackdrop("Backdrop", modalRoot.transform, new Color(0.02f, 0.03f, 0.05f, 0.86f));
            var panel = CreateUIObject("Panel", backdrop.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(720, 600));
            var pImg = panel.AddComponent<Image>();
            pImg.sprite = sPanel;
            pImg.type = Image.Type.Sliced;

            var vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(26, 26, 20, 20);
            vlg.spacing = 10 * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var headerRow = CreateUIObject("ModalHeader", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 54));
            var leHeader = headerRow.AddComponent<LayoutElement>();
            leHeader.preferredHeight = 54 * UI_SCALE;
            var hlgHeader = headerRow.AddComponent<HorizontalLayoutGroup>();
            hlgHeader.spacing = 14 * UI_SCALE;
            hlgHeader.childAlignment = TextAnchor.MiddleLeft;
            hlgHeader.childControlWidth = false;
            hlgHeader.childControlHeight = false;

            var iconBox = CreateUIObject("IconBox", headerRow.transform, Vector2.zero, Vector2.zero, new Vector2(42, 42));
            iconBox.AddComponent<Image>().color = new Color(0f, 0.95f, 1f, 0.14f);
            if (sIconRules != null)
            {
                var rlGo = CreateUIObject("Icon", iconBox.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22, 22));
                var rlImg = rlGo.AddComponent<Image>();
                rlImg.sprite = sIconRules;
                rlImg.color = ColPrimaryContainer;
                rlImg.raycastTarget = false;
            }

            var title = CreateText(headerRow.transform, "Правила игры", font, 18, FontStyles.Bold, ColPrimary, tracking: 2);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(420 * UI_SCALE, 26 * UI_SCALE);

            var headerSpacer = CreateUIObject("Spacer", headerRow.transform, Vector2.zero, Vector2.zero, Vector2.zero);
            headerSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var btnClose = CreateIconButton("BtnClose", headerRow.transform, sIconClose, out _).GetComponent<Button>();

            var divider = CreateUIObject("Divider", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 1));
            var leDiv = divider.AddComponent<LayoutElement>();
            leDiv.preferredHeight = 1 * UI_SCALE;
            divider.AddComponent<Image>().color = ColOutline;

            var tabsRow = CreateUIObject("TabsRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 38));
            var leTabs = tabsRow.AddComponent<LayoutElement>();
            leTabs.preferredHeight = 38 * UI_SCALE;
            var hlgTabs = tabsRow.AddComponent<HorizontalLayoutGroup>();
            hlgTabs.spacing = 8 * UI_SCALE;
            hlgTabs.childAlignment = TextAnchor.MiddleLeft;
            hlgTabs.childControlWidth = false;
            hlgTabs.childControlHeight = false;

            var tabRules = CreateNavTab(tabsRow.transform, "Правила игры", font, sBtnCyber, sTabActive, out var bgRules, isPrimary: true, width: 150);
            var tabAbout = CreateNavTab(tabsRow.transform, "О программе", font, sBtnCyber, sTabActive, out var bgAbout, width: 150);

            var rulesCont = CreateUIObject("RulesContainer", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 380));
            var leRules = rulesCont.AddComponent<LayoutElement>();
            leRules.preferredHeight = 380 * UI_SCALE;
            leRules.flexibleHeight = 1;
            var vlgRules = rulesCont.AddComponent<VerticalLayoutGroup>();
            vlgRules.padding = Pad(18, 18, 12, 12);
            vlgRules.spacing = 6 * UI_SCALE;
            vlgRules.childControlWidth = true;
            vlgRules.childControlHeight = false;
            rulesCont.AddComponent<Image>().color = ColSurfaceLowest;

            CreateBullet(rulesCont.transform, "[ЛКМ] Открытие ячейки: первый клик всегда безопасен (зона 3×3).", font);
            CreateBullet(rulesCont.transform, "[ПКМ] Установка / снятие флажка: защищает ячейку от подрыва.", font);
            CreateBullet(rulesCont.transform, "[СКМ / ЛКМ+ПКМ] Аккорд: быстрое раскрытие соседей вокруг числа.", font);
            CreateBullet(rulesCont.transform, "[H] Подсказка безопасной клетки (штраф +5 с).", font);
            CreateBullet(rulesCont.transform, "[Q] Лупа / сканер: проверка закрытой клетки (если есть заряд).", font);
            CreateBullet(rulesCont.transform, "[Esc / «Пауза»] Пауза таймера и остановка тумана войны.", font);
            CreateBullet(rulesCont.transform, "[Пробел / F2 / смайлик] Быстрый рестарт. [F11] Полный экран.", font);
            CreateBullet(rulesCont.transform, "Модификаторы (в «Параметрах»):", font, ColPrimaryContainer);
            CreateBullet(rulesCont.transform, "• Жизни (2–5), Бонусы (до 7 типов) и «Спасение» (поиск выхода).", font);
            CreateBullet(rulesCont.transform, "• Туман войны: цифры бледнеют за 3–15 с — запоминайте их!", font);
            CreateBullet(rulesCont.transform, "Цель: открыть все безопасные клетки (мод. — без рекорда).", font, ColPrimaryContainer);

            var aboutCont = CreateUIObject("AboutContainer", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 380));
            var leAbout = aboutCont.AddComponent<LayoutElement>();
            leAbout.preferredHeight = 380 * UI_SCALE;
            leAbout.flexibleHeight = 1;
            var vlgAbout = aboutCont.AddComponent<VerticalLayoutGroup>();
            vlgAbout.padding = Pad(18, 18, 14, 14);
            vlgAbout.spacing = 6 * UI_SCALE;
            vlgAbout.childControlWidth = true;
            vlgAbout.childControlHeight = false;
            aboutCont.AddComponent<Image>().color = ColSurfaceLowest;

            CreateBullet(aboutCont.transform, "Учебный проект по дисциплине «Технологии разработки программно-информационных систем»", font, ColOnSurfaceVariant);
            CreateBullet(aboutCont.transform, "Волгоградский государственный технический университет (ВолгГТУ), 2026 г.", font, ColOnSurfaceVariant);
            CreateBullet(aboutCont.transform, "Преподаватель: Рак Д.В.", font, ColOnSurface);
            CreateBullet(aboutCont.transform, "Команда разработчиков (гр. ПрИн-366):", font, ColPrimaryContainer);
            CreateBullet(aboutCont.transform, "• Тюрин С.С. — Тимлид / Архитектор", font, ColOnSurface);
            CreateBullet(aboutCont.transform, "• Игнатов М.Р. — Frontend-разработчик (Cyberpunk HUD UI)", font, ColOnSurface);
            CreateBullet(aboutCont.transform, "• Сапунков А.Р. — Backend-разработчик (Core / игровая логика)", font, ColOnSurface);
            aboutCont.SetActive(false);

            var btnRow = CreateUIObject("ButtonRow", panel.transform, Vector2.zero, Vector2.zero, new Vector2(0, 44));
            var leBtns = btnRow.AddComponent<LayoutElement>();
            leBtns.preferredHeight = 44 * UI_SCALE;
            var hlgBtn = btnRow.AddComponent<HorizontalLayoutGroup>();
            hlgBtn.spacing = 14 * UI_SCALE;
            hlgBtn.childAlignment = TextAnchor.MiddleRight;
            hlgBtn.childControlWidth = false;
            hlgBtn.childControlHeight = false;

            var btnExit = CreateActionButton(btnRow.transform, "Выход из приложения", font, sBtnDanger, 190, 42);
            var btnClose2 = CreateActionButton(btnRow.transform, "Закрыть", font, sBtnCyber, 150, 42);

            var hm = modalRoot.AddComponent<HelpAboutModal>();
            SetPrivateField(hm, "_panel", backdrop);
            SetPrivateField(hm, "_rulesContainer", rulesCont);
            SetPrivateField(hm, "_aboutContainer", aboutCont);
            SetPrivateField(hm, "_titleText", title);
            SetPrivateField(hm, "_tabRulesButton", tabRules);
            SetPrivateField(hm, "_tabAboutButton", tabAbout);
            SetPrivateField(hm, "_tabRulesBg", bgRules);
            SetPrivateField(hm, "_tabAboutBg", bgAbout);
            SetPrivateField(hm, "_closeButton", btnClose2);
            SetPrivateField(hm, "_headerCloseButton", btnClose);
            SetPrivateField(hm, "_exitButton", btnExit);
            backdrop.SetActive(false);
            return hm;
        }

        // ==================================================================
        // ХЕЛПЕРЫ ФАБРИКИ UI
        // ==================================================================
        private static T Load<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) Debug.LogWarning($"[CyberMinesweeperSceneBuilder] Missing asset: {path}");
            return asset;
        }

        /// <summary>
        /// Проверяет, что процедурно сгенерированные спрайты обвязки HUD импортированы как
        /// 9-slice спрайты с подходящими границами.
        /// </summary>
        private static void EnsureSpriteBorders()
        {
            var borders = new Dictionary<string, Vector4>
            {
                { "Assets/Sprites/tab_active.png", new Vector4(16, 16, 16, 16) },
                { "Assets/Sprites/card_active.png", new Vector4(16, 16, 16, 16) },
                { "Assets/Sprites/slot_counter.png", new Vector4(16, 16, 16, 16) },
                { "Assets/Sprites/slot_inset.png", new Vector4(20, 20, 20, 20) },
                { "Assets/Sprites/slot_mini.png", new Vector4(14, 14, 14, 14) },
                { "Assets/Sprites/panel_deck.png", new Vector4(28, 28, 28, 28) },
                { "Assets/Sprites/panel_modal.png", new Vector4(24, 24, 24, 24) },
            };

            foreach (var dir in new[] { "Assets/Sprites/Themes/Classic", "Assets/Sprites/Themes/Christmas", "Assets/Sprites/Themes/LiquidGlass" })
            {
                borders[$"{dir}/panel_deck.png"] = new Vector4(28, 28, 28, 28);
                borders[$"{dir}/panel_modal.png"] = new Vector4(24, 24, 24, 24);
                borders[$"{dir}/panel_danger.png"] = new Vector4(24, 24, 24, 24);
                borders[$"{dir}/button_normal.png"] = new Vector4(16, 16, 16, 16);
                borders[$"{dir}/button_accent.png"] = new Vector4(16, 16, 16, 16);
                borders[$"{dir}/button_danger.png"] = new Vector4(16, 16, 16, 16);
                borders[$"{dir}/tab_active.png"] = new Vector4(16, 16, 16, 16);
                borders[$"{dir}/card_active.png"] = new Vector4(16, 16, 16, 16);
                borders[$"{dir}/slot_counter.png"] = new Vector4(16, 16, 16, 16);
                borders[$"{dir}/slot_inset.png"] = new Vector4(20, 20, 20, 20);
                borders[$"{dir}/slot_mini.png"] = new Vector4(14, 14, 14, 14);
            }

            foreach (var kv in borders)
            {
                var importer = AssetImporter.GetAtPath(kv.Key) as TextureImporter;
                if (importer == null) continue;

                var b = kv.Value;
                if (importer.spriteBorder == b) continue;

                importer.spriteBorder = b;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }

        /// <summary>Хелпер масштабированного отступа - каждый RectOffset в этом файле является отступом HUD.</summary>
        private static RectOffset Pad(int left, int right, int top, int bottom)
        {
            return new RectOffset(
                Mathf.RoundToInt(left * UI_SCALE),
                Mathf.RoundToInt(right * UI_SCALE),
                Mathf.RoundToInt(top * UI_SCALE),
                Mathf.RoundToInt(bottom * UI_SCALE));
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }

        private static GameObject CreateModalBackdrop(string name, Transform parent, Color color)
        {
            var backdrop = CreateUIObject(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var img = backdrop.AddComponent<Image>();
            img.color = color;
            return backdrop;
        }

        private static GameObject CreateUIObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.sizeDelta = size * UI_SCALE;
            return go;
        }

        private static GameObject CreateUIObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return go;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string text, TMP_FontAsset font, float size, FontStyles style, Color color, float tracking = 0f)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size * UI_SCALE;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.raycastTarget = false;
            tmp.characterSpacing = tracking;
            tmp.rectTransform.sizeDelta = Vector2.zero;
            return tmp;
        }

        private static TextMeshProUGUI CreateLabel(Transform parent, string text, float width, Color color, TMP_FontAsset font)
        {
            var tmp = CreateText(parent, text, font, 10, FontStyles.Bold, color, tracking: 4);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(width * UI_SCALE, 24 * UI_SCALE);
            var le = tmp.gameObject.AddComponent<LayoutElement>();
            le.minWidth = width * UI_SCALE;
            le.preferredWidth = width * UI_SCALE;
            return tmp;
        }

        private static TextMeshProUGUI CreateSectionLabel(Transform parent, string text, TMP_FontAsset font)
        {
            var tmp = CreateText(parent, text, font, 10, FontStyles.Bold, ColOnSurfaceVariant, tracking: 6);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(400 * UI_SCALE, 16 * UI_SCALE);
            var le = tmp.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 16 * UI_SCALE;
            return tmp;
        }

        private static TextMeshProUGUI CreateBullet(Transform parent, string text, TMP_FontAsset font, Color? color = null)
        {
            var tmp = CreateText(parent, text, font, 12, FontStyles.Normal, color ?? ColOnSurface, tracking: 1);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.rectTransform.sizeDelta = new Vector2(620 * UI_SCALE, 20 * UI_SCALE);
            var le = tmp.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 20 * UI_SCALE;
            return tmp;
        }

        private static void AddCornerBracket(Transform parent, Vector2 anchor, Vector2 offset, Color color)
        {
            var corner = CreateUIObject("CornerBracket", parent, anchor, anchor, new Vector2(14, 14));
            corner.GetComponent<RectTransform>().anchoredPosition = offset;
            var le = corner.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            var hLine = CreateUIObject("H", corner.transform, new Vector2(anchor.x, anchor.y), new Vector2(anchor.x, anchor.y), new Vector2(14, 2));
            hLine.GetComponent<RectTransform>().anchoredPosition = new Vector2((anchor.x == 0 ? 7f : -7f) * UI_SCALE, (anchor.y == 0 ? 1f : -1f) * UI_SCALE);
            hLine.AddComponent<Image>().color = color;
            var vLine = CreateUIObject("V", corner.transform, new Vector2(anchor.x, anchor.y), new Vector2(anchor.x, anchor.y), new Vector2(2, 14));
            vLine.GetComponent<RectTransform>().anchoredPosition = new Vector2((anchor.x == 0 ? 1f : -1f) * UI_SCALE, (anchor.y == 0 ? 7f : -7f) * UI_SCALE);
            vLine.AddComponent<Image>().color = color;
        }

        private static GameObject CreatePulseDot(Transform parent, Color color, float size = 6f, Sprite dotSprite = null)
        {
            var dot = CreateUIObject("PulseDot", parent, Vector2.zero, Vector2.zero, new Vector2(size, size));
            var img = dot.AddComponent<Image>();
            img.sprite = dotSprite;
            img.color = color;
            var le = dot.AddComponent<LayoutElement>();
            le.minWidth = size * UI_SCALE;
            le.preferredWidth = size * UI_SCALE;
            le.minHeight = size * UI_SCALE;
            le.preferredHeight = size * UI_SCALE;
            dot.AddComponent<CyberPulseDot>();
            return dot;
        }

        private static Button CreateNavTab(Transform parent, string text, TMP_FontAsset font, Sprite inactiveSprite, Sprite activeSprite, out Image bgImage, bool isPrimary = false, float width = 0f)
        {
            if (width <= 0f) width = isPrimary ? 78f : 96f;
            var go = CreateUIObject("Tab_" + text, parent, Vector2.zero, Vector2.zero, new Vector2(width, 30));
            bgImage = go.AddComponent<Image>();
            if (isPrimary && activeSprite != null)
            {
                bgImage.sprite = activeSprite;
                bgImage.type = Image.Type.Sliced;
                bgImage.color = Color.white;
            }
            else if (inactiveSprite != null)
            {
                bgImage.sprite = inactiveSprite;
                bgImage.type = Image.Type.Sliced;
                bgImage.color = new Color(1f, 1f, 1f, 0f);
            }
            else
            {
                bgImage.color = isPrimary ? new Color(0f, 242f / 255f, 254f / 255f, 0.16f) : new Color(1f, 1f, 1f, 0f);
            }

            var btn = go.AddComponent<Button>();
            var txt = CreateText(go.transform, text, font, 11, FontStyles.Bold, isPrimary ? ColPrimary : ColOnSurfaceVariant, tracking: 3);
            txt.alignment = TextAlignmentOptions.Center;
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            var rt = txt.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return btn;
        }

        private static GameObject CreateIconButton(string name, Transform parent, Sprite icon, out Image iconImg, float size = 34f, float iconSize = 16f)
        {
            var go = CreateUIObject(name, parent, Vector2.zero, Vector2.zero, new Vector2(size, size));
            var img = go.AddComponent<Image>();
            img.color = ColSurfaceLow;
            var btn = go.AddComponent<Button>();

            var iconGo = CreateUIObject("Icon", go.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(iconSize, iconSize));
            iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = icon;
            iconImg.color = ColOnSurfaceVariant;
            iconImg.raycastTarget = false;
            return go;
        }

        private static GameObject CreateActionButtonWithIcon(string name, Transform parent, string label, Sprite icon, float textWidth, TMP_FontAsset font, Sprite btnSprite, out TextMeshProUGUI outText, out Image outIcon)
        {
            float totalWidth = 16f + 8f + textWidth + 16f;
            var go = CreateUIObject(name, parent, Vector2.zero, Vector2.zero, new Vector2(totalWidth, 36));
            var img = go.AddComponent<Image>();
            if (btnSprite != null)
            {
                img.sprite = btnSprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }
            else
            {
                img.color = ColSurfaceLow;
            }
            go.AddComponent<Button>();

            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = Pad(10, 10, 0, 0);
            hlg.spacing = 8 * UI_SCALE;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            if (icon != null)
            {
                var iconGo = CreateUIObject("Icon", go.transform, Vector2.zero, Vector2.zero, new Vector2(16, 16));
                outIcon = iconGo.AddComponent<Image>();
                outIcon.sprite = icon;
                outIcon.color = ColPrimaryContainer;
                outIcon.raycastTarget = false;
            }
            else
            {
                outIcon = null;
            }

            outText = CreateText(go.transform, label, font, 11, FontStyles.Bold, ColPrimary, tracking: 3);
            outText.textWrappingMode = TextWrappingModes.NoWrap;
            outText.alignment = TextAlignmentOptions.MidlineLeft;
            outText.GetComponent<RectTransform>().sizeDelta = new Vector2(textWidth * UI_SCALE, 22 * UI_SCALE);

            return go;
        }

        private static GameObject CreateActionButtonWithIcon(string name, Transform parent, string label, Sprite icon, float textWidth, TMP_FontAsset font, Sprite btnSprite)
        {
            return CreateActionButtonWithIcon(name, parent, label, icon, textWidth, font, btnSprite, out _, out _);
        }

        private static Button CreateActionButton(Transform parent, string text, TMP_FontAsset font, Sprite sprite, float width, float height)
        {
            var go = CreateUIObject("Btn_" + text, parent, Vector2.zero, Vector2.zero, new Vector2(width, height));
            var img = go.AddComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }
            else
            {
                img.color = new Color(1f, 1f, 1f, 0f);
            }
            var btn = go.AddComponent<Button>();

            var txt = CreateText(go.transform, text, font, 11, FontStyles.Bold, ColPrimary, tracking: 3);
            txt.alignment = TextAlignmentOptions.Center;
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            var rt = txt.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return btn;
        }

        private static Button CreatePresetCard(Transform parent, string tag, string title, string subtitle, TMP_FontAsset font, Sprite sBtn, out Image indicator)
        {
            var card = CreateUIObject("Card_" + title, parent, Vector2.zero, Vector2.zero, new Vector2(158, 74));
            var leCard = card.AddComponent<LayoutElement>();
            leCard.minWidth = 140 * UI_SCALE;
            leCard.preferredWidth = 158 * UI_SCALE;
            leCard.preferredHeight = 74 * UI_SCALE;
            leCard.flexibleWidth = 1f;

            var img = card.AddComponent<Image>();
            img.sprite = sBtn;
            img.type = Image.Type.Sliced;
            var btn = card.AddComponent<Button>();

            var vlg = card.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(10, 10, 6, 6);
            vlg.spacing = 3 * UI_SCALE;
            vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var topRow = CreateUIObject("TopRow", card.transform, Vector2.zero, Vector2.zero, new Vector2(0, 16));
            var leTR = topRow.AddComponent<LayoutElement>();
            leTR.preferredHeight = 16 * UI_SCALE;
            var hlgTR = topRow.AddComponent<HorizontalLayoutGroup>();
            hlgTR.childAlignment = TextAnchor.MiddleLeft;
            hlgTR.childControlWidth = false;
            hlgTR.childControlHeight = false;
            hlgTR.childForceExpandWidth = false;
            hlgTR.childForceExpandHeight = false;

            var tagTxt = CreateText(topRow.transform, tag, font, 9, FontStyles.Bold, ColOnSurfaceVariant, tracking: 3);
            tagTxt.textWrappingMode = TextWrappingModes.NoWrap;
            tagTxt.rectTransform.sizeDelta = new Vector2(126 * UI_SCALE, 16 * UI_SCALE);
            var leTag = tagTxt.gameObject.AddComponent<LayoutElement>();
            leTag.preferredWidth = 126 * UI_SCALE;
            leTag.flexibleWidth = 1f;

            var trSpacer = CreateUIObject("Spacer", topRow.transform, Vector2.zero, Vector2.zero, new Vector2(0, 0));
            trSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var indGo = CreateUIObject("Indicator", topRow.transform, Vector2.zero, Vector2.zero, new Vector2(10, 10));
            var leInd = indGo.AddComponent<LayoutElement>();
            leInd.minWidth = 10 * UI_SCALE;
            leInd.minHeight = 10 * UI_SCALE;
            leInd.preferredWidth = 10 * UI_SCALE;
            leInd.preferredHeight = 10 * UI_SCALE;
            indicator = indGo.AddComponent<Image>();
            indicator.sprite = Load<Sprite>("Assets/Sprites/badge_dot.png");
            indicator.color = new Color(1f, 1f, 1f, 0.22f);

            var tTitle = CreateText(card.transform, title, font, 12, FontStyles.Bold, ColPrimary, tracking: 2);
            tTitle.textWrappingMode = TextWrappingModes.NoWrap;
            tTitle.rectTransform.sizeDelta = new Vector2(140 * UI_SCALE, 18 * UI_SCALE);
            var leTitle = tTitle.gameObject.AddComponent<LayoutElement>();
            leTitle.preferredHeight = 18 * UI_SCALE;

            var tSub = CreateText(card.transform, subtitle, font, 10, FontStyles.Normal, ColOnSurfaceVariant, tracking: 1);
            tSub.textWrappingMode = TextWrappingModes.NoWrap;
            tSub.rectTransform.sizeDelta = new Vector2(140 * UI_SCALE, 16 * UI_SCALE);
            var leSub = tSub.gameObject.AddComponent<LayoutElement>();
            leSub.preferredHeight = 16 * UI_SCALE;

            return btn;
        }

        private static GameObject CreateStatTile(Transform parent, string title, string val, TMP_FontAsset font, Color valueColor, out TextMeshProUGUI valText)
        {
            var tile = CreateUIObject("Tile_" + title, parent, Vector2.zero, Vector2.zero, new Vector2(150, 74));
            tile.AddComponent<Image>().color = ColSurfaceLowest;
            var vlg = tile.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(8, 8, 8, 8);
            vlg.spacing = 4 * UI_SCALE;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var tTitle = CreateText(tile.transform, title, font, 9, FontStyles.Bold, ColOnSurfaceVariant, tracking: 4);
            tTitle.alignment = TextAlignmentOptions.Center;
            tTitle.textWrappingMode = TextWrappingModes.NoWrap;
            var leTitle = tTitle.gameObject.AddComponent<LayoutElement>();
            leTitle.preferredHeight = 16f * UI_SCALE;

            valText = CreateText(tile.transform, val, font, 17, FontStyles.Bold, valueColor, tracking: 3);
            valText.alignment = TextAlignmentOptions.Center;
            valText.textWrappingMode = TextWrappingModes.NoWrap;
            var leVal = valText.gameObject.AddComponent<LayoutElement>();
            leVal.preferredHeight = 28f * UI_SCALE;

            return tile;
        }

        private static Slider CreateCyberSlider(string name, Transform parent, Vector2 size, float min, float max, float val)
        {
            var sliderGo = CreateUIObject(name, parent, Vector2.zero, Vector2.zero, size);
            var le = sliderGo.AddComponent<LayoutElement>();
            le.preferredWidth = size.x * UI_SCALE;
            le.preferredHeight = size.y * UI_SCALE;

            var bgGo = CreateUIObject("Background", sliderGo.transform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, 6));
            bgGo.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.color = ColSurfaceHigh;

            var fillArea = CreateUIObject("Fill Area", sliderGo.transform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(-12, 6));
            fillArea.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            var fill = CreateUIObject("Fill", fillArea.transform, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0));
            var fillImg = fill.AddComponent<Image>();
            fillImg.color = ColPrimaryContainer;

            var handleArea = CreateUIObject("Handle Slide Area", sliderGo.transform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(-12, 0));
            var handle = CreateUIObject("Handle", handleArea.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 14));
            var handleImg = handle.AddComponent<Image>();
            handleImg.color = ColPrimaryContainer;

            var slider = sliderGo.AddComponent<Slider>();
            slider.targetGraphic = handleImg;
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = val;

            return slider;
        }

        private static GameObject CreateStepperWithSlider(Transform parent, string label, string val, int min, int max, TMP_FontAsset font, out TMP_InputField valInput, out Button btnMinus, out Button btnPlus, out Slider slider, out TextMeshProUGUI rangeText)
        {
            var box = CreateUIObject("Stepper_" + label, parent, Vector2.zero, Vector2.zero, new Vector2(220, 132));
            var leBox = box.AddComponent<LayoutElement>();
            leBox.minWidth = 190 * UI_SCALE;
            leBox.preferredWidth = 220 * UI_SCALE;
            leBox.preferredHeight = 132 * UI_SCALE;
            leBox.flexibleWidth = 1f;

            box.AddComponent<Image>().color = ColSurfaceLowest;
            var vlg = box.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(10, 10, 8, 8);
            vlg.spacing = 6 * UI_SCALE;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var topRow = CreateUIObject("TopRow", box.transform, Vector2.zero, Vector2.zero, new Vector2(0, 18));
            var leTR = topRow.AddComponent<LayoutElement>();
            leTR.preferredHeight = 18 * UI_SCALE;
            var hlgTR = topRow.AddComponent<HorizontalLayoutGroup>();
            hlgTR.childAlignment = TextAnchor.MiddleLeft;
            hlgTR.childControlWidth = false;
            hlgTR.childControlHeight = false;
            hlgTR.childForceExpandWidth = false;
            hlgTR.childForceExpandHeight = false;

            var lbl = CreateText(topRow.transform, label, font, 11, FontStyles.Bold, ColPrimary, tracking: 2);
            lbl.textWrappingMode = TextWrappingModes.NoWrap;
            lbl.rectTransform.sizeDelta = new Vector2(120 * UI_SCALE, 18 * UI_SCALE);

            var trSpacer = CreateUIObject("Spacer", topRow.transform, Vector2.zero, Vector2.zero, new Vector2(0, 0));
            trSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var rangeLbl = CreateText(topRow.transform, $"{min}—{max}", font, 9, FontStyles.Normal, ColOnSurfaceVariant, tracking: 2);
            rangeLbl.textWrappingMode = TextWrappingModes.NoWrap;
            rangeLbl.rectTransform.sizeDelta = new Vector2(60 * UI_SCALE, 18 * UI_SCALE);
            rangeText = rangeLbl;

            var stepRow = CreateUIObject("StepRow", box.transform, Vector2.zero, Vector2.zero, new Vector2(0, 38));
            var leSR = stepRow.AddComponent<LayoutElement>();
            leSR.preferredHeight = 38 * UI_SCALE;
            stepRow.AddComponent<Image>().color = ColSurfaceLowest;
            var hlgSR = stepRow.AddComponent<HorizontalLayoutGroup>();
            hlgSR.padding = Pad(8, 8, 4, 4);
            hlgSR.childAlignment = TextAnchor.MiddleCenter;
            hlgSR.childControlWidth = false;
            hlgSR.childControlHeight = false;
            hlgSR.childForceExpandWidth = false;
            hlgSR.childForceExpandHeight = false;

            var minusGo = CreateUIObject("BtnMinus", stepRow.transform, Vector2.zero, Vector2.zero, new Vector2(32, 30));
            var leM = minusGo.AddComponent<LayoutElement>();
            leM.minWidth = 32 * UI_SCALE; leM.preferredWidth = 32 * UI_SCALE;
            leM.minHeight = 30 * UI_SCALE; leM.preferredHeight = 30 * UI_SCALE;
            minusGo.AddComponent<Image>().color = ColSurfaceHigh;
            btnMinus = minusGo.AddComponent<Button>();
            var txtMinus = CreateText(minusGo.transform, "−", font, 14, FontStyles.Bold, ColPrimary, tracking: 0);
            txtMinus.alignment = TextAlignmentOptions.Center;
            txtMinus.rectTransform.sizeDelta = new Vector2(32 * UI_SCALE, 30 * UI_SCALE);

            var midSpacer = CreateUIObject("Spacer", stepRow.transform, Vector2.zero, Vector2.zero, new Vector2(0, 0));
            midSpacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            // Редактируемое поле значения (SRS UI-012 - «поля ввода» для высоты/ширины/числа мин).
            var valueGo = CreateUIObject("ValueInput", stepRow.transform, Vector2.zero, Vector2.zero, new Vector2(64, 30));
            var leValue = valueGo.AddComponent<LayoutElement>();
            leValue.preferredWidth = 64 * UI_SCALE;
            leValue.preferredHeight = 30 * UI_SCALE;
            valueGo.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

            var textAreaGo = CreateUIObject("TextArea", valueGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var textAreaRt = textAreaGo.GetComponent<RectTransform>();

            var textCompGo = CreateUIObject("Text", textAreaGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var textComp = textCompGo.AddComponent<TextMeshProUGUI>();
            if (font != null) textComp.font = font;
            textComp.fontSize = 19 * UI_SCALE;
            textComp.fontStyle = FontStyles.Bold;
            textComp.color = ColPrimaryContainer;
            textComp.characterSpacing = 4;
            textComp.alignment = TextAlignmentOptions.Center;
            textComp.textWrappingMode = TextWrappingModes.NoWrap;
            textComp.raycastTarget = false;

            valInput = valueGo.AddComponent<TMP_InputField>();
            valInput.textViewport = textAreaRt;
            valInput.textComponent = textComp;
            valInput.fontAsset = font;
            valInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            valInput.characterLimit = 3;
            valInput.text = val;

            var midSpacer2 = CreateUIObject("Spacer2", stepRow.transform, Vector2.zero, Vector2.zero, new Vector2(0, 0));
            midSpacer2.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var plusGo = CreateUIObject("BtnPlus", stepRow.transform, Vector2.zero, Vector2.zero, new Vector2(32, 30));
            var leP = plusGo.AddComponent<LayoutElement>();
            leP.minWidth = 32 * UI_SCALE; leP.preferredWidth = 32 * UI_SCALE;
            leP.minHeight = 30 * UI_SCALE; leP.preferredHeight = 30 * UI_SCALE;
            plusGo.AddComponent<Image>().color = ColSurfaceHigh;
            btnPlus = plusGo.AddComponent<Button>();
            var txtPlus = CreateText(plusGo.transform, "+", font, 14, FontStyles.Bold, ColPrimary, tracking: 0);
            txtPlus.alignment = TextAlignmentOptions.Center;
            txtPlus.rectTransform.sizeDelta = new Vector2(32 * UI_SCALE, 30 * UI_SCALE);

            int.TryParse(val, out int parsedVal);
            slider = CreateCyberSlider("Slider", box.transform, new Vector2(196, 16), min, max, parsedVal);
            slider.wholeNumbers = true;

            return box;
        }

        private static GameObject CreateModeCard(string name, Transform parent)
        {
            var card = CreateUIObject(name, parent, Vector2.zero, Vector2.zero, new Vector2(220, 62));
            var le = card.AddComponent<LayoutElement>();
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            card.AddComponent<Image>().color = ColSurfaceLowest;
            var vlg = card.AddComponent<VerticalLayoutGroup>();
            vlg.padding = Pad(12, 12, 6, 6);
            vlg.spacing = 4 * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return card;
        }

        private static Toggle CreateCompactToggle(Transform parent, string label, TMP_FontAsset font)
        {
            var go = CreateUIObject("Toggle_" + label, parent, Vector2.zero, Vector2.zero, new Vector2(200, 26));
            go.AddComponent<LayoutElement>().preferredHeight = 26 * UI_SCALE;

            var tgl = go.AddComponent<Toggle>();
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10 * UI_SCALE;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var box = CreateUIObject("Box", go.transform, Vector2.zero, Vector2.zero, new Vector2(24, 24));
            var leBox = box.AddComponent<LayoutElement>();
            leBox.minWidth = 24 * UI_SCALE; leBox.minHeight = 24 * UI_SCALE;
            leBox.preferredWidth = 24 * UI_SCALE; leBox.preferredHeight = 24 * UI_SCALE;
            var boxImg = box.AddComponent<Image>();
            boxImg.color = Hex("#161F2E");
            var boxOl = box.AddComponent<Outline>();
            boxOl.effectColor = new Color(ColOutline.r, ColOutline.g, ColOutline.b, 0.9f);
            boxOl.effectDistance = new Vector2(1.5f, -1.5f);

            var check = CreateUIObject("Check", box.transform, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), Vector2.zero, Vector2.zero);
            var checkImg = check.AddComponent<Image>();
            checkImg.sprite = Load<Sprite>("Assets/Sprites/icon_check.png");
            checkImg.color = ColPrimaryContainer;
            checkImg.preserveAspect = true;
            tgl.graphic = checkImg;
            tgl.targetGraphic = boxImg;

            var txt = CreateText(go.transform, label, font, 11, FontStyles.Bold, ColOnSurface, tracking: 1);
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            txt.overflowMode = TextOverflowModes.Ellipsis;
            txt.alignment = TextAlignmentOptions.MidlineLeft;
            txt.rectTransform.sizeDelta = new Vector2(236 * UI_SCALE, 24 * UI_SCALE);
            return tgl;
        }

        private static Toggle CreateBonusPoolToggle(Transform parent, string label, Sprite icon, TMP_FontAsset font)
        {
            var go = CreateUIObject("BonusPool_" + label, parent, Vector2.zero, Vector2.zero, new Vector2(360, 30));
            go.AddComponent<CanvasGroup>();
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 30 * UI_SCALE;

            var tgl = go.AddComponent<Toggle>();
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10 * UI_SCALE;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            var box = CreateUIObject("Box", go.transform, Vector2.zero, Vector2.zero, new Vector2(24, 24));
            var leBox = box.AddComponent<LayoutElement>();
            leBox.minWidth = 24 * UI_SCALE; leBox.minHeight = 24 * UI_SCALE;
            leBox.preferredWidth = 24 * UI_SCALE; leBox.preferredHeight = 24 * UI_SCALE;
            var boxImg = box.AddComponent<Image>();
            boxImg.color = Hex("#161F2E");
            var boxOl = box.AddComponent<Outline>();
            boxOl.effectColor = new Color(ColOutline.r, ColOutline.g, ColOutline.b, 0.9f);
            boxOl.effectDistance = new Vector2(1.5f, -1.5f);

            var check = CreateUIObject("Check", box.transform, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), Vector2.zero, Vector2.zero);
            var checkImg = check.AddComponent<Image>();
            checkImg.sprite = Load<Sprite>("Assets/Sprites/icon_check.png");
            checkImg.color = ColPrimaryContainer;
            checkImg.preserveAspect = true;
            tgl.graphic = checkImg;
            tgl.targetGraphic = boxImg;

            if (icon != null)
            {
                var icGo = CreateUIObject("Icon", go.transform, Vector2.zero, Vector2.zero, new Vector2(18, 18));
                var icImg = icGo.AddComponent<Image>();
                icImg.sprite = icon;
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;
            }

            var txt = CreateText(go.transform, label, font, 11, FontStyles.Normal, ColOnSurface, tracking: 1);
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            txt.alignment = TextAlignmentOptions.MidlineLeft;
            txt.rectTransform.sizeDelta = new Vector2(280 * UI_SCALE, 24 * UI_SCALE);
            return tgl;
        }

        private static Toggle CreateToggle(Transform parent, string label, TMP_FontAsset font)
        {
            var go = CreateUIObject("Toggle_" + label, parent, Vector2.zero, Vector2.zero, new Vector2(220, 28));
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = 220 * UI_SCALE;
            le.preferredHeight = 28 * UI_SCALE;

            var tgl = go.AddComponent<Toggle>();
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10 * UI_SCALE;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            var box = CreateUIObject("Box", go.transform, Vector2.zero, Vector2.zero, new Vector2(24, 24));
            var leBox = box.AddComponent<LayoutElement>();
            leBox.minWidth = 24 * UI_SCALE; leBox.minHeight = 24 * UI_SCALE;
            leBox.preferredWidth = 24 * UI_SCALE; leBox.preferredHeight = 24 * UI_SCALE;
            var boxImg = box.AddComponent<Image>();
            boxImg.color = Hex("#161F2E");
            var boxOl = box.AddComponent<Outline>();
            boxOl.effectColor = new Color(ColOutline.r, ColOutline.g, ColOutline.b, 0.9f);
            boxOl.effectDistance = new Vector2(1.5f, -1.5f);

            var check = CreateUIObject("Check", box.transform, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), Vector2.zero, Vector2.zero);
            var checkImg = check.AddComponent<Image>();
            checkImg.sprite = Load<Sprite>("Assets/Sprites/icon_check.png");
            checkImg.color = ColPrimaryContainer;
            checkImg.preserveAspect = true;
            tgl.graphic = checkImg;
            tgl.targetGraphic = boxImg;

            var txt = CreateText(go.transform, label, font, 11, FontStyles.Normal, ColOnSurface, tracking: 2);
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            txt.rectTransform.sizeDelta = new Vector2(180 * UI_SCALE, 24 * UI_SCALE);
            return tgl;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            if (target == null) return;
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            if (field != null)
            {
                field.SetValue(target, value);
            }
            else
            {
                Debug.LogWarning($"[CyberMinesweeperSceneBuilder] Field '{fieldName}' not found on {target.GetType().Name}");
            }
            if (target is UnityEngine.Object uo)
            {
                EditorUtility.SetDirty(uo);
            }
        }

        private static ThemePalette BuildCyberPalette(
            Sprite panelDeck, Sprite panelModal, Sprite panelDanger,
            Sprite btnNormal, Sprite btnAccent, Sprite btnDanger,
            Sprite tabActive, Sprite cardActive, Sprite slotCounter, Sprite slotInset, Sprite slotMini,
            Sprite cellClosed, Sprite cellHover, Sprite cellPressed, Sprite cellRevealed, Sprite cellExploded,
            Sprite flag, Sprite mine, Sprite falseFlag,
            Sprite faceNormal, Sprite faceAlert, Sprite faceWin, Sprite faceDefeat)
        {
            var p = ThemePalette.CreateCyber();
            p.PanelDeck = panelDeck;
            p.PanelModal = panelModal;
            p.PanelDanger = panelDanger;
            p.ButtonNormal = btnNormal;
            p.ButtonAccent = btnAccent;
            p.ButtonDanger = btnDanger;
            p.TabActive = tabActive;
            p.CardActive = cardActive;
            p.SlotCounter = slotCounter;
            p.SlotInset = slotInset;
            p.SlotMini = slotMini;
            p.CellClosed = cellClosed;
            p.CellHover = cellHover;
            p.CellPressed = cellPressed;
            p.CellRevealed = cellRevealed;
            p.CellExploded = cellExploded;
            p.IconFlag = flag;
            p.IconMine = mine;
            p.IconFalseFlag = falseFlag;
            p.FaceNormal = faceNormal;
            p.FaceAlert = faceAlert;
            p.FaceWin = faceWin;
            p.FaceDefeat = faceDefeat;
            return p;
        }

        private static ThemePalette LoadClassicPalette()
        {
            const string dir = "Assets/Sprites/Themes/Classic";
            var p = ThemePalette.CreateClassic();
            LoadThemeSpritesInto(p, dir);
            return p;
        }

        private static ThemePalette LoadChristmasPalette()
        {
            const string dir = "Assets/Sprites/Themes/Christmas";
            var p = ThemePalette.CreateChristmas();
            LoadThemeSpritesInto(p, dir);
            return p;
        }

        private static ThemePalette LoadLiquidGlassPalette()
        {
            const string dir = "Assets/Sprites/Themes/LiquidGlass";
            var p = ThemePalette.CreateLiquidGlass();
            p.BackgroundWallpaper = Load<Sprite>($"{dir}/bg_wallpaper.png");
            LoadThemeSpritesInto(p, dir);
            return p;
        }

        private static GameObject CreateSettingsTabPage(string name, Transform parent, float spacing)
        {
            var page = CreateUIObject(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var vlg = page.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing * UI_SCALE;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return page;
        }

        private static Button CreateSettingsTabButton(Transform parent, string label, TMP_FontAsset font, out Image bg, out TextMeshProUGUI tmp)
        {
            var go = CreateUIObject("Tab_" + label, parent, Vector2.zero, Vector2.zero, new Vector2(0, 30));
            bg = go.AddComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = bg;

            tmp = CreateText(go.transform, label, font, 12, FontStyles.Bold, ColOnSurfaceVariant, tracking: 2);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            var rt = tmp.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return btn;
        }

        private static void LoadThemeSpritesInto(ThemePalette p, string dir)
        {
            p.PanelDeck = Load<Sprite>($"{dir}/panel_deck.png");
            p.PanelModal = Load<Sprite>($"{dir}/panel_modal.png");
            p.PanelDanger = Load<Sprite>($"{dir}/panel_danger.png");
            p.ButtonNormal = Load<Sprite>($"{dir}/button_normal.png");
            p.ButtonAccent = Load<Sprite>($"{dir}/button_accent.png");
            p.ButtonDanger = Load<Sprite>($"{dir}/button_danger.png");
            p.TabActive = Load<Sprite>($"{dir}/tab_active.png");
            p.CardActive = Load<Sprite>($"{dir}/card_active.png");
            p.SlotCounter = Load<Sprite>($"{dir}/slot_counter.png");
            p.SlotInset = Load<Sprite>($"{dir}/slot_inset.png");
            p.SlotMini = Load<Sprite>($"{dir}/slot_mini.png");
            p.CellClosed = Load<Sprite>($"{dir}/cell_closed.png");
            p.CellHover = Load<Sprite>($"{dir}/cell_hover.png");
            p.CellPressed = Load<Sprite>($"{dir}/cell_pressed.png");
            p.CellRevealed = Load<Sprite>($"{dir}/cell_revealed.png");
            p.CellExploded = Load<Sprite>($"{dir}/cell_exploded.png");
            p.IconFlag = Load<Sprite>($"{dir}/icon_flag.png");
            p.IconMine = Load<Sprite>($"{dir}/icon_mine.png");
            p.IconFalseFlag = Load<Sprite>($"{dir}/icon_false_flag.png");
            p.FaceNormal = Load<Sprite>($"{dir}/face_normal.png");
            p.FaceAlert = Load<Sprite>($"{dir}/face_alert.png");
            p.FaceWin = Load<Sprite>($"{dir}/face_win.png");
            p.FaceDefeat = Load<Sprite>($"{dir}/face_defeat.png");
        }

        private static GameObject[] BuildChristmasDecorations(Transform canvasRoot, Transform deckTransform, Transform modalsLayer)
        {
            const string xdir = "Assets/Sprites/Themes/Christmas";
            var sFrostCorner = Load<Sprite>($"{xdir}/frost_corner.png");
            var sFrostEdge = Load<Sprite>($"{xdir}/frost_edge.png");
            var sSnowCap = Load<Sprite>($"{xdir}/snow_cap.png");
            var sGarland = Load<Sprite>($"{xdir}/garland_lights.png");
            var sHolly = Load<Sprite>($"{xdir}/holly_corner.png");
            var sSnowflake = Load<Sprite>($"{xdir}/snowflake.png");
            var sFrostVignette = Load<Sprite>($"{xdir}/frost_vignette.png");

            var tracked = new List<GameObject>();

            // 1. Полноэкранный слой со снегопадом (сразу над фоном, под колодой и панелями)
            var overlayRoot = new GameObject("ChristmasOverlay", typeof(RectTransform));
            overlayRoot.transform.SetParent(canvasRoot, false);
            overlayRoot.transform.SetSiblingIndex(1); // Сразу после фона
            var ovRt = overlayRoot.GetComponent<RectTransform>();
            ovRt.anchorMin = Vector2.zero;
            ovRt.anchorMax = Vector2.one;
            ovRt.offsetMin = Vector2.zero;
            ovRt.offsetMax = Vector2.zero;

            var snowContainer = new GameObject("SnowLayer", typeof(RectTransform));
            snowContainer.transform.SetParent(overlayRoot.transform, false);
            var snowRt = snowContainer.GetComponent<RectTransform>();
            snowRt.anchorMin = Vector2.zero;
            snowRt.anchorMax = Vector2.one;
            snowRt.offsetMin = Vector2.zero;
            snowRt.offsetMax = Vector2.zero;

            if (sSnowflake != null)
            {
                var rng = new System.Random(2026);
                for (int i = 0; i < 30; i++)
                {
                    var flakeGo = new GameObject($"Snowflake_{i}", typeof(RectTransform), typeof(Image));
                    flakeGo.transform.SetParent(snowContainer.transform, false);
                    var fRt = flakeGo.GetComponent<RectTransform>();
                    fRt.anchorMin = new Vector2(0.5f, 0.5f);
                    fRt.anchorMax = new Vector2(0.5f, 0.5f);
                    float sz = Mathf.Lerp(10f, 30f, (float)rng.NextDouble());
                    fRt.sizeDelta = new Vector2(sz, sz);
                    float fx = Mathf.Lerp(-940f, 940f, (float)rng.NextDouble());
                    float fy = Mathf.Lerp(-520f, 520f, (float)rng.NextDouble());
                    fRt.anchoredPosition = new Vector2(fx, fy);
                    fRt.localRotation = Quaternion.Euler(0f, 0f, (float)rng.NextDouble() * 360f);
                    var fImg = flakeGo.GetComponent<Image>();
                    fImg.sprite = sSnowflake;
                    fImg.raycastTarget = false;
                    fImg.color = new Color(0.92f, 0.98f, 1f, Mathf.Lerp(0.18f, 0.58f, (float)rng.NextDouble()));
                }
            }

            // 2. Поверхностный иней по краям и углам экрана (поверх колоды, под модальными окнами)
            var frostScreen = new GameObject("ChristmasFrostScreen", typeof(RectTransform));
            frostScreen.transform.SetParent(canvasRoot, false);
            frostScreen.transform.SetSiblingIndex(modalsLayer.GetSiblingIndex());
            var fsRt = frostScreen.GetComponent<RectTransform>();
            fsRt.anchorMin = Vector2.zero;
            fsRt.anchorMax = Vector2.one;
            fsRt.offsetMin = Vector2.zero;
            fsRt.offsetMax = Vector2.zero;

            // 2b. Слой гирлянд ПОД колодой (на широком поле 30×16 гирлянды уходят за рамку и НИКОГДА не закрывают счётчики!)
            var garlandBack = new GameObject("ChristmasGarlandBack", typeof(RectTransform));
            garlandBack.transform.SetParent(canvasRoot, false);
            garlandBack.transform.SetSiblingIndex(deckTransform != null ? deckTransform.GetSiblingIndex() : 2);
            var gbRt = garlandBack.GetComponent<RectTransform>();
            gbRt.anchorMin = Vector2.zero;
            gbRt.anchorMax = Vector2.one;
            gbRt.offsetMin = Vector2.zero;
            gbRt.offsetMax = Vector2.zero;

            if (sFrostVignette != null)
            {
                var vigGo = new GameObject("FrostVignette", typeof(RectTransform), typeof(Image));
                vigGo.transform.SetParent(frostScreen.transform, false);
                var vRt = vigGo.GetComponent<RectTransform>();
                vRt.anchorMin = Vector2.zero;
                vRt.anchorMax = Vector2.one;
                vRt.offsetMin = Vector2.zero;
                vRt.offsetMax = Vector2.zero;
                var vImg = vigGo.GetComponent<Image>();
                vImg.sprite = sFrostVignette;
                vImg.color = new Color(1f, 1f, 1f, 0.85f);
                vImg.raycastTarget = false;
            }

            var frostCornerImgs = new List<Image>();
            if (sFrostCorner != null)
            {
                // TL, TR, BL, BR — placed on the outer screen edges so they never touch HUD buttons
                var cornerSpecs = new (string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector3 scale)[]
                {
                    ("FrostCorner_TL", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -67f), new Vector3(1f, 1f, 1f)),
                    ("FrostCorner_TR", new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(0f, -67f), new Vector3(-1f, 1f, 1f)),
                    ("FrostCorner_BL", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 36f), new Vector3(1f, -1f, 1f)),
                    ("FrostCorner_BR", new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(0f, 36f), new Vector3(-1f, -1f, 1f)),
                };
                foreach (var cs in cornerSpecs)
                {
                    var cGo = new GameObject(cs.name, typeof(RectTransform), typeof(Image));
                    cGo.transform.SetParent(frostScreen.transform, false);
                    var cRt = cGo.GetComponent<RectTransform>();
                    cRt.anchorMin = cs.anchor;
                    cRt.anchorMax = cs.anchor;
                    cRt.pivot = cs.pivot;
                    cRt.anchoredPosition = cs.pos;
                    cRt.sizeDelta = new Vector2(280f, 280f);
                    cRt.localScale = cs.scale;
                    var cImg = cGo.GetComponent<Image>();
                    cImg.sprite = sFrostCorner;
                    cImg.color = new Color(1f, 1f, 1f, 0.88f);
                    cImg.raycastTarget = false;
                    frostCornerImgs.Add(cImg);
                }
            }

            // 3. Гирлянды (ЗА колодой, чтобы не перекрывать счётчики на широких полях 30×16), тонкие сосульки и остролист
            var garlandImgs = new List<Image>();
            if (sFrostEdge != null)
            {
                var topFrostGo = new GameObject("TopBarFrostIcicles", typeof(RectTransform), typeof(Image));
                topFrostGo.transform.SetParent(frostScreen.transform, false);
                var tfRt = topFrostGo.GetComponent<RectTransform>();
                tfRt.anchorMin = new Vector2(0f, 1f);
                tfRt.anchorMax = new Vector2(1f, 1f);
                tfRt.pivot = new Vector2(0.5f, 1f);
                tfRt.anchoredPosition = new Vector2(0f, -66f);
                tfRt.sizeDelta = new Vector2(0f, 18f);
                var tfImg = topFrostGo.GetComponent<Image>();
                tfImg.sprite = sFrostEdge;
                tfImg.color = new Color(1f, 1f, 1f, 0.55f);
                tfImg.raycastTarget = false;
            }

            if (sGarland != null)
            {
                // Пышные хвойные гирлянды за TacticalDeck вдоль верхних краёв
                var garSpecs = new (string name, float axMin, float axMax, float yOff, float h)[]
                {
                    ("Garland_TopLeft", 0.0f, 0.34f, -65f, 84f),
                    ("Garland_TopRight", 0.66f, 1.0f, -65f, 84f),
                };
                foreach (var gs in garSpecs)
                {
                    var garGo = new GameObject(gs.name, typeof(RectTransform), typeof(Image));
                    garGo.transform.SetParent(garlandBack.transform, false);
                    var gRt = garGo.GetComponent<RectTransform>();
                    gRt.anchorMin = new Vector2(gs.axMin, 1f);
                    gRt.anchorMax = new Vector2(gs.axMax, 1f);
                    gRt.pivot = new Vector2(0.5f, 1f);
                    gRt.anchoredPosition = new Vector2(0f, gs.yOff);
                    gRt.sizeDelta = new Vector2(0f, gs.h);
                    var gImg = garGo.GetComponent<Image>();
                    gImg.sprite = sGarland;
                    gImg.preserveAspect = false;
                    gImg.raycastTarget = false;
                    garlandImgs.Add(gImg);
                }
            }

            if (sHolly != null && deckTransform != null)
            {
                // Ветки остролиста привязаны к TacticalDeck, чтобы следовать за любой шириной поля (9x9, 16x16, 30x16!)
                var hollySpecs = new (string name, Vector2 anchor, Vector2 pos, float sx, float sy)[]
                {
                    ("XmasDecor_HollyBL", new Vector2(0f, 0f), new Vector2(-14f, 10f), 1f, -1f),
                    ("XmasDecor_HollyBR", new Vector2(1f, 0f), new Vector2(14f, 10f), -1f, -1f),
                };
                foreach (var hs in hollySpecs)
                {
                    var hGo = new GameObject(hs.name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                    hGo.transform.SetParent(deckTransform, false);
                    hGo.GetComponent<LayoutElement>().ignoreLayout = true;
                    var hRt = hGo.GetComponent<RectTransform>();
                    hRt.anchorMin = hs.anchor;
                    hRt.anchorMax = hs.anchor;
                    hRt.pivot = new Vector2(0.5f, 0.5f);
                    hRt.anchoredPosition = hs.pos;
                    hRt.sizeDelta = new Vector2(82f, 82f);
                    hRt.localScale = new Vector3(hs.sx, hs.sy, 1f);
                    var hImg = hGo.GetComponent<Image>();
                    hImg.sprite = sHolly;
                    hImg.raycastTarget = false;
                    tracked.Add(hGo);
                }
            }

            if (sSnowCap != null && deckTransform != null)
            {
                // Мягкий сугроб вдоль верхней границы обёртки сетки
                var gw = deckTransform.Find("GridWrapper");
                if (gw != null)
                {
                    var capGo = new GameObject("XmasDecor_SnowCapGrid", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                    capGo.transform.SetParent(gw, false);
                    capGo.GetComponent<LayoutElement>().ignoreLayout = true;
                    var rt = capGo.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 1f);
                    rt.anchorMax = new Vector2(1f, 1f);
                    rt.pivot = new Vector2(0.5f, 0f);
                    rt.anchoredPosition = new Vector2(0f, -4f);
                    rt.sizeDelta = new Vector2(-28f, 22f);
                    var img = capGo.GetComponent<Image>();
                    img.sprite = sSnowCap;
                    img.color = new Color(1f, 1f, 1f, 0.92f);
                    img.raycastTarget = false;
                    tracked.Add(capGo);
                }
            }

            // 4. Лёгкие уголки инея на всех модальных окнах
            if (modalsLayer != null && sFrostCorner != null)
            {
                foreach (Transform modalRoot in modalsLayer)
                {
                    var panel = modalRoot.Find("Backdrop/Panel");
                    if (panel == null) continue;
                    foreach (var mc in new[] { ("XmasDecor_FrostTL", new Vector2(0f, 1f), 1f), ("XmasDecor_FrostTR", new Vector2(1f, 1f), -1f) })
                    {
                        var fGo = new GameObject(mc.Item1, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                        fGo.transform.SetParent(panel, false);
                        fGo.GetComponent<LayoutElement>().ignoreLayout = true;
                        var rt = fGo.GetComponent<RectTransform>();
                        rt.anchorMin = mc.Item2;
                        rt.anchorMax = mc.Item2;
                        rt.pivot = new Vector2(0f, 1f);
                        rt.anchoredPosition = Vector2.zero;
                        rt.sizeDelta = new Vector2(118f, 118f);
                        rt.localScale = new Vector3(mc.Item3, 1f, 1f);
                        var img = fGo.GetComponent<Image>();
                        img.sprite = sFrostCorner;
                        img.color = new Color(1f, 1f, 1f, 0.65f);
                        img.raycastTarget = false;
                        tracked.Add(fGo);
                    }
                }
            }

            // Аниматор снегопада, мерцания гирлянды и перелива инея
            var atmo = overlayRoot.AddComponent<ChristmasAtmosphere>();
            atmo.Configure(snowRt, garlandImgs.ToArray(), frostCornerImgs.ToArray());

            tracked.Add(overlayRoot);
            tracked.Add(garlandBack);
            tracked.Add(frostScreen);

            // По умолчанию (Кибер) все новогодние элементы выключены
            for (int i = 0; i < tracked.Count; i++)
            {
                tracked[i].SetActive(false);
            }

            return tracked.ToArray();
        }

        private static void BindAllCustomScriptsInScene()
        {
            var allMonoBehaviours = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int count = 0;
            foreach (var mb in allMonoBehaviours)
            {
                if (mb == null) continue;
                Type type = mb.GetType();
                if (type.Namespace != null && type.Namespace.StartsWith("Minesweeper"))
                {
                    string typeName = type.Name;
                    string[] guids = AssetDatabase.FindAssets($"{typeName} t:MonoScript");
                    foreach (var guid in guids)
                    {
                        string path = AssetDatabase.GUIDToAssetPath(guid);
                        if (Path.GetFileNameWithoutExtension(path) == typeName)
                        {
                            var ms = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
                            if (ms != null && ms.GetClass() == type)
                            {
                                var so = new SerializedObject(mb);
                                var sp = so.FindProperty("m_Script");
                                if (sp != null)
                                {
                                    sp.objectReferenceValue = ms;
                                    so.ApplyModifiedPropertiesWithoutUndo();
                                    count++;
                                }
                                EditorUtility.SetDirty(mb);
                                break;
                            }
                        }
                    }
                }
            }
            Debug.Log($"Successfully bound {count} custom MonoScript references to assets!");
        }
    }
}
