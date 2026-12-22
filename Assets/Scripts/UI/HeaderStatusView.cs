using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Minesweeper.Core;

namespace Minesweeper.UI
{
    public class HeaderStatusView : MonoBehaviour
    {
        [Header("LED Top Counters")]
        [SerializeField] private TextMeshProUGUI _mineCounterText;
        [SerializeField] private TextMeshProUGUI _timerText;

        [Header("Secondary Action Buttons")]
        [SerializeField] private Button _btnRestart;
        [SerializeField] private Button _btnPause;
        [SerializeField] private Button _btnHint;
        [SerializeField] private Button _btnScanner;
        [SerializeField] private TextMeshProUGUI _pauseText;
        [SerializeField] private Image _pauseIcon;
        [SerializeField] private Image _hintIcon;
        [SerializeField] private Image _scannerIcon;
        [SerializeField] private TextMeshProUGUI _scannerText;

        [Header("Sprint 2 Mode HUD")]
        [SerializeField] private GameObject _livesContainer;
        [SerializeField] private Image[] _heartIcons;
        [SerializeField] private GameObject _shieldBadge;
        [SerializeField] private TextMeshProUGUI _shieldCountText;
        [SerializeField] private GameObject _rescueBadge;
        [SerializeField] private TextMeshProUGUI _rescueStatusText;
        [SerializeField] private GameObject _fogBadge;
        [SerializeField] private TextMeshProUGUI _fogStatusText;

        [Header("Status Toast")]
        [SerializeField] private GameObject _toastContainer;
        [SerializeField] private TextMeshProUGUI _toastText;
        [SerializeField] private Image _toastBg;

        private Coroutine _toastCoroutine;

        [Header("Bottom Deck Status Info")]
        [SerializeField] private TextMeshProUGUI _flagsCountText;
        [SerializeField] private TextMeshProUGUI _bottomDifficultyText;
        [SerializeField] private Image _statusDot;
        [SerializeField] private TextMeshProUGUI _statusLabel;

        [Header("Sprites for Toggles")]
        public Sprite PauseSprite;
        public Sprite PlaySprite;

        private static readonly Color ColorInProgress = new Color(0f, 242f / 255f, 254f / 255f);     // #00F2FE Голубой
        private static readonly Color ColorDefeat = new Color(244f / 255f, 63f / 255f, 94f / 255f);     // #F43F5E Розовый
        private static readonly Color ColorVictory = new Color(52f / 255f, 211f / 255f, 153f / 255f);   // #34D399 Изумрудный
        private static readonly Color ColorPaused = new Color(251f / 255f, 191f / 255f, 36f / 255f);    // #FBBF24 Янтарный

        private ThemePalette ActivePalette => ThemeManager.CurrentPalette;
        private string FlagValueHex => ActivePalette != null && ActivePalette.IsLightTheme ? "#111111" : "#FFFFFF";
        private Color StatusColorInProgress => ActivePalette != null ? ActivePalette.StatusInProgress : ColorInProgress;
        private Color StatusColorDefeat => ActivePalette != null ? ActivePalette.StatusDefeat : ColorDefeat;
        private Color StatusColorVictory => ActivePalette != null ? ActivePalette.StatusVictory : ColorVictory;
        private Color StatusColorPaused => ActivePalette != null ? ActivePalette.StatusPaused : ColorPaused;

        public void ApplyTheme(ThemePalette palette)
        {
            if (palette == null) return;
            if (_flagsCountText != null && GameController.Instance != null && GameController.Instance.Board != null)
            {
                int flags = GameController.Instance.Board.FlagsCount;
                int total = GameController.Instance.Board.TotalMines;
                _flagsCountText.text = $"Флаги: <color={FlagValueHex}><b>{flags} / {total}</b></color>";
            }
            else if (_flagsCountText != null && _flagsCountText.text.Contains("<color="))
            {
                _flagsCountText.text = System.Text.RegularExpressions.Regex.Replace(
                    _flagsCountText.text, "<color=[^>]+>", $"<color={FlagValueHex}>");
            }

            if (_toastBg != null) _toastBg.color = palette.ToastBg;
            UpdateGameStatus(GameController.Instance != null ? GameController.Instance.Status : GameStatus.WaitingForStart);
        }

        private float _pauseButtonChromeWidth = -1f;

        private void Awake()
        {
            if (_btnRestart != null) _btnRestart.onClick.AddListener(OnRestartClicked);
            if (_btnPause != null) _btnPause.onClick.AddListener(OnPauseClicked);
            if (_btnHint != null) _btnHint.onClick.AddListener(OnHintClicked);
            if (_btnScanner != null) _btnScanner.onClick.AddListener(OnScannerClicked);
            if (_toastContainer != null) _toastContainer.SetActive(false);
        }

        private void Start()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnMineCounterChanged += UpdateMineDisplay;
                GameController.Instance.OnTimerChanged += UpdateTimerDisplay;
                GameController.Instance.OnGameInitialized += UpdateDifficultyDisplay;
                GameController.Instance.OnGameStatusChanged += UpdateGameStatus;
                GameController.Instance.OnLivesChanged += UpdateLivesDisplay;
                GameController.Instance.OnShieldChanged += UpdateShieldDisplay;
                GameController.Instance.OnScannerChanged += UpdateScannerDisplay;
                GameController.Instance.OnCompassActivated += OnCompassActivated;
                GameController.Instance.OnFogOfWarChanged += UpdateFogBadge;
                GameController.Instance.OnStatusToast += ShowToast;
                GameController.Instance.OnBoardReset += OnBoardResetUI;

                UpdateMineDisplay(GameController.Instance.RemainingMines);
                UpdateTimerDisplay(GameController.Instance.ElapsedSeconds);
                if (GameController.Instance.CurrentDifficulty != null)
                {
                    UpdateDifficultyDisplay(GameController.Instance.CurrentDifficulty);
                }
                UpdateLivesDisplay(GameController.Instance.CurrentLives, GameController.Instance.ActiveOptions != null && GameController.Instance.ActiveOptions.LivesEnabled);
                UpdateShieldDisplay(GameController.Instance.ShieldCharges);
                UpdateScannerDisplay(GameController.Instance.ScannerCharges, GameController.Instance.IsScannerActive);
                UpdateRescueBadge();
                UpdateFogBadge(
                    GameController.Instance.ActiveOptions != null && GameController.Instance.ActiveOptions.FogOfWarEnabled,
                    GameController.Instance.ActiveOptions != null ? GameController.Instance.ActiveOptions.ClampedFogFadeSeconds : GameModeOptions.DefaultFogFadeSeconds);
                UpdateGameStatus(GameController.Instance.Status);
            }
        }

        private void OnDestroy()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnMineCounterChanged -= UpdateMineDisplay;
                GameController.Instance.OnTimerChanged -= UpdateTimerDisplay;
                GameController.Instance.OnGameInitialized -= UpdateDifficultyDisplay;
                GameController.Instance.OnGameStatusChanged -= UpdateGameStatus;
                GameController.Instance.OnLivesChanged -= UpdateLivesDisplay;
                GameController.Instance.OnShieldChanged -= UpdateShieldDisplay;
                GameController.Instance.OnScannerChanged -= UpdateScannerDisplay;
                GameController.Instance.OnCompassActivated -= OnCompassActivated;
                GameController.Instance.OnFogOfWarChanged -= UpdateFogBadge;
                GameController.Instance.OnStatusToast -= ShowToast;
                GameController.Instance.OnBoardReset -= OnBoardResetUI;
            }
        }

        private void OnBoardResetUI()
        {
            if (_toastContainer != null) _toastContainer.SetActive(false);
            UpdateRescueBadge();
            var opts = GameController.Instance != null ? GameController.Instance.ActiveOptions : null;
            UpdateFogBadge(opts != null && opts.FogOfWarEnabled, opts != null ? opts.ClampedFogFadeSeconds : GameModeOptions.DefaultFogFadeSeconds);
        }

        public void UpdateLivesDisplay(int lives, bool enabled)
        {
            if (_livesContainer != null)
            {
                _livesContainer.SetActive(enabled);
            }
            if (!enabled || _heartIcons == null) return;

            for (int i = 0; i < _heartIcons.Length; i++)
            {
                if (_heartIcons[i] == null) continue;
                bool alive = i < lives;
                _heartIcons[i].color = alive
                    ? new Color(244f / 255f, 63f / 255f, 94f / 255f, 1f)
                    : new Color(100f / 255f, 116f / 255f, 139f / 255f, 0.25f);
            }
        }

        public void UpdateShieldDisplay(int charges)
        {
            if (_shieldBadge != null)
            {
                bool show = charges > 0 && (GameController.Instance == null || GameController.Instance.ActiveOptions == null || !GameController.Instance.ActiveOptions.LivesEnabled);
                _shieldBadge.SetActive(show);
            }
            if (_shieldCountText != null)
            {
                _shieldCountText.text = $"×{charges}";
            }
        }

        public void UpdateScannerDisplay(int charges, bool isActive)
        {
            var opts = GameController.Instance != null ? GameController.Instance.ActiveOptions : null;
            bool scannerPossible = opts != null && opts.BonusesEnabled && opts.IsBonusAllowed(BonusType.Scanner);
            bool showButton = charges > 0 || scannerPossible;
            if (_btnScanner != null)
            {
                _btnScanner.gameObject.SetActive(showButton);
                bool canUse = charges > 0 && GameController.Instance != null && GameController.Instance.Status == GameStatus.InProgress;
                _btnScanner.interactable = canUse;
                var img = _btnScanner.GetComponent<Image>();
                if (img != null)
                {
                    img.color = isActive
                        ? new Color(192f / 255f, 132f / 255f, 252f / 255f, 0.95f)
                        : Color.white;
                }
            }
            if (_scannerText != null)
            {
                _scannerText.text = isActive ? $"Лупа • ВКЛ ({charges})" : $"Лупа ×{charges}";
            }
            if (_scannerIcon != null)
            {
                _scannerIcon.color = charges > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            }
        }

        private void UpdateRescueBadge()
        {
            bool isRescue = GameController.Instance != null && GameController.Instance.ActiveOptions != null && GameController.Instance.ActiveOptions.RescueModeEnabled;
            if (_rescueBadge != null)
            {
                _rescueBadge.SetActive(isRescue);
            }
            if (_rescueStatusText != null && isRescue)
            {
                if (!string.IsNullOrEmpty(GameController.Instance.LastCompassDirection) && GameController.Instance.LastCompassDistance >= 0)
                {
                    _rescueStatusText.text = $"ВЫХОД: {GameController.Instance.LastCompassDirection} ({GameController.Instance.LastCompassDistance})";
                }
                else
                {
                    _rescueStatusText.text = "ВЫХОД: СКРЫТ";
                }
            }
        }

        private void UpdateFogBadge(bool enabled, int fadeSeconds)
        {
            if (_fogBadge != null)
            {
                _fogBadge.SetActive(enabled);
            }
            if (_fogStatusText != null && enabled)
            {
                _fogStatusText.text = $"ТУМАН: {fadeSeconds}с";
            }
        }

        private void OnCompassActivated(CellData exitCell, string directionLabel, int distance)
        {
            if (_rescueBadge != null) _rescueBadge.SetActive(true);
            if (_rescueStatusText != null)
            {
                _rescueStatusText.text = $"ВЫХОД: {directionLabel} ({distance})";
            }
        }

        public void ShowToast(string message, Color accentColor)
        {
            if (_toastContainer == null || _toastText == null) return;
            _toastText.text = message;
            _toastText.color = accentColor;
            if (_toastBg != null)
            {
                _toastBg.color = ActivePalette != null ? ActivePalette.ToastBg : new Color(10f / 255f, 14f / 255f, 23f / 255f, 0.92f);
            }
            _toastContainer.SetActive(true);

            if (_toastCoroutine != null)
            {
                StopCoroutine(_toastCoroutine);
            }
            if (gameObject.activeInHierarchy)
            {
                _toastCoroutine = StartCoroutine(HideToastAfterDelay(2.6f));
            }
        }

        private System.Collections.IEnumerator HideToastAfterDelay(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            if (_toastContainer != null) _toastContainer.SetActive(false);
            _toastCoroutine = null;
        }

        public void UpdateMineDisplay(int remainingMines)
        {
            if (_mineCounterText != null)
            {
                if (remainingMines < 0)
                {
                    _mineCounterText.text = $"-{Mathf.Abs(remainingMines):D2}";
                }
                else
                {
                    _mineCounterText.text = $"{Mathf.Clamp(remainingMines, 0, 999):D3}";
                }
            }

            if (_flagsCountText != null && GameController.Instance != null && GameController.Instance.Board != null)
            {
                int flags = GameController.Instance.Board.FlagsCount;
                int total = GameController.Instance.Board.TotalMines;
                _flagsCountText.text = $"Флаги: <color={FlagValueHex}><b>{flags} / {total}</b></color>";
            }
        }

        public void UpdateTimerDisplay(int seconds)
        {
            if (_timerText != null)
            {
                _timerText.text = $"{Mathf.Clamp(seconds, 0, 999):D3}";
            }
        }

        public void UpdateDifficultyDisplay(GameDifficulty diff)
        {
            if (diff == null) return;

            if (_bottomDifficultyText != null)
            {
                _bottomDifficultyText.text = $"Сложность: {diff.Width}×{diff.Height} • {diff.Mines} мин";
            }

            if (_flagsCountText != null && GameController.Instance != null && GameController.Instance.Board != null)
            {
                int flags = GameController.Instance.Board.FlagsCount;
                _flagsCountText.text = $"Флаги: <color={FlagValueHex}><b>{flags} / {diff.Mines}</b></color>";
            }
        }

        public void UpdateGameStatus(GameStatus status)
        {
            bool isPaused = status == GameStatus.Paused;
            if (_pauseText != null)
            {
                _pauseText.text = isPaused ? "Продолжить" : "Пауза";
                FitPauseButtonToLabel();
            }
            if (_pauseIcon != null)
            {
                _pauseIcon.sprite = isPaused ? PlaySprite : PauseSprite;
            }

            bool canHint = status == GameStatus.InProgress;
            if (_btnHint != null)
            {
                _btnHint.interactable = canHint;
            }
            if (_hintIcon != null)
            {
                _hintIcon.color = canHint ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            }
            if (GameController.Instance != null)
            {
                UpdateScannerDisplay(GameController.Instance.ScannerCharges, GameController.Instance.IsScannerActive);
                UpdateRescueBadge();
                var opts = GameController.Instance.ActiveOptions;
                UpdateFogBadge(opts != null && opts.FogOfWarEnabled, opts != null ? opts.ClampedFogFadeSeconds : GameModeOptions.DefaultFogFadeSeconds);
            }

            if (_statusLabel != null && _statusDot != null)
            {
                Color primaryText = ActivePalette != null ? ActivePalette.TextPrimary : Color.white;
                switch (status)
                {
                    case GameStatus.WaitingForStart:
                    case GameStatus.InProgress:
                        _statusDot.color = StatusColorInProgress;
                        _statusLabel.text = "В процессе";
                        _statusLabel.color = primaryText;
                        break;
                    case GameStatus.Paused:
                        _statusDot.color = StatusColorPaused;
                        _statusLabel.text = "Пауза";
                        _statusLabel.color = StatusColorPaused;
                        break;
                    case GameStatus.Victory:
                        _statusDot.color = StatusColorVictory;
                        _statusLabel.text = "Партия завершена";
                        _statusLabel.color = primaryText;
                        break;
                    case GameStatus.Defeat:
                        _statusDot.color = StatusColorDefeat;
                        _statusLabel.text = "Детонация";
                        _statusLabel.color = StatusColorDefeat;
                        break;
                }
            }
        }

        /// <summary>
        /// Кнопка действия была рассчитана на короткую подпись «Пауза». Когда игра на паузе,
        /// подпись становится «Продолжить», поэтому и прямоугольник подписи, и кнопка
        /// расширяются, чтобы вместить всё слово (issue #1 - раньше подпись выходила за
        /// границу кнопки). Ширина вычисляется по самой длинной подписи, чтобы кнопка
        /// не прыгала при переключении паузы игроком.
        /// </summary>
        private void FitPauseButtonToLabel()
        {
            if (_btnPause == null || _pauseText == null) return;

            var btnRt = (RectTransform)_btnPause.transform;
            if (_pauseButtonChromeWidth < 0f)
            {
                float chrome = 0f;
                var layout = _btnPause.GetComponent<HorizontalLayoutGroup>();
                if (layout != null)
                {
                    chrome = layout.padding.left + layout.padding.right + layout.spacing;
                }

                foreach (Transform child in _btnPause.transform)
                {
                    if (child == _pauseText.transform) continue;
                    if (child is RectTransform childRt) chrome += childRt.rect.width;
                }

                _pauseButtonChromeWidth = chrome;
            }

            // Измеряем обе подписи: кнопка сохраняет стабильную ширину при паузе.
            _pauseText.ForceMeshUpdate();
            float pauseWidth = _pauseText.GetPreferredValues("Пауза").x;
            float continueWidth = _pauseText.GetPreferredValues("Продолжить").x;
            float textWidth = Mathf.Ceil(Mathf.Max(pauseWidth, continueWidth)) + 2f;

            // Прямоугольник подписи тоже должен расти: группа компоновки размещает дочерние
            // элементы по ширине их прямоугольников, поэтому старая ширина «Пауза» заставит
            // более длинное слово выйти за правый край кнопки.
            var textRt = _pauseText.rectTransform;
            if (Mathf.Abs(textRt.sizeDelta.x - textWidth) > 0.5f)
            {
                textRt.sizeDelta = new Vector2(textWidth, textRt.sizeDelta.y);
            }

            // По 6 px свободного пространства с каждой стороны поверх отступов компоновки.
            float targetWidth = Mathf.Ceil(textWidth + _pauseButtonChromeWidth + 12f);
            if (Mathf.Abs(btnRt.sizeDelta.x - targetWidth) > 0.5f)
            {
                btnRt.sizeDelta = new Vector2(targetWidth, btnRt.sizeDelta.y);
                if (btnRt.parent is RectTransform parentRt)
                {
                    LayoutRebuilder.MarkLayoutForRebuild(parentRt);
                }
            }
        }

        private void OnRestartClicked()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.RestartGame();
            }
        }

        private void OnPauseClicked()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.TogglePause();
            }
        }

        private void OnHintClicked()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.GiveHint();
            }
        }

        private void OnScannerClicked()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.ToggleScannerMode();
            }
        }
    }
}
