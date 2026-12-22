using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Minesweeper.Core;

namespace Minesweeper.UI
{
    /// <summary>
    /// Централизованно применяет темы оформления (Кибер / Классический / Мерри кристмас)
    /// ко всему интерфейсу в реальном времени и в режиме предпросмотра редактора.
    /// </summary>
    public class ThemeManager : MonoBehaviour
    {
        public static ThemeManager Instance { get; private set; }
        public static ThemePalette CurrentPalette { get; private set; } = ThemePalette.CreateCyber();
        public static ThemeType CurrentThemeType => CurrentPalette != null ? CurrentPalette.Type : ThemeType.Cyber;

        [Header("Palettes")]
        public ThemePalette CyberPalette;
        public ThemePalette ClassicPalette;
        public ThemePalette ChristmasPalette;
        public ThemePalette LiquidGlassPalette;

        [Header("Core References")]
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Image _canvasBackground;
        [SerializeField] private RectTransform _topBar;
        [SerializeField] private RectTransform _bottomBar;
        [SerializeField] private RectTransform _tacticalDeck;
        [SerializeField] private BoardGridView _boardGridView;
        [SerializeField] private HeaderStatusView _headerStatusView;
        [SerializeField] private StatusFaceButton _statusFaceButton;
        [SerializeField] private TopMenuBar _topMenuBar;
        [SerializeField] private SettingsModal _settingsModal;
        [SerializeField] private LeaderboardsModal _leaderboardsModal;
        [SerializeField] private HelpAboutModal _helpAboutModal;
        [SerializeField] private VictoryModal _victoryModal;
        [SerializeField] private DefeatModal _defeatModal;

        [Header("Christmas Decorations Overlay")]
        [SerializeField] private GameObject[] _christmasObjects;

        private bool _cyberCaptured = false;
        private readonly Dictionary<Image, Sprite> _origSprites = new Dictionary<Image, Sprite>();
        private readonly Dictionary<Image, Color> _origImgColors = new Dictionary<Image, Color>();
        private readonly Dictionary<Image, Image.Type> _origImgTypes = new Dictionary<Image, Image.Type>();
        private readonly Dictionary<TextMeshProUGUI, Color> _origTxtColors = new Dictionary<TextMeshProUGUI, Color>();
        private readonly HashSet<Image> _panelImages = new HashSet<Image>();
        private readonly HashSet<Image> _dangerPanelImages = new HashSet<Image>();
        private readonly HashSet<Image> _deckPanelImages = new HashSet<Image>();
        private readonly HashSet<Image> _buttonNormalImages = new HashSet<Image>();
        private readonly HashSet<Image> _buttonAccentImages = new HashSet<Image>();
        private readonly HashSet<Image> _buttonDangerImages = new HashSet<Image>();
        private readonly HashSet<Image> _slotCounterImages = new HashSet<Image>();
        private readonly HashSet<Image> _slotInsetImages = new HashSet<Image>();
        private readonly HashSet<Image> _slotMiniImages = new HashSet<Image>();
        private readonly HashSet<Image> _solidBarImages = new HashSet<Image>();
        private readonly HashSet<Image> _surfaceLowestImages = new HashSet<Image>();
        private readonly HashSet<Image> _surfaceLowImages = new HashSet<Image>();
        private readonly HashSet<Image> _surfaceHighImages = new HashSet<Image>();
        private readonly HashSet<Image> _outlineImages = new HashSet<Image>();
        private readonly HashSet<Image> _accentImages = new HashSet<Image>();
        private readonly HashSet<Image> _backdropImages = new HashSet<Image>();
        private readonly HashSet<Image> _sliderTrackImages = new HashSet<Image>();
        private readonly HashSet<Image> _sliderFillImages = new HashSet<Image>();
        private readonly HashSet<Image> _sliderHandleImages = new HashSet<Image>();
        private readonly HashSet<Image> _toggleBgImages = new HashSet<Image>();
        private readonly HashSet<Image> _toggleCheckImages = new HashSet<Image>();
        private readonly HashSet<Image> _iconTintImages = new HashSet<Image>();
        private readonly HashSet<Image> _counterIconImages = new HashSet<Image>();
        private readonly HashSet<Image> _badgePillImages = new HashSet<Image>();
        private readonly HashSet<TextMeshProUGUI> _fogAccentTexts = new HashSet<TextMeshProUGUI>();

        private readonly HashSet<TextMeshProUGUI> _primaryTexts = new HashSet<TextMeshProUGUI>();
        private readonly HashSet<TextMeshProUGUI> _secondaryTexts = new HashSet<TextMeshProUGUI>();
        private readonly HashSet<TextMeshProUGUI> _accentTexts = new HashSet<TextMeshProUGUI>();
        private readonly HashSet<TextMeshProUGUI> _onAccentTexts = new HashSet<TextMeshProUGUI>();
        private readonly HashSet<TextMeshProUGUI> _onDangerTexts = new HashSet<TextMeshProUGUI>();
        private readonly HashSet<TextMeshProUGUI> _counterMineTexts = new HashSet<TextMeshProUGUI>();
        private readonly HashSet<TextMeshProUGUI> _counterTimerTexts = new HashSet<TextMeshProUGUI>();

        public static void ResetStaticCache()
        {
            CurrentPalette = ThemePalette.CreateCyber();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            EnsurePalettes();
            CaptureSceneBaseline();
        }

        private void Start()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnThemeChanged += HandleThemeChanged;
                ApplyTheme(GameController.Instance.CurrentTheme);
            }
            else
            {
                ApplyTheme(ThemeType.Cyber);
            }
        }

        private void OnDestroy()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnThemeChanged -= HandleThemeChanged;
            }
            if (Instance == this) Instance = null;
        }

        private void HandleThemeChanged(ThemeType theme)
        {
            ApplyTheme(theme);
        }

        public ThemePalette GetPalette(ThemeType theme)
        {
            EnsurePalettes();
            switch (theme)
            {
                case ThemeType.Classic: return ClassicPalette;
                case ThemeType.MerryChristmas: return ChristmasPalette;
                case ThemeType.LiquidGlass: return LiquidGlassPalette;
                default: return CyberPalette;
            }
        }

        private void EnsurePalettes()
        {
            if (CyberPalette == null || CyberPalette.NumberColors == null || CyberPalette.NumberColors.Length < 8)
                CyberPalette = ThemePalette.CreateCyber();
            if (ClassicPalette == null || ClassicPalette.NumberColors == null || ClassicPalette.NumberColors.Length < 8)
                ClassicPalette = ThemePalette.CreateClassic();
            if (ChristmasPalette == null || ChristmasPalette.NumberColors == null || ChristmasPalette.NumberColors.Length < 8)
                ChristmasPalette = ThemePalette.CreateChristmas();
            if (LiquidGlassPalette == null || LiquidGlassPalette.NumberColors == null || LiquidGlassPalette.NumberColors.Length < 8)
                LiquidGlassPalette = ThemePalette.CreateLiquidGlass();
        }

        public void SetChristmasObjects(GameObject[] objs)
        {
            _christmasObjects = objs;
        }

        public void AutoBindReferences()
        {
            if (_mainCamera == null) _mainCamera = Camera.main;
            var canvas = FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
            if (canvas != null)
            {
                var bg = canvas.transform.Find("Background");
                if (bg != null && _canvasBackground == null) _canvasBackground = bg.GetComponent<Image>();
                var tb = canvas.transform.Find("TopMenuBar");
                if (tb != null && _topBar == null) _topBar = tb as RectTransform;
                var bb = canvas.transform.Find("SystemStatusBar");
                if (bb != null && _bottomBar == null) _bottomBar = bb as RectTransform;
                var dk = canvas.transform.Find("TacticalDeck");
                if (dk != null && _tacticalDeck == null) _tacticalDeck = dk as RectTransform;
            }

            if (_boardGridView == null) _boardGridView = FindFirstObjectByType<BoardGridView>(FindObjectsInactive.Include);
            if (_headerStatusView == null) _headerStatusView = FindFirstObjectByType<HeaderStatusView>(FindObjectsInactive.Include);
            if (_statusFaceButton == null) _statusFaceButton = FindFirstObjectByType<StatusFaceButton>(FindObjectsInactive.Include);
            if (_topMenuBar == null) _topMenuBar = FindFirstObjectByType<TopMenuBar>(FindObjectsInactive.Include);
            if (_settingsModal == null) _settingsModal = FindFirstObjectByType<SettingsModal>(FindObjectsInactive.Include);
            if (_leaderboardsModal == null) _leaderboardsModal = FindFirstObjectByType<LeaderboardsModal>(FindObjectsInactive.Include);
            if (_helpAboutModal == null) _helpAboutModal = FindFirstObjectByType<HelpAboutModal>(FindObjectsInactive.Include);
            if (_victoryModal == null) _victoryModal = FindFirstObjectByType<VictoryModal>(FindObjectsInactive.Include);
            if (_defeatModal == null) _defeatModal = FindFirstObjectByType<DefeatModal>(FindObjectsInactive.Include);
        }

        private void CaptureSceneBaseline()
        {
            if (_cyberCaptured) return;
            _cyberCaptured = true;
            AutoBindReferences();

            // Запоминаю спрайты клеток из Cyber, если они не заданы явно в CyberPalette
            if (_boardGridView != null && CyberPalette != null)
            {
                if (CyberPalette.CellClosed == null) CyberPalette.CellClosed = _boardGridView.ClosedSprite;
                if (CyberPalette.CellHover == null) CyberPalette.CellHover = _boardGridView.HoverSprite;
                if (CyberPalette.CellPressed == null) CyberPalette.CellPressed = _boardGridView.PressedSprite;
                if (CyberPalette.CellRevealed == null) CyberPalette.CellRevealed = _boardGridView.RevealedSprite;
                if (CyberPalette.CellExploded == null) CyberPalette.CellExploded = _boardGridView.ExplodedSprite;
                if (CyberPalette.IconFlag == null) CyberPalette.IconFlag = _boardGridView.FlagSprite;
                if (CyberPalette.IconMine == null) CyberPalette.IconMine = _boardGridView.MineSprite;
                if (CyberPalette.IconFalseFlag == null) CyberPalette.IconFalseFlag = _boardGridView.FalseFlagSprite;
            }
            if (_statusFaceButton != null && CyberPalette != null)
            {
                if (CyberPalette.FaceNormal == null) CyberPalette.FaceNormal = _statusFaceButton.FaceNormal;
                if (CyberPalette.FaceAlert == null) CyberPalette.FaceAlert = _statusFaceButton.FaceAlert;
                if (CyberPalette.FaceWin == null) CyberPalette.FaceWin = _statusFaceButton.FaceWin;
                if (CyberPalette.FaceDefeat == null) CyberPalette.FaceDefeat = _statusFaceButton.FaceDefeat;
            }

            if (_canvasBackground != null)
            {
                RecordImage(_canvasBackground);
            }

            ClassifyHierarchy(_topBar, isModal: false, isDangerModal: false);
            ClassifyHierarchy(_bottomBar, isModal: false, isDangerModal: false);
            ClassifyHierarchy(_tacticalDeck, isModal: false, isDangerModal: false);

            if (_settingsModal != null) ClassifyHierarchy(_settingsModal.transform, isModal: true, isDangerModal: false);
            if (_leaderboardsModal != null) ClassifyHierarchy(_leaderboardsModal.transform, isModal: true, isDangerModal: false);
            if (_helpAboutModal != null) ClassifyHierarchy(_helpAboutModal.transform, isModal: true, isDangerModal: false);
            if (_victoryModal != null) ClassifyHierarchy(_victoryModal.transform, isModal: true, isDangerModal: false);
            if (_defeatModal != null) ClassifyHierarchy(_defeatModal.transform, isModal: true, isDangerModal: true);
        }

        private void RecordImage(Image img)
        {
            if (img == null || _origSprites.ContainsKey(img)) return;
            _origSprites[img] = img.sprite;
            _origImgColors[img] = img.color;
            _origImgTypes[img] = img.type;
        }

        private void RecordText(TextMeshProUGUI tmp)
        {
            if (tmp == null || _origTxtColors.ContainsKey(tmp)) return;
            _origTxtColors[tmp] = tmp.color;
        }

        private static bool IsInside(Transform t, string ancestorName)
        {
            var cur = t;
            while (cur != null)
            {
                if (cur.name == ancestorName) return true;
                cur = cur.parent;
            }
            return false;
        }

        private static bool IsChristmasDecorNode(Transform t)
        {
            return IsInside(t, "ChristmasOverlay") ||
                   t.name.StartsWith("XmasDecor") ||
                   IsInside(t, "XmasDecor");
        }

        private void ClassifyHierarchy(Transform root, bool isModal, bool isDangerModal)
        {
            if (root == null) return;

            var images = root.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                var img = images[i];
                if (img == null) continue;
                var tr = img.transform;
                if (IsChristmasDecorNode(tr)) continue;
                if (IsInside(tr, "GridContainer")) continue;
                if (IsInside(tr, "SettingsTabBar") && tr.name != "SettingsTabBar") continue;
                if (tr.name == "StatusLed")
                {
                    _accentImages.Add(img);
                    continue;
                }
                if (tr.name == "FaceIcon") continue;
                if (tr.name == "Dot" && IsInside(tr, "FogBadge")) continue;

                RecordImage(img);
                string n = tr.name;
                string sn = img.sprite != null ? img.sprite.name : "";

                if (n == "Backdrop" || n == "BonusDropdownBlocker")
                {
                    _backdropImages.Add(img);
                    continue;
                }

                // Особые сплошные панели
                if (n == "TopMenuBar" || n == "SystemStatusBar")
                {
                    _solidBarImages.Add(img);
                    continue;
                }

                // Слоты счётчиков и утопленные области
                if (sn == "slot_counter")
                {
                    _slotCounterImages.Add(img);
                    continue;
                }
                if (sn == "slot_inset")
                {
                    _slotInsetImages.Add(img);
                    continue;
                }
                if (sn == "slot_mini")
                {
                    _slotMiniImages.Add(img);
                    continue;
                }

                // Панели
                if (sn == "panel_deck")
                {
                    _deckPanelImages.Add(img);
                    continue;
                }
                if (sn == "panel_danger" || (isDangerModal && n == "Panel"))
                {
                    _dangerPanelImages.Add(img);
                    continue;
                }
                if (sn == "panel_modal" || sn == "panel_cyber")
                {
                    _panelImages.Add(img);
                    continue;
                }

                // Кнопки
                if (sn == "button_accent")
                {
                    _buttonAccentImages.Add(img);
                    continue;
                }
                if (sn == "button_danger")
                {
                    _buttonDangerImages.Add(img);
                    continue;
                }
                if (sn == "button_cyber" && n != "TabBg")
                {
                    _buttonNormalImages.Add(img);
                    continue;
                }

                // Слайдеры
                if (n == "Background" && tr.parent != null && tr.parent.GetComponent<Slider>() != null)
                {
                    _sliderTrackImages.Add(img);
                    continue;
                }
                if (n == "Fill")
                {
                    _sliderFillImages.Add(img);
                    continue;
                }
                if (n == "Handle")
                {
                    _sliderHandleImages.Add(img);
                    continue;
                }

                // Переключатели (рамка чекбокса и галочка)
                bool isToggleChild = tr.parent != null && tr.parent.GetComponent<Toggle>() != null;
                bool isInsideToggleBox = tr.parent != null && tr.parent.name == "Box" && tr.parent.parent != null && tr.parent.parent.GetComponent<Toggle>() != null;
                if (n == "CheckBg" || (isToggleChild && (n == "Box" || n == "Background")))
                {
                    _toggleBgImages.Add(img);
                    continue;
                }
                if (n == "Checkmark" || n == "Check" || isInsideToggleBox)
                {
                    _toggleCheckImages.Add(img);
                    continue;
                }

                // Разделители и угловые скобки
                if (n.Contains("Divider") || n == "Line")
                {
                    _outlineImages.Add(img);
                    continue;
                }
                if (n == "SyncBadge" || n == "Badge")
                {
                    _badgePillImages.Add(img);
                    continue;
                }
                if (n.StartsWith("Bracket") || n == "Ring" || n == "GamepadIcon" || n == "Chevron")
                {
                    _accentImages.Add(img);
                    continue;
                }

                // Контейнеры IconBox / Surface (сплошные тонированные прямоугольники)
                if (img.sprite == null)
                {
                    Color c = img.color;
                    // Блок иконки с бирюзовым свечением
                    if (c.b > 0.8f && c.g > 0.8f && c.r < 0.25f && c.a < 0.35f)
                    {
                        _accentImages.Add(img);
                    }
                    else if (n == "TopDivider" || n == "BottomDivider")
                    {
                        _outlineImages.Add(img);
                    }
                    else if (c.a > 0.6f)
                    {
                        float lum = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
                        if (lum < 0.055f) _surfaceLowestImages.Add(img);
                        else if (lum < 0.095f) _surfaceLowImages.Add(img);
                        else if (lum < 0.16f) _surfaceHighImages.Add(img);
                        else _outlineImages.Add(img);
                    }
                    continue;
                }

                // Иконки в MineBay/TimerBay остаются яркими на чёрном слоте счётчика
                if (IsInside(tr, "MineBay") || IsInside(tr, "TimerBay"))
                {
                    _counterIconImages.Add(img);
                    continue;
                }

                // Мелкие монохромные иконки интерфейса (рестарт, пауза, полный экран, закрытие и т.д.)
                if (n == "Icon" && sn.StartsWith("icon_") &&
                    sn != "icon_flag" && sn != "icon_mine" && sn != "icon_heart" &&
                    sn != "icon_shield" && sn != "icon_pulse" && sn != "icon_radar" &&
                    sn != "icon_loupe" && sn != "icon_compass" && sn != "icon_exit" &&
                    sn != "icon_hint" && sn != "icon_alert_circle" && sn != "icon_target")
                {
                    _iconTintImages.Add(img);
                }
            }

            // Классифицирую тексты TMP
            var texts = root.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                var tmp = texts[i];
                if (tmp == null) continue;
                var tr = tmp.transform;
                if (IsInside(tr, "GridContainer")) continue;
                if (IsInside(tr, "SettingsTabBar")) continue;
                if (IsInside(tr, "RowsContainer")) continue; // Строки таблицы рекордов стилизуются динамически

                RecordText(tmp);
                string n = tr.name;

                // Цифры счётчиков в MineBay / TimerBay
                if (IsInside(tr, "MineBay"))
                {
                    _counterMineTexts.Add(tmp);
                    continue;
                }
                if (IsInside(tr, "TimerBay"))
                {
                    _counterTimerTexts.Add(tmp);
                    continue;
                }

                // Текст на акцентной или опасной кнопке
                var parentImg = tr.parent != null ? tr.parent.GetComponent<Image>() : null;
                if (parentImg != null && _buttonAccentImages.Contains(parentImg))
                {
                    _onAccentTexts.Add(tmp);
                    continue;
                }
                if (parentImg != null && _buttonDangerImages.Contains(parentImg))
                {
                    _onDangerTexts.Add(tmp);
                    continue;
                }

                // Классифицирую по исходной яркости и оттенку
                if (tr.parent != null && tr.parent.name == "TableHeader")
                {
                    _secondaryTexts.Add(tmp);
                    continue;
                }

                Color c = tmp.color;
                // Фиолетовый акцент таймера тумана
                if (c.r > 0.65f && c.r < 0.85f && c.g > 0.40f && c.g < 0.62f && c.b > 0.88f)
                {
                    _fogAccentTexts.Add(tmp);
                    continue;
                }
                // Яркая бирюзовая или акцентная надпись
                bool isCyanAccent = (c.g > 0.78f && c.b > 0.85f && c.r < 0.3f) ||
                                    (c.b > 0.88f && c.g > 0.65f && c.r < 0.35f);
                // Приглушённый серо-синий вторичный текст
                bool isMuted = c.r < 0.68f && c.g < 0.72f && c.b < 0.80f;
                // Белый или яркий основной текст
                bool isBright = c.r > 0.78f && c.g > 0.80f && c.b > 0.80f;

                if (isCyanAccent) _accentTexts.Add(tmp);
                else if (isMuted && !isBright) _secondaryTexts.Add(tmp);
                else if (isBright) _primaryTexts.Add(tmp);
            }
        }

        public void ApplyTheme(ThemeType theme)
        {
            EnsurePalettes();
            CaptureSceneBaseline();

            var palette = GetPalette(theme);
            CurrentPalette = palette;

            bool isCyber = theme == ThemeType.Cyber;

            // 1. Камера и фон (с поддержкой обоев темы, например Liquid Glass)
            if (_mainCamera != null) _mainCamera.backgroundColor = palette.Background;
            if (_canvasBackground != null)
            {
                if (palette.BackgroundWallpaper != null)
                {
                    _canvasBackground.sprite = palette.BackgroundWallpaper;
                    _canvasBackground.type = Image.Type.Simple;
                    _canvasBackground.preserveAspect = false;
                    _canvasBackground.color = Color.white;
                }
                else
                {
                    _canvasBackground.sprite = null;
                    _canvasBackground.color = palette.Background;
                }
            }

            // 2. Панели и полосы
            ApplySpriteSet(_deckPanelImages, palette.PanelDeck, isCyber);
            ApplySpriteSet(_panelImages, palette.PanelModal, isCyber);
            ApplySpriteSet(_dangerPanelImages, palette.PanelDanger, isCyber);
            ApplySpriteSet(_buttonNormalImages, palette.ButtonNormal, isCyber);
            ApplySpriteSet(_buttonAccentImages, palette.ButtonAccent, isCyber);
            ApplySpriteSet(_buttonDangerImages, palette.ButtonDanger, isCyber);
            ApplySpriteSet(_slotCounterImages, palette.SlotCounter, isCyber);
            ApplySpriteSet(_slotInsetImages, palette.SlotInset, isCyber);
            ApplySpriteSet(_slotMiniImages, palette.SlotMini, isCyber);

            foreach (var img in _solidBarImages)
            {
                if (img == null) continue;
                img.color = img.name == "TopMenuBar" ? palette.TopBar : palette.BottomBar;
            }
            foreach (var img in _backdropImages)
            {
                if (img == null) continue;
                if (isCyber && _origImgColors.TryGetValue(img, out var oc)) img.color = oc;
                else img.color = img.name == "BonusDropdownBlocker"
                    ? new Color(palette.ModalBackdrop.r, palette.ModalBackdrop.g, palette.ModalBackdrop.b, 0.55f)
                    : palette.ModalBackdrop;
            }
            foreach (var img in _surfaceLowestImages)
            {
                if (img == null) continue;
                img.color = isCyber && _origImgColors.TryGetValue(img, out var oc) ? oc : palette.SurfaceLowest;
            }
            foreach (var img in _surfaceLowImages)
            {
                if (img == null) continue;
                img.color = isCyber && _origImgColors.TryGetValue(img, out var oc) ? oc : palette.SurfaceLow;
            }
            foreach (var img in _surfaceHighImages)
            {
                if (img == null) continue;
                img.color = isCyber && _origImgColors.TryGetValue(img, out var oc) ? oc : palette.SurfaceHigh;
            }
            foreach (var img in _outlineImages)
            {
                if (img == null) continue;
                img.color = isCyber && _origImgColors.TryGetValue(img, out var oc) ? oc : palette.Outline;
            }
            foreach (var img in _badgePillImages)
            {
                if (img == null) continue;
                if (isCyber && _origImgColors.TryGetValue(img, out var oc)) img.color = oc;
                else img.color = palette.AccentSoft;
            }
            foreach (var img in _accentImages)
            {
                if (img == null) continue;
                if (isCyber && _origImgColors.TryGetValue(img, out var oc))
                {
                    img.color = oc;
                    img.GetComponent<CyberPulseDot>()?.SetBaseColor(oc);
                }
                else
                {
                    float a = _origImgColors.TryGetValue(img, out var origC) ? origC.a : 1f;
                    Color nc = new Color(palette.Accent.r, palette.Accent.g, palette.Accent.b, a);
                    img.color = nc;
                    img.GetComponent<CyberPulseDot>()?.SetBaseColor(nc);
                }
            }
            foreach (var img in _sliderTrackImages)
            {
                if (img == null) continue;
                img.color = isCyber && _origImgColors.TryGetValue(img, out var oc) ? oc : palette.SliderTrack;
            }
            foreach (var img in _sliderFillImages)
            {
                if (img == null) continue;
                img.color = isCyber && _origImgColors.TryGetValue(img, out var oc) ? oc : palette.Accent;
            }
            foreach (var img in _sliderHandleImages)
            {
                if (img == null) continue;
                img.color = isCyber && _origImgColors.TryGetValue(img, out var oc) ? oc : palette.Accent;
            }
            foreach (var img in _toggleBgImages)
            {
                if (img == null) continue;
                img.color = palette.ToggleBg;
                var ol = img.GetComponent<Outline>();
                if (ol != null)
                {
                    ol.effectColor = palette.IsLightTheme
                        ? new Color(0.25f, 0.25f, 0.25f, 0.95f)
                        : new Color(palette.Outline.r, palette.Outline.g, palette.Outline.b, 0.9f);
                }
            }
            foreach (var img in _toggleCheckImages)
            {
                if (img == null) continue;
                img.color = palette.Accent;
            }
            foreach (var img in _iconTintImages)
            {
                if (img == null) continue;
                if (isCyber && _origImgColors.TryGetValue(img, out var oc)) img.color = oc;
                else img.color = palette.IsLightTheme ? palette.TextPrimary : palette.TextPrimary;
            }
            foreach (var img in _counterIconImages)
            {
                if (img == null) continue;
                if (isCyber && _origImgColors.TryGetValue(img, out var oc)) img.color = oc;
                else if (palette.ClassicRedCounters) img.color = palette.TextCounterMines;
                else img.color = IsInside(img.transform, "MineBay") ? palette.TextCounterMines : palette.TextCounterTimer;
            }

            // 3. Тексты
            ApplyTextSet(_primaryTexts, palette.TextPrimary, isCyber);
            ApplyTextSet(_secondaryTexts, palette.TextSecondary, isCyber);
            ApplyTextSet(_accentTexts, palette.Accent, isCyber);
            ApplyTextSet(_onAccentTexts, palette.TextOnAccent, isCyber);
            ApplyTextSet(_onDangerTexts, palette.TextOnDanger, isCyber);
            ApplyTextSet(_counterMineTexts, palette.TextCounterMines, isCyber);
            ApplyTextSet(_counterTimerTexts, palette.TextCounterTimer, isCyber);
            ApplyTextSet(_fogAccentTexts, palette.IsLightTheme ? new Color(109f / 255f, 40f / 255f, 217f / 255f) : new Color(192f / 255f, 132f / 255f, 252f / 255f), isCyber);

            // 4. Клетки поля и смайлики
            if (_boardGridView != null)
            {
                _boardGridView.ApplyThemePalette(palette);
            }
            if (_statusFaceButton != null)
            {
                _statusFaceButton.ApplyThemeSprites(palette.FaceNormal, palette.FaceAlert, palette.FaceWin, palette.FaceDefeat);
            }

            // 5. Компоненты с динамическим визуальным состоянием
            if (_topMenuBar != null)
            {
                _topMenuBar.ApplyTheme(palette);
            }
            if (_headerStatusView != null)
            {
                _headerStatusView.ApplyTheme(palette);
            }
            if (_settingsModal != null)
            {
                _settingsModal.ApplyTheme(palette);
            }
            if (_leaderboardsModal != null)
            {
                _leaderboardsModal.ApplyTheme(palette);
            }
            if (_helpAboutModal != null)
            {
                _helpAboutModal.ApplyTheme(palette);
            }

            // 6. Новогодний декор и слой инея
            if (_christmasObjects != null)
            {
                for (int i = 0; i < _christmasObjects.Length; i++)
                {
                    if (_christmasObjects[i] != null)
                    {
                        _christmasObjects[i].SetActive(palette.UseChristmasDecorations);
                    }
                }
            }
        }

        private void ApplySpriteSet(HashSet<Image> images, Sprite themeSprite, bool isCyber)
        {
            foreach (var img in images)
            {
                if (img == null) continue;
                if (isCyber)
                {
                    if (_origSprites.TryGetValue(img, out var os)) img.sprite = os;
                    if (_origImgTypes.TryGetValue(img, out var ot)) img.type = ot;
                    if (_origImgColors.TryGetValue(img, out var oc)) img.color = oc;
                }
                else
                {
                    if (themeSprite != null)
                    {
                        img.sprite = themeSprite;
                        img.type = Image.Type.Sliced;
                        img.color = Color.white;
                    }
                }
            }
        }

        private void ApplyTextSet(HashSet<TextMeshProUGUI> texts, Color targetColor, bool isCyber)
        {
            foreach (var tmp in texts)
            {
                if (tmp == null) continue;
                if (isCyber && _origTxtColors.TryGetValue(tmp, out var oc)) tmp.color = oc;
                else tmp.color = targetColor;
            }
        }
    }
}
