using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Minesweeper.Core;

namespace Minesweeper.UI
{
    public class HelpAboutModal : MonoBehaviour
    {
        [Header("Modal Root")]
        [SerializeField] private GameObject _panel;

        [Header("Content Containers")]
        [SerializeField] private GameObject _rulesContainer;
        [SerializeField] private GameObject _aboutContainer;

        [Header("Header Title")]
        [SerializeField] private TextMeshProUGUI _titleText;

        [Header("Buttons")]
        [SerializeField] private Button _tabRulesButton;
        [SerializeField] private Button _tabAboutButton;
        [SerializeField] private Image _tabRulesBg;
        [SerializeField] private Image _tabAboutBg;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _headerCloseButton;
        [SerializeField] private Button _exitButton;

        private bool _pausedByModal;
        private bool _showingAbout = false;

        private static readonly Color ColorActiveTab = new Color(0f, 242f / 255f, 254f / 255f, 0.25f);
        private static readonly Color ColorInactiveTab = new Color(13f / 255f, 17f / 255f, 26f / 255f, 0.9f);

        private Color ActiveTabCol => ThemeManager.CurrentPalette != null ? ThemeManager.CurrentPalette.TabActiveFallback : ColorActiveTab;
        private Color InactiveTabCol => ThemeManager.CurrentPalette != null ? ThemeManager.CurrentPalette.TabInactiveFallback : ColorInactiveTab;

        public void ApplyTheme(ThemePalette palette)
        {
            if (palette == null) return;
            if (_tabRulesBg != null) _tabRulesBg.color = _showingAbout ? InactiveTabCol : ActiveTabCol;
            if (_tabAboutBg != null) _tabAboutBg.color = _showingAbout ? ActiveTabCol : InactiveTabCol;
        }

        private void Awake()
        {
            if (_tabRulesButton != null) _tabRulesButton.onClick.AddListener(ShowRules);
            if (_tabAboutButton != null) _tabAboutButton.onClick.AddListener(ShowAbout);
            if (_closeButton != null) _closeButton.onClick.AddListener(Hide);
            if (_headerCloseButton != null && _headerCloseButton != _closeButton)
            {
                _headerCloseButton.onClick.AddListener(Hide);
            }
            if (_exitButton != null) _exitButton.onClick.AddListener(OnExitClicked);
        }

        /// <summary>«Выход из приложения» - пункт системного меню «Игра» (SRS UI-011).</summary>
        public void OnExitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public bool IsOpen => _panel != null ? _panel.activeSelf : gameObject.activeSelf;

        private void Start()
        {
            Hide();
        }

        public void Show(bool showAbout = false)
        {
            if (_panel == null) _panel = gameObject;
            bool wasOpen = _panel.activeSelf;
            _panel.SetActive(true);

            if (!wasOpen && GameController.Instance != null)
            {
                _pausedByModal = GameController.Instance.PauseForModal();
            }

            if (showAbout) ShowAbout();
            else ShowRules();
        }

        public void Hide()
        {
            if (_panel == null) _panel = gameObject;
            _panel.SetActive(false);

            if (_pausedByModal)
            {
                _pausedByModal = false;
                if (GameController.Instance != null)
                {
                    GameController.Instance.ResumeAfterModal(true);
                }
            }
        }

        public void ShowRules()
        {
            _showingAbout = false;
            if (_titleText != null) _titleText.text = "ПРАВИЛА ИГРЫ // СПРАВОЧНЫЙ МОДУЛЬ";
            if (_rulesContainer != null) _rulesContainer.SetActive(true);
            if (_aboutContainer != null) _aboutContainer.SetActive(false);

            if (_tabRulesBg != null) _tabRulesBg.color = ActiveTabCol;
            if (_tabAboutBg != null) _tabAboutBg.color = InactiveTabCol;
        }

        public void ShowAbout()
        {
            _showingAbout = true;
            if (_titleText != null) _titleText.text = "О ПРОГРАММЕ // ТАКТИЧЕСКИЙ САПЁР HUD";
            if (_rulesContainer != null) _rulesContainer.SetActive(false);
            if (_aboutContainer != null) _aboutContainer.SetActive(true);

            if (_tabRulesBg != null) _tabRulesBg.color = InactiveTabCol;
            if (_tabAboutBg != null) _tabAboutBg.color = ActiveTabCol;
        }
    }
}
