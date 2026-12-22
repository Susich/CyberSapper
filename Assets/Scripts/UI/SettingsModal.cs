using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Minesweeper.Core;
using Minesweeper.Audio;

namespace Minesweeper.UI
{
    public class SettingsModal : MonoBehaviour
    {
        [Header("Modal Root")]
        [SerializeField] private GameObject _panel;

        [Header("Preset Buttons")]
        [SerializeField] private Button _btnBeginner;
        [SerializeField] private Button _btnIntermediate;
        [SerializeField] private Button _btnExpert;
        [SerializeField] private Button _btnCustom;

        [Header("Preset Radio / Status Indicators")]
        [SerializeField] private Image _indicatorBeginner;
        [SerializeField] private Image _indicatorIntermediate;
        [SerializeField] private Image _indicatorExpert;
        [SerializeField] private Image _indicatorCustom;

        [Header("Custom Steppers")]
        [SerializeField] private GameObject _customContainer;
        [SerializeField] private TMP_InputField _widthInput;
        [SerializeField] private Button _widthMinus;
        [SerializeField] private Button _widthPlus;
        [SerializeField] private Slider _widthSlider;

        [SerializeField] private TMP_InputField _heightInput;
        [SerializeField] private Button _heightMinus;
        [SerializeField] private Button _heightPlus;
        [SerializeField] private Slider _heightSlider;

        [SerializeField] private TMP_InputField _minesInput;
        [SerializeField] private Button _minesMinus;
        [SerializeField] private Button _minesPlus;
        [SerializeField] private Slider _minesSlider;
        [SerializeField] private TextMeshProUGUI _minesRangeText;

        [Header("Tactical Density & Summary")]
        [SerializeField] private TextMeshProUGUI _densityText;
        [SerializeField] private TextMeshProUGUI _densityStatusBadge;
        [SerializeField] private TextMeshProUGUI _totalCellsText;

        [Header("Audio Settings")]
        [SerializeField] private Slider _volumeSlider;
        // Устаревшая ссылка из сцены: звук управляется кнопкой динамика на верхней
        // панели, поэтому дублирующий флажок удаляется из модального окна настроек во время выполнения.
        [SerializeField, HideInInspector] private Toggle _muteToggle;
        [SerializeField] private Toggle _timerTickToggle;

        [Header("Game Modes (Sprint 2)")]
        [SerializeField] private Toggle _livesToggle;
        [SerializeField] private GameObject _livesStepperContainer;
        [SerializeField] private Button _livesMinusBtn;
        [SerializeField] private Button _livesPlusBtn;
        [SerializeField] private TextMeshProUGUI _livesCountText;
        [SerializeField] private Toggle _bonusesToggle;
        [SerializeField] private Button _btnBonusDropdown;
        [SerializeField] private TextMeshProUGUI _bonusDropdownLabel;
        [SerializeField] private Toggle _rescueToggle;
        [SerializeField] private TextMeshProUGUI _rescueHintText;
        [SerializeField] private Toggle _fogToggle;
        [SerializeField] private GameObject _fogStepperContainer;
        [SerializeField] private Button _fogMinusBtn;
        [SerializeField] private Button _fogPlusBtn;
        [SerializeField] private TextMeshProUGUI _fogSecondsText;
        [SerializeField] private TextMeshProUGUI _modeSummaryText;

        [Header("Bonus Pool Dropdown Popup")]
        [SerializeField] private GameObject _bonusDropdownBlocker;
        [SerializeField] private GameObject _bonusDropdownPanel;
        [SerializeField] private Button _btnBonusBlockerClose;
        [SerializeField] private Button _btnBonusSelectAll;
        [SerializeField] private Button _btnBonusClearAll;
        [SerializeField] private Button _btnBonusDropdownDone;
        [SerializeField] private Toggle _bonusExtraLifeToggle;
        [SerializeField] private Toggle _bonusShieldToggle;
        [SerializeField] private Toggle _bonusAreaRevealToggle;
        [SerializeField] private Toggle _bonusMineRadarToggle;
        [SerializeField] private Toggle _bonusScannerToggle;
        [SerializeField] private Toggle _bonusExitCompassToggle;
        [SerializeField] private Toggle _bonusFreeHintToggle;

        [Header("Modal Actions")]
        [SerializeField] private Button _okButton;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _headerCloseButton;

        [Header("Settings Navigation Tabs")]
        [SerializeField] private Button _tabBoardBtn;
        [SerializeField] private Button _tabModesBtn;
        [SerializeField] private Button _tabAppearanceBtn;
        [SerializeField] private Image _tabBoardBg;
        [SerializeField] private Image _tabModesBg;
        [SerializeField] private Image _tabAppearanceBg;
        [SerializeField] private TextMeshProUGUI _tabBoardLabel;
        [SerializeField] private TextMeshProUGUI _tabModesLabel;
        [SerializeField] private TextMeshProUGUI _tabAppearanceLabel;
        [SerializeField] private GameObject _boardTabContent;
        [SerializeField] private GameObject _modesTabContent;
        [SerializeField] private GameObject _appearanceTabContent;

        [Header("Theme Selector")]
        [SerializeField] private Button _btnThemeCyber;
        [SerializeField] private Button _btnThemeClassic;
        [SerializeField] private Button _btnThemeChristmas;
        [SerializeField] private Button _btnThemeGlass;
        [SerializeField] private Image _indicatorThemeCyber;
        [SerializeField] private Image _indicatorThemeClassic;
        [SerializeField] private Image _indicatorThemeChristmas;
        [SerializeField] private Image _indicatorThemeGlass;

        [Header("Preset Card Sprites")]
        public Sprite ActiveCardSprite;
        public Sprite NormalCardSprite;

        private DifficultyLevel _selectedLevel = DifficultyLevel.Beginner;
        private ThemeType _selectedTheme = ThemeType.Cyber;
        private ThemeType _initialTheme = ThemeType.Cyber;
        private int _activeSettingsTab = 0;
        private Sprite _cyberActiveCardSprite;
        private Sprite _cyberNormalCardSprite;
        private int _customW = 16;
        private int _customH = 16;
        private int _customM = 40;
        private bool _livesEnabled = false;
        private int _startingLives = 3;
        private bool _bonusesEnabled = false;
        private bool _rescueModeEnabled = false;
        private int _enabledBonusesMask = (int)BonusMask.All;
        private bool _fogOfWarEnabled = false;
        private int _fogFadeSeconds = GameModeOptions.DefaultFogFadeSeconds;
        private bool _pausedByModal;

        private static readonly Color ColorActiveBorder = new Color(0f, 242f / 255f, 254f / 255f, 1f);
        private static readonly Color ColorInactiveBorder = new Color(38f / 255f, 49f / 255f, 68f / 255f, 1f);
        private static readonly Color ColorActiveBg = new Color(17f / 255f, 23f / 255f, 36f / 255f, 1f);
        private static readonly Color ColorInactiveBg = new Color(13f / 255f, 17f / 255f, 26f / 255f, 1f);

        private void Awake()
        {
            // Переключатель звука дублирует кнопку динамика на верхней панели; в блоке
            // аудио остаётся только опция тиканья таймера.
            if (_muteToggle != null)
            {
                _muteToggle.onValueChanged.RemoveAllListeners();
                _muteToggle.gameObject.SetActive(false);
                Destroy(_muteToggle.gameObject);
                _muteToggle = null;
            }

            if (_btnBeginner != null) _btnBeginner.onClick.AddListener(() => SelectDifficulty(DifficultyLevel.Beginner));
            if (_btnIntermediate != null) _btnIntermediate.onClick.AddListener(() => SelectDifficulty(DifficultyLevel.Intermediate));
            if (_btnExpert != null) _btnExpert.onClick.AddListener(() => SelectDifficulty(DifficultyLevel.Expert));
            if (_btnCustom != null) _btnCustom.onClick.AddListener(() => SelectDifficulty(DifficultyLevel.Custom));

            if (_tabBoardBtn != null) _tabBoardBtn.onClick.AddListener(() => SwitchSettingsTab(0));
            if (_tabModesBtn != null) _tabModesBtn.onClick.AddListener(() => SwitchSettingsTab(1));
            if (_tabAppearanceBtn != null) _tabAppearanceBtn.onClick.AddListener(() => SwitchSettingsTab(2));

            if (_btnThemeCyber != null) _btnThemeCyber.onClick.AddListener(() => SelectTheme(ThemeType.Cyber));
            if (_btnThemeClassic != null) _btnThemeClassic.onClick.AddListener(() => SelectTheme(ThemeType.Classic));
            if (_btnThemeChristmas != null) _btnThemeChristmas.onClick.AddListener(() => SelectTheme(ThemeType.MerryChristmas));
            if (_btnThemeGlass != null) _btnThemeGlass.onClick.AddListener(() => SelectTheme(ThemeType.LiquidGlass));

            if (_widthMinus != null) _widthMinus.onClick.AddListener(() => AdjustWidth(-1));
            if (_widthPlus != null) _widthPlus.onClick.AddListener(() => AdjustWidth(1));
            if (_widthSlider != null) _widthSlider.onValueChanged.AddListener(val => SetWidth((int)val));
            if (_widthInput != null) _widthInput.onEndEdit.AddListener(OnWidthTyped);

            if (_heightMinus != null) _heightMinus.onClick.AddListener(() => AdjustHeight(-1));
            if (_heightPlus != null) _heightPlus.onClick.AddListener(() => AdjustHeight(1));
            if (_heightSlider != null) _heightSlider.onValueChanged.AddListener(val => SetHeight((int)val));
            if (_heightInput != null) _heightInput.onEndEdit.AddListener(OnHeightTyped);

            if (_minesMinus != null) _minesMinus.onClick.AddListener(() => AdjustMines(-5));
            if (_minesPlus != null) _minesPlus.onClick.AddListener(() => AdjustMines(5));
            if (_minesSlider != null) _minesSlider.onValueChanged.AddListener(val => SetMines((int)val));
            if (_minesInput != null) _minesInput.onEndEdit.AddListener(OnMinesTyped);

            if (_volumeSlider != null) _volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            if (_timerTickToggle != null) _timerTickToggle.onValueChanged.AddListener(OnTimerTickChanged);

            if (_livesToggle != null) _livesToggle.onValueChanged.AddListener(val => { _livesEnabled = val; UpdateModeUI(); });
            if (_livesMinusBtn != null) _livesMinusBtn.onClick.AddListener(() => AdjustStartingLives(-1));
            if (_livesPlusBtn != null) _livesPlusBtn.onClick.AddListener(() => AdjustStartingLives(1));
            if (_bonusesToggle != null) _bonusesToggle.onValueChanged.AddListener(val => { _bonusesEnabled = val; if (!val) CloseBonusDropdown(); UpdateModeUI(); });
            if (_rescueToggle != null) _rescueToggle.onValueChanged.AddListener(val => { _rescueModeEnabled = val; UpdateModeUI(); });
            if (_fogToggle != null) _fogToggle.onValueChanged.AddListener(val => { _fogOfWarEnabled = val; UpdateModeUI(); });
            if (_fogMinusBtn != null) _fogMinusBtn.onClick.AddListener(() => AdjustFogFadeSeconds(-1));
            if (_fogPlusBtn != null) _fogPlusBtn.onClick.AddListener(() => AdjustFogFadeSeconds(1));
            if (_btnBonusDropdown != null) _btnBonusDropdown.onClick.AddListener(ToggleBonusDropdown);
            if (_btnBonusBlockerClose != null) _btnBonusBlockerClose.onClick.AddListener(CloseBonusDropdown);
            if (_btnBonusDropdownDone != null) _btnBonusDropdownDone.onClick.AddListener(CloseBonusDropdown);
            if (_btnBonusSelectAll != null) _btnBonusSelectAll.onClick.AddListener(() => { _enabledBonusesMask |= GetApplicableBonusMask(); SyncBonusCheckboxes(); UpdateModeUI(); });
            if (_btnBonusClearAll != null) _btnBonusClearAll.onClick.AddListener(() => { _enabledBonusesMask = (int)BonusMask.None; SyncBonusCheckboxes(); UpdateModeUI(); });

            BindBonusToggle(_bonusExtraLifeToggle, BonusMask.ExtraLife, () => _livesEnabled);
            BindBonusToggle(_bonusShieldToggle, BonusMask.Shield, () => !_livesEnabled);
            BindBonusToggle(_bonusAreaRevealToggle, BonusMask.AreaReveal, () => true);
            BindBonusToggle(_bonusMineRadarToggle, BonusMask.MineRadar, () => true);
            BindBonusToggle(_bonusScannerToggle, BonusMask.Scanner, () => true);
            BindBonusToggle(_bonusExitCompassToggle, BonusMask.ExitCompass, () => _rescueModeEnabled);
            BindBonusToggle(_bonusFreeHintToggle, BonusMask.FreeHint, () => true);

            if (_okButton != null) _okButton.onClick.AddListener(ApplyAndClose);
            if (_cancelButton != null) _cancelButton.onClick.AddListener(Hide);
            if (_closeButton != null) _closeButton.onClick.AddListener(Hide);
            if (_headerCloseButton != null && _headerCloseButton != _closeButton)
            {
                _headerCloseButton.onClick.AddListener(Hide);
            }
        }

        public bool IsOpen => _panel != null ? _panel.activeSelf : gameObject.activeSelf;

        private void Start()
        {
            Hide();
        }

        public void Show()
        {
            if (_panel == null) _panel = gameObject;
            bool wasOpen = _panel.activeSelf;
            _panel.SetActive(true);

            if (!wasOpen && GameController.Instance != null)
            {
                _pausedByModal = GameController.Instance.PauseForModal();

                var diff = GameController.Instance.CurrentDifficulty;
                _selectedLevel = diff != null ? diff.Level : DifficultyLevel.Intermediate;
                _customW = GameController.Instance.Settings.CustomWidth;
                _customH = GameController.Instance.Settings.CustomHeight;
                _customM = GameController.Instance.Settings.CustomMines;

                if (_volumeSlider != null) _volumeSlider.value = GameController.Instance.Settings.SoundVolume;
                if (_timerTickToggle != null) _timerTickToggle.isOn = GameController.Instance.Settings.TimerTickEnabled;

                _livesEnabled = GameController.Instance.Settings.LivesEnabled;
                _startingLives = Mathf.Clamp(GameController.Instance.Settings.StartingLives, GameModeOptions.MinStartingLives, GameModeOptions.MaxLives);
                _bonusesEnabled = GameController.Instance.Settings.BonusesEnabled;
                _rescueModeEnabled = GameController.Instance.Settings.RescueModeEnabled;
                _enabledBonusesMask = GameController.Instance.Settings.EnabledBonusesMask;
                _fogOfWarEnabled = GameController.Instance.Settings.FogOfWarEnabled;
                _fogFadeSeconds = Mathf.Clamp(
                    GameController.Instance.Settings.FogFadeSeconds,
                    GameModeOptions.MinFogFadeSeconds,
                    GameModeOptions.MaxFogFadeSeconds);

                _initialTheme = GameController.Instance.CurrentTheme;
                _selectedTheme = _initialTheme;

                if (_livesToggle != null) _livesToggle.SetIsOnWithoutNotify(_livesEnabled);
                if (_bonusesToggle != null) _bonusesToggle.SetIsOnWithoutNotify(_bonusesEnabled);
                if (_rescueToggle != null) _rescueToggle.SetIsOnWithoutNotify(_rescueModeEnabled);
                if (_fogToggle != null) _fogToggle.SetIsOnWithoutNotify(_fogOfWarEnabled);
                SyncBonusCheckboxes();
            }

            CloseBonusDropdown();
            SwitchSettingsTab(_activeSettingsTab);
            UpdateUI();
            UpdateModeUI();
        }

        public void SwitchSettingsTab(int tabIndex)
        {
            _activeSettingsTab = Mathf.Clamp(tabIndex, 0, 2);
            if (_boardTabContent != null) _boardTabContent.SetActive(_activeSettingsTab == 0);
            if (_modesTabContent != null) _modesTabContent.SetActive(_activeSettingsTab == 1);
            if (_appearanceTabContent != null) _appearanceTabContent.SetActive(_activeSettingsTab == 2);

            UpdateSettingsTabVisual(_tabBoardBg, _tabBoardLabel, _activeSettingsTab == 0);
            UpdateSettingsTabVisual(_tabModesBg, _tabModesLabel, _activeSettingsTab == 1);
            UpdateSettingsTabVisual(_tabAppearanceBg, _tabAppearanceLabel, _activeSettingsTab == 2);
        }

        private void UpdateSettingsTabVisual(Image bg, TextMeshProUGUI label, bool active)
        {
            var pal = ThemeManager.CurrentPalette;
            if (bg != null)
            {
                if (active)
                {
                    if (pal != null && pal.TabActive != null && pal.Type == ThemeType.LiquidGlass)
                    {
                        bg.sprite = pal.TabActive;
                        bg.type = Image.Type.Sliced;
                        bg.color = Color.white;
                    }
                    else
                    {
                        bg.sprite = null;
                        bg.color = pal != null ? pal.TabActiveFallback : new Color(0f, 242f / 255f, 254f / 255f, 0.22f);
                    }
                }
                else
                {
                    bg.sprite = null;
                    bg.color = new Color(1f, 1f, 1f, 0f);
                }
            }
            if (label != null)
            {
                if (pal != null)
                {
                    label.color = active
                        ? (pal.IsLightTheme ? pal.TextPrimary : pal.Accent)
                        : pal.TextSecondary;
                }
                else
                {
                    label.color = active ? ColorActiveBorder : new Color(146f / 255f, 157f / 255f, 178f / 255f);
                }
            }
        }

        private int GetApplicableBonusMask()
        {
            var mask = BonusMask.AreaReveal | BonusMask.MineRadar | BonusMask.Scanner | BonusMask.FreeHint;
            mask |= _livesEnabled ? BonusMask.ExtraLife : BonusMask.Shield;
            if (_rescueModeEnabled) mask |= BonusMask.ExitCompass;
            return (int)mask;
        }

        private void BindBonusToggle(Toggle tgl, BonusMask bit, System.Func<bool> isApplicable)
        {
            if (tgl == null) return;
            tgl.onValueChanged.AddListener(isOn =>
            {
                if (isApplicable != null && !isApplicable())
                {
                    tgl.SetIsOnWithoutNotify(false);
                    return;
                }
                if (isOn) _enabledBonusesMask |= (int)bit;
                else _enabledBonusesMask &= ~(int)bit;
                UpdateModeUI();
            });
        }

        private void SyncBonusCheckboxes()
        {
            SetBonusToggleState(_bonusExtraLifeToggle, BonusMask.ExtraLife, _livesEnabled);
            SetBonusToggleState(_bonusShieldToggle, BonusMask.Shield, !_livesEnabled);
            SetBonusToggleState(_bonusAreaRevealToggle, BonusMask.AreaReveal, true);
            SetBonusToggleState(_bonusMineRadarToggle, BonusMask.MineRadar, true);
            SetBonusToggleState(_bonusScannerToggle, BonusMask.Scanner, true);
            SetBonusToggleState(_bonusExitCompassToggle, BonusMask.ExitCompass, _rescueModeEnabled);
            SetBonusToggleState(_bonusFreeHintToggle, BonusMask.FreeHint, true);
        }

        private void SetBonusToggleState(Toggle tgl, BonusMask bit, bool applicable)
        {
            if (tgl == null) return;
            tgl.interactable = applicable;
            tgl.SetIsOnWithoutNotify(applicable && (_enabledBonusesMask & (int)bit) != 0);
            var cg = tgl.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = applicable ? 1f : 0.4f;
                cg.blocksRaycasts = applicable;
            }
        }

        private void ToggleBonusDropdown()
        {
            if (_bonusDropdownPanel == null) return;
            bool next = !_bonusDropdownPanel.activeSelf;
            if (next)
            {
                SyncBonusCheckboxes();
                if (_bonusDropdownBlocker != null) _bonusDropdownBlocker.SetActive(true);
                _bonusDropdownPanel.SetActive(true);
                _bonusDropdownBlocker?.transform.SetAsLastSibling();
                _bonusDropdownPanel.transform.SetAsLastSibling();
            }
            else
            {
                CloseBonusDropdown();
            }
        }

        public void CloseBonusDropdown()
        {
            if (_bonusDropdownPanel != null) _bonusDropdownPanel.SetActive(false);
            if (_bonusDropdownBlocker != null) _bonusDropdownBlocker.SetActive(false);
        }

        private void AdjustStartingLives(int delta)
        {
            _startingLives = Mathf.Clamp(_startingLives + delta, GameModeOptions.MinStartingLives, GameModeOptions.MaxLives);
            UpdateModeUI();
        }

        private void AdjustFogFadeSeconds(int delta)
        {
            _fogFadeSeconds = Mathf.Clamp(_fogFadeSeconds + delta, GameModeOptions.MinFogFadeSeconds, GameModeOptions.MaxFogFadeSeconds);
            UpdateModeUI();
        }

        private void UpdateModeUI()
        {
            if (_livesCountText != null)
            {
                _livesCountText.text = _startingLives.ToString();
            }
            if (_livesMinusBtn != null) _livesMinusBtn.interactable = _livesEnabled && _startingLives > GameModeOptions.MinStartingLives;
            if (_livesPlusBtn != null) _livesPlusBtn.interactable = _livesEnabled && _startingLives < GameModeOptions.MaxLives;
            if (_livesStepperContainer != null)
            {
                var cg = _livesStepperContainer.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = _livesEnabled ? 1f : 0.4f;
            }

            if (_fogSecondsText != null)
            {
                _fogSecondsText.text = $"{_fogFadeSeconds}с";
            }
            if (_fogMinusBtn != null) _fogMinusBtn.interactable = _fogOfWarEnabled && _fogFadeSeconds > GameModeOptions.MinFogFadeSeconds;
            if (_fogPlusBtn != null) _fogPlusBtn.interactable = _fogOfWarEnabled && _fogFadeSeconds < GameModeOptions.MaxFogFadeSeconds;
            if (_fogStepperContainer != null)
            {
                var cg = _fogStepperContainer.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = _fogOfWarEnabled ? 1f : 0.4f;
            }

            if (_btnBonusDropdown != null)
            {
                _btnBonusDropdown.interactable = _bonusesEnabled;
                var cg = _btnBonusDropdown.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = _bonusesEnabled ? 1f : 0.45f;
            }

            // Собираем список реально активных бонусов для текущего сочетания режимов
            var activeNames = new System.Collections.Generic.List<string>();
            int totalApplicable = 0;
            void Check(BonusMask bit, string label, bool applicable)
            {
                if (!applicable) return;
                totalApplicable++;
                if ((_enabledBonusesMask & (int)bit) != 0)
                    activeNames.Add(label);
            }

            Check(BonusMask.ExtraLife, "жизнь", _livesEnabled);
            Check(BonusMask.Shield, "щит", !_livesEnabled);
            Check(BonusMask.AreaReveal, "импульс 3×3", true);
            Check(BonusMask.MineRadar, "радар", true);
            Check(BonusMask.Scanner, "лупа", true);
            Check(BonusMask.ExitCompass, "компас", _rescueModeEnabled);
            Check(BonusMask.FreeHint, "подсказка", true);

            if (_bonusDropdownLabel != null)
            {
                _bonusDropdownLabel.text = $"Пул ({activeNames.Count}/{totalApplicable})";
            }

            SyncBonusCheckboxes();

            if (_rescueHintText != null)
            {
                var pal = ThemeManager.CurrentPalette;
                _rescueHintText.text = _rescueModeEnabled ? "Выход спрятан в дальней зоне" : "Найди скрытый выход на поле";
                _rescueHintText.color = _rescueModeEnabled
                    ? (pal != null ? pal.StatusVictory : new Color(52f / 255f, 211f / 255f, 153f / 255f))
                    : (pal != null ? pal.TextSecondary : new Color(146f / 255f, 157f / 255f, 178f / 255f));
            }

            if (_modeSummaryText != null)
            {
                string bonusSummary;
                if (!_bonusesEnabled)
                {
                    bonusSummary = "Бонусы выключены";
                }
                else if (activeNames.Count == 0)
                {
                    bonusSummary = "Не выбрано ни одного бонуса";
                }
                else
                {
                    bonusSummary = "В пуле: " + string.Join(", ", activeNames);
                }

                if (_fogOfWarEnabled)
                {
                    _modeSummaryText.text = $"Туман войны: {_fogFadeSeconds}с • {bonusSummary}";
                }
                else
                {
                    _modeSummaryText.text = bonusSummary;
                }
            }
        }

        /// <summary>Открывает диалог с выбранным пресетом «Особые параметры».</summary>
        public void ShowCustom()
        {
            Show();
            SwitchSettingsTab(0);
            SelectDifficulty(DifficultyLevel.Custom);
        }

        public void ApplyTheme(ThemePalette palette)
        {
            if (palette == null) return;
            if (_cyberActiveCardSprite == null) _cyberActiveCardSprite = ActiveCardSprite;
            if (_cyberNormalCardSprite == null) _cyberNormalCardSprite = NormalCardSprite;

            if (palette.Type == ThemeType.Cyber)
            {
                ActiveCardSprite = _cyberActiveCardSprite;
                NormalCardSprite = _cyberNormalCardSprite;
            }
            else
            {
                if (palette.CardActive != null) ActiveCardSprite = palette.CardActive;
                if (palette.ButtonNormal != null) NormalCardSprite = palette.ButtonNormal;
            }

            _selectedTheme = palette.Type;
            UpdateSettingsTabVisual(_tabBoardBg, _tabBoardLabel, _activeSettingsTab == 0);
            UpdateSettingsTabVisual(_tabModesBg, _tabModesLabel, _activeSettingsTab == 1);
            UpdateSettingsTabVisual(_tabAppearanceBg, _tabAppearanceLabel, _activeSettingsTab == 2);
            UpdateUI();
            UpdateModeUI();
        }

        private void SelectTheme(ThemeType theme)
        {
            _selectedTheme = theme;
            if (GameController.Instance != null)
            {
                GameController.Instance.PreviewTheme(theme);
            }
            else if (ThemeManager.Instance != null)
            {
                ThemeManager.Instance.ApplyTheme(theme);
            }
            UpdateUI();
        }

        public void Hide()
        {
            CloseBonusDropdown();
            if (_panel == null) _panel = gameObject;
            bool wasOpen = _panel.activeSelf;
            _panel.SetActive(false);

            if (wasOpen && _selectedTheme != _initialTheme)
            {
                _selectedTheme = _initialTheme;
                if (GameController.Instance != null)
                {
                    GameController.Instance.PreviewTheme(_initialTheme);
                }
            }

            if (_pausedByModal)
            {
                _pausedByModal = false;
                if (GameController.Instance != null)
                {
                    GameController.Instance.ResumeAfterModal(true);
                }
            }
        }

        private void SelectDifficulty(DifficultyLevel level)
        {
            _selectedLevel = level;
            UpdateUI();
        }

        /// <summary>
        /// Копирует значения текущего выбранного пресета в редактор особых параметров,
        /// чтобы нажатие +/− сразу после выбора пресета начиналось с того, что видит игрок,
        /// а не возвращалось к устаревшим особым значениям (issue #5).
        /// </summary>
        private void BeginCustomAdjustment()
        {
            if (_selectedLevel == DifficultyLevel.Custom) return;

            GetDisplayedParameters(out _customW, out _customH, out _customM);
            _selectedLevel = DifficultyLevel.Custom;
        }

        private void AdjustWidth(int delta)
        {
            BeginCustomAdjustment();
            _customW += delta;
            GameDifficulty.ValidateCustom(ref _customW, ref _customH, ref _customM);
            UpdateUI();
        }

        private void SetWidth(int val)
        {
            BeginCustomAdjustment();
            _customW = val;
            GameDifficulty.ValidateCustom(ref _customW, ref _customH, ref _customM);
            UpdateUI();
        }

        private void AdjustHeight(int delta)
        {
            BeginCustomAdjustment();
            _customH += delta;
            GameDifficulty.ValidateCustom(ref _customW, ref _customH, ref _customM);
            UpdateUI();
        }

        private void SetHeight(int val)
        {
            BeginCustomAdjustment();
            _customH = val;
            GameDifficulty.ValidateCustom(ref _customW, ref _customH, ref _customM);
            UpdateUI();
        }

        private void AdjustMines(int delta)
        {
            BeginCustomAdjustment();
            _customM += delta;
            GameDifficulty.ValidateCustom(ref _customW, ref _customH, ref _customM);
            UpdateUI();
        }

        private void SetMines(int val)
        {
            BeginCustomAdjustment();
            _customM = val;
            GameDifficulty.ValidateCustom(ref _customW, ref _customH, ref _customM);
            UpdateUI();
        }

        // --- Введённые значения (SRS UI-012: поля ввода высоты, ширины и количества мин) ---
        private void OnWidthTyped(string value)
        {
            if (int.TryParse(value, out int parsed)) SetWidth(parsed);
            else UpdateUI();
        }

        private void OnHeightTyped(string value)
        {
            if (int.TryParse(value, out int parsed)) SetHeight(parsed);
            else UpdateUI();
        }

        private void OnMinesTyped(string value)
        {
            if (int.TryParse(value, out int parsed)) SetMines(parsed);
            else UpdateUI();
        }

        private void OnVolumeChanged(float val)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetVolume(val);
            }
            if (GameController.Instance != null)
            {
                GameController.Instance.Settings.SoundVolume = val;
                GameController.Instance.SaveMgr.SaveSettings(GameController.Instance.Settings);
            }
        }

        private void OnTimerTickChanged(bool enabled)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetTimerTickEnabled(enabled);
            }
            if (GameController.Instance != null)
            {
                GameController.Instance.Settings.TimerTickEnabled = enabled;
                GameController.Instance.SaveMgr.SaveSettings(GameController.Instance.Settings);
            }
        }

        private void GetDisplayedParameters(out int width, out int height, out int mines)
        {
            switch (_selectedLevel)
            {
                case DifficultyLevel.Beginner:
                    width = 9; height = 9; mines = 10;
                    break;
                case DifficultyLevel.Intermediate:
                    width = 16; height = 16; mines = 40;
                    break;
                case DifficultyLevel.Expert:
                    width = 30; height = 16; mines = 99;
                    break;
                default:
                    width = _customW; height = _customH; mines = _customM;
                    break;
            }
        }

        private void UpdateUI()
        {
            UpdatePresetButtonState(_btnBeginner, _indicatorBeginner, _selectedLevel == DifficultyLevel.Beginner);
            UpdatePresetButtonState(_btnIntermediate, _indicatorIntermediate, _selectedLevel == DifficultyLevel.Intermediate);
            UpdatePresetButtonState(_btnExpert, _indicatorExpert, _selectedLevel == DifficultyLevel.Expert);
            UpdatePresetButtonState(_btnCustom, _indicatorCustom, _selectedLevel == DifficultyLevel.Custom);

            UpdatePresetButtonState(_btnThemeCyber, _indicatorThemeCyber, _selectedTheme == ThemeType.Cyber);
            UpdatePresetButtonState(_btnThemeClassic, _indicatorThemeClassic, _selectedTheme == ThemeType.Classic);
            UpdatePresetButtonState(_btnThemeChristmas, _indicatorThemeChristmas, _selectedTheme == ThemeType.MerryChristmas);
            UpdatePresetButtonState(_btnThemeGlass, _indicatorThemeGlass, _selectedTheme == ThemeType.LiquidGlass);

            if (_customContainer != null)
            {
                _customContainer.SetActive(true); // Оставляем видимым или приглушённым, если выбран не особый режим
            }

            // Счётчики всегда показывают параметры, которые реально будут применены,
            // то есть значения выбранного пресета (issue #5).
            GetDisplayedParameters(out int w, out int h, out int m);

            if (_widthInput != null && !_widthInput.isFocused) _widthInput.SetTextWithoutNotify(w.ToString());
            if (_heightInput != null && !_heightInput.isFocused) _heightInput.SetTextWithoutNotify(h.ToString());
            if (_minesInput != null && !_minesInput.isFocused) _minesInput.SetTextWithoutNotify(m.ToString());

            if (_widthSlider != null && (int)_widthSlider.value != w) _widthSlider.SetValueWithoutNotify(w);
            if (_heightSlider != null && (int)_heightSlider.value != h) _heightSlider.SetValueWithoutNotify(h);

            int maxMines = Mathf.Max(10, w * h - 9);
            if (_minesRangeText != null)
            {
                // Верхняя граница зависит от ширины и высоты сетки (см. GameDifficulty.ValidateCustom).
                _minesRangeText.text = $"10—{maxMines}";
            }

            if (_minesSlider != null)
            {
                // Максимум мин зависит от текущей сетки, точно как в GameDifficulty.ValidateCustom.
                if (!Mathf.Approximately(_minesSlider.maxValue, maxMines))
                {
                    _minesSlider.maxValue = maxMines;
                }
                if ((int)_minesSlider.value != m) _minesSlider.SetValueWithoutNotify(m);
            }

            int totalCells = w * h;
            if (_totalCellsText != null)
            {
                _totalCellsText.text = $"Всего ячеек: {totalCells} • 1-й клик: 100% безопасен";
            }

            if (totalCells > 0)
            {
                float density = ((float)m / totalCells) * 100f;
                if (_densityText != null)
                {
                    _densityText.text = $"Плотность мин: {density:F1}%";
                }

                if (_densityStatusBadge != null)
                {
                    var pal = ThemeManager.CurrentPalette;
                    if (density < 14f)
                    {
                        _densityStatusBadge.text = "[НИЗКАЯ]";
                        _densityStatusBadge.color = pal != null ? pal.DensityLow : new Color(56f / 255f, 189f / 255f, 248f / 255f);
                    }
                    else if (density <= 23f)
                    {
                        _densityStatusBadge.text = "[ОПТИМАЛЬНО]";
                        _densityStatusBadge.color = pal != null ? pal.DensityOptimal : new Color(0f, 242f / 255f, 254f / 255f);
                    }
                    else if (density <= 35f)
                    {
                        _densityStatusBadge.text = "[ВЫСОКАЯ]";
                        _densityStatusBadge.color = pal != null ? pal.DensityHigh : new Color(251f / 255f, 191f / 255f, 36f / 255f);
                    }
                    else
                    {
                        _densityStatusBadge.text = "[ЭКСТРЕМАЛЬНАЯ]";
                        _densityStatusBadge.color = pal != null ? pal.DensityExtreme : new Color(248f / 255f, 113f / 255f, 113f / 255f);
                    }
                }
            }
        }

        private void UpdatePresetButtonState(Button btn, Image indicator, bool isSelected)
        {
            if (btn == null) return;
            var pal = ThemeManager.CurrentPalette;
            var img = btn.GetComponent<Image>();
            if (img != null)
            {
                if (isSelected && ActiveCardSprite != null)
                {
                    img.sprite = ActiveCardSprite;
                    img.type = Image.Type.Sliced;
                    img.color = Color.white;
                }
                else if (!isSelected && NormalCardSprite != null)
                {
                    img.sprite = NormalCardSprite;
                    img.type = Image.Type.Sliced;
                    img.color = Color.white;
                }
                else
                {
                    img.color = isSelected
                        ? (pal != null ? pal.CardActiveBg : ColorActiveBg)
                        : (pal != null ? pal.CardInactiveBg : ColorInactiveBg);
                }
            }

            if (indicator != null)
            {
                Color activeInd = pal != null ? pal.Accent : ColorActiveBorder;
                Color inactiveInd = pal != null && pal.IsLightTheme
                    ? new Color(0f, 0f, 0f, 0.25f)
                    : new Color(1f, 1f, 1f, 0.22f);
                indicator.color = isSelected ? activeInd : inactiveInd;
            }
        }

        private void ApplyAndClose()
        {
            CloseBonusDropdown();
            _initialTheme = _selectedTheme;
            if (GameController.Instance != null)
            {
                GameController.Instance.SetTheme(_selectedTheme);
                GameController.Instance.ApplyModeSettings(
                    _livesEnabled,
                    _startingLives,
                    _bonusesEnabled,
                    _rescueModeEnabled,
                    _enabledBonusesMask,
                    _fogOfWarEnabled,
                    _fogFadeSeconds);
                GameController.Instance.StartNewGame(_selectedLevel, _customW, _customH, _customM);
            }
            Hide();
        }
    }
}
