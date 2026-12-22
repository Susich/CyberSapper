using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Minesweeper.Core;

namespace Minesweeper.UI
{
    public class CellView : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI Components")]
        [SerializeField] private Image _bgImage;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Image _bonusBadgeImage;
        [SerializeField] private TextMeshProUGUI _numberText;

        [Header("Cell State Sprites")]
        public Sprite ClosedSprite;
        public Sprite HoverSprite;
        public Sprite PressedSprite;
        public Sprite RevealedSprite;
        public Sprite ExplodedSprite;

        [Header("Icon Sprites")]
        public Sprite FlagSprite;
        public Sprite MineSprite;
        public Sprite FalseFlagSprite;
        public Sprite ExitSprite;
        public Sprite HeartSprite;
        public Sprite ShieldSprite;
        public Sprite PulseSprite;
        public Sprite RadarSprite;
        public Sprite LoupeSprite;
        public Sprite CompassSprite;
        public Sprite HintSprite;

        public int X { get; private set; }
        public int Y { get; private set; }

        private bool _isHovered = false;
        private bool _isPressed = false;
        private bool _isHinted = false;
        private bool _isCompassHighlighted = false;
        private CellData _currentData;
        private Color _baseNumberColor = Color.white;
        private Coroutine _punchCoroutine;
        private Coroutine _hintCoroutine;
        private Coroutine _compassCoroutine;

        // Канонические цвета из GDD и Cyberpunk HUD Design
        private static readonly Color Color1 = new Color(0f / 255f, 242f / 255f, 254f / 255f);     // #00F2FE Голубой
        private static readonly Color Color2 = new Color(0f / 255f, 255f / 255f, 102f / 255f);     // #00FF66 Зелёный
        private static readonly Color Color3 = new Color(255f / 255f, 0f / 255f, 85f / 255f);      // #FF0055 Малиновый
        private static readonly Color Color4 = new Color(99f / 255f, 102f / 255f, 241f / 255f);    // #6366F1 Индиго
        private static readonly Color Color5 = new Color(245f / 255f, 158f / 255f, 11f / 255f);    // #F59E0B Янтарный
        private static readonly Color Color6 = new Color(20f / 255f, 184f / 255f, 166f / 255f);    // #14B8A6 Бирюзовый
        private static readonly Color Color7 = new Color(168f / 255f, 85f / 255f, 247f / 255f);    // #A855F7 Фиолетовый
        private static readonly Color Color8 = new Color(100f / 255f, 116f / 255f, 139f / 255f);   // #64748B Серый

        public void Configure(Image bg, Image icon, TextMeshProUGUI num, Sprite closed, Sprite hover, Sprite pressed, Sprite revealed, Sprite exploded, Sprite flag, Sprite mine, Sprite falseFlag)
        {
            _bgImage = bg;
            _iconImage = icon;
            _numberText = num;
            ClosedSprite = closed;
            HoverSprite = hover;
            PressedSprite = pressed;
            RevealedSprite = revealed;
            ExplodedSprite = exploded;
            FlagSprite = flag;
            MineSprite = mine;
            FalseFlagSprite = falseFlag;
        }

        public void Initialize(int x, int y, float cellSize = 40f)
        {
            X = x;
            Y = y;
            _isHovered = false;
            _isPressed = false;
            ClearHint();
            ClearCompassHighlight();
            transform.localScale = Vector3.one;

            if (_numberText != null)
            {
                _numberText.fontSize = Mathf.RoundToInt(cellSize * 0.58f);
            }
            if (_iconImage != null)
            {
                _iconImage.rectTransform.sizeDelta = new Vector2(cellSize * 0.7f, cellSize * 0.7f);
            }
            if (_bonusBadgeImage != null)
            {
                float badgeSize = Mathf.Max(10f, cellSize * 0.36f);
                _bonusBadgeImage.rectTransform.sizeDelta = new Vector2(badgeSize, badgeSize);
            }

            UpdateVisuals(new CellData(x, y));
        }

        public void ApplyThemeSprites(Sprite closed, Sprite hover, Sprite pressed, Sprite revealed, Sprite exploded, Sprite flag, Sprite mine, Sprite falseFlag)
        {
            if (closed != null) ClosedSprite = closed;
            if (hover != null) HoverSprite = hover;
            if (pressed != null) PressedSprite = pressed;
            if (revealed != null) RevealedSprite = revealed;
            if (exploded != null) ExplodedSprite = exploded;
            if (flag != null) FlagSprite = flag;
            if (mine != null) MineSprite = mine;
            if (falseFlag != null) FalseFlagSprite = falseFlag;

            if (_currentData != null)
            {
                float savedAlpha = (_numberText != null && _numberText.gameObject.activeSelf) ? _numberText.color.a : 1f;
                UpdateVisuals(_currentData);
                if (_currentData.State == CellState.Revealed && _currentData.AdjacentMines > 0)
                {
                    ApplyNumberAlpha(savedAlpha);
                }
            }
            else if (_bgImage != null && ClosedSprite != null)
            {
                _bgImage.sprite = ClosedSprite;
            }
        }

        public void SetBonusBadgeImage(Image badge)
        {
            _bonusBadgeImage = badge;
        }

        public void ConfigureBonusSprites(Sprite exit, Sprite heart, Sprite shield, Sprite pulse, Sprite radar, Sprite loupe, Sprite compass, Sprite hint)
        {
            ExitSprite = exit;
            HeartSprite = heart;
            ShieldSprite = shield;
            PulseSprite = pulse;
            RadarSprite = radar;
            LoupeSprite = loupe;
            CompassSprite = compass;
            HintSprite = hint;
        }

        private Sprite GetBonusSprite(BonusType bonus)
        {
            switch (bonus)
            {
                case BonusType.ExtraLife: return HeartSprite;
                case BonusType.Shield: return ShieldSprite;
                case BonusType.AreaReveal: return PulseSprite;
                case BonusType.MineRadar: return RadarSprite;
                case BonusType.Scanner: return LoupeSprite;
                case BonusType.ExitCompass: return CompassSprite;
                case BonusType.FreeHint: return HintSprite;
                default: return null;
            }
        }

        public void UpdateVisuals(CellData data)
        {
            ClearHint();
            if (data.State == CellState.Revealed || data.State == CellState.Exploded)
            {
                ClearCompassHighlight();
            }
            CellState oldState = _currentData != null ? _currentData.State : CellState.Closed;
            _currentData = data;
            if (_bgImage == null) return;

            // Сброс наложений
            _bgImage.color = Color.white;
            if (_iconImage != null)
            {
                _iconImage.color = Color.white;
                _iconImage.gameObject.SetActive(false);
            }
            if (_bonusBadgeImage != null)
            {
                _bonusBadgeImage.gameObject.SetActive(false);
            }
            if (_numberText != null)
            {
                _numberText.text = "";
                _numberText.gameObject.SetActive(false);
            }

            switch (data.State)
            {
                case CellState.Closed:
                    _bgImage.sprite = _isPressed ? PressedSprite : (_isHovered ? HoverSprite : ClosedSprite);
                    if (_isCompassHighlighted)
                    {
                        _bgImage.color = new Color(52f / 255f, 211f / 255f, 153f / 255f);
                    }
                    break;

                case CellState.Flagged:
                    _bgImage.sprite = ClosedSprite;
                    if (_iconImage != null)
                    {
                        _iconImage.sprite = FlagSprite;
                        _iconImage.color = data.IsScannedMine
                            ? new Color(56f / 255f, 189f / 255f, 248f / 255f)
                            : Color.white;
                        _iconImage.gameObject.SetActive(true);
                    }
                    if (data.IsScannedMine && _bonusBadgeImage != null && LoupeSprite != null)
                    {
                        _bonusBadgeImage.sprite = LoupeSprite;
                        _bonusBadgeImage.color = new Color(192f / 255f, 132f / 255f, 252f / 255f, 0.9f);
                        _bonusBadgeImage.gameObject.SetActive(true);
                    }
                    if (oldState != CellState.Flagged)
                    {
                        TriggerPunch(1.22f, 1.0f, 0.12f);
                    }
                    break;

                case CellState.Revealed:
                    _bgImage.sprite = RevealedSprite;
                    if (data.IsExit)
                    {
                        var exitPal = ThemeManager.CurrentPalette;
                        _bgImage.color = exitPal != null ? exitPal.ExitBgColor : new Color(16f / 255f, 185f / 255f, 129f / 255f, 0.85f);
                        if (_iconImage != null && ExitSprite != null)
                        {
                            _iconImage.sprite = ExitSprite;
                            _iconImage.color = Color.white;
                            _iconImage.gameObject.SetActive(true);
                        }
                    }
                    else if (data.IsMine)
                    {
                        if (_iconImage != null)
                        {
                            _iconImage.sprite = MineSprite;
                            _iconImage.gameObject.SetActive(true);
                        }
                    }
                    else if (data.AdjacentMines > 0)
                    {
                        if (_numberText != null)
                        {
                            _baseNumberColor = GetNumberColor(data.AdjacentMines);
                            float alpha = GameController.Instance != null
                                ? GameController.Instance.GetCellNumberAlpha(data)
                                : 1f;
                            _numberText.text = data.AdjacentMines.ToString();
                            _numberText.color = new Color(_baseNumberColor.r, _baseNumberColor.g, _baseNumberColor.b, alpha);
                            _numberText.gameObject.SetActive(true);
                        }
                        if (data.Bonus != BonusType.None && _bonusBadgeImage != null)
                        {
                            var bSprite = GetBonusSprite(data.Bonus);
                            if (bSprite != null)
                            {
                                _bonusBadgeImage.sprite = bSprite;
                                _bonusBadgeImage.color = new Color(1f, 1f, 1f, 0.85f);
                                _bonusBadgeImage.gameObject.SetActive(true);
                            }
                        }
                    }
                    else if (data.Bonus != BonusType.None && _iconImage != null)
                    {
                        var bSprite = GetBonusSprite(data.Bonus);
                        if (bSprite != null)
                        {
                            _iconImage.sprite = bSprite;
                            _iconImage.color = new Color(1f, 1f, 1f, 0.6f);
                            _iconImage.gameObject.SetActive(true);
                        }
                    }

                    if (oldState == CellState.Closed)
                    {
                        TriggerPunch(0.82f, 1.0f, 0.14f);
                    }
                    break;

                case CellState.Exploded:
                    _bgImage.sprite = ExplodedSprite != null ? ExplodedSprite : RevealedSprite;
                    if (_iconImage != null)
                    {
                        _iconImage.sprite = MineSprite;
                        _iconImage.gameObject.SetActive(true);
                    }
                    TriggerPunch(1.35f, 1.0f, 0.22f);
                    break;

                case CellState.FalseFlag:
                    _bgImage.sprite = RevealedSprite;
                    if (_iconImage != null)
                    {
                        _iconImage.sprite = FalseFlagSprite;
                        _iconImage.gameObject.SetActive(true);
                    }
                    break;
            }
        }

        public CellData CurrentData => _currentData;

        public void ApplyNumberAlpha(float alpha)
        {
            if (_numberText == null || !_numberText.gameObject.activeSelf) return;
            if (_currentData == null || _currentData.State != CellState.Revealed || _currentData.AdjacentMines <= 0) return;

            alpha = Mathf.Clamp01(alpha);
            Color cur = _numberText.color;
            if (Mathf.Abs(cur.a - alpha) > 0.002f)
            {
                _numberText.color = new Color(_baseNumberColor.r, _baseNumberColor.g, _baseNumberColor.b, alpha);
            }
        }

        private Color GetNumberColor(int number)
        {
            var palette = ThemeManager.CurrentPalette;
            if (palette != null && palette.NumberColors != null && number >= 1 && number <= palette.NumberColors.Length)
            {
                return palette.NumberColors[number - 1];
            }

            switch (number)
            {
                case 1: return Color1;
                case 2: return Color2;
                case 3: return Color3;
                case 4: return Color4;
                case 5: return Color5;
                case 6: return Color6;
                case 7: return Color7;
                case 8: return Color8;
                default: return Color.white;
            }
        }

        private bool _isLeftDown = false;
        private bool _isRightDown = false;

        public void ClearHint()
        {
            if (_hintCoroutine != null)
            {
                StopCoroutine(_hintCoroutine);
                _hintCoroutine = null;
            }
            _isHinted = false;

            if (_bgImage != null)
            {
                _bgImage.color = Color.white;
                if (_currentData != null && _currentData.State == CellState.Closed)
                {
                    _bgImage.sprite = _isPressed ? PressedSprite : (_isHovered ? HoverSprite : ClosedSprite);
                }
            }
        }

        public void HighlightHint()
        {
            ClearHint();
            _isHinted = true;

            if (_bgImage != null)
            {
                _bgImage.sprite = HoverSprite != null ? HoverSprite : ClosedSprite;
                _bgImage.color = new Color(251f / 255f, 191f / 255f, 36f / 255f); // Янтарная подсветка
            }
            TriggerPunch(1.28f, 1.0f, 0.35f);

            if (gameObject.activeInHierarchy)
            {
                _hintCoroutine = StartCoroutine(HintPulseRoutine());
            }
        }

        private IEnumerator HintPulseRoutine()
        {
            Color amber = new Color(251f / 255f, 191f / 255f, 36f / 255f);
            Color warmGold = new Color(254f / 255f, 240f / 255f, 138f / 255f);
            float t = 0f;

            while (_isHinted)
            {
                t += Time.deltaTime * 4f;
                float pulse = (Mathf.Sin(t) + 1f) * 0.5f;
                if (_bgImage != null)
                {
                    _bgImage.color = Color.Lerp(amber, warmGold, pulse);
                }
                yield return null;
            }

            _hintCoroutine = null;
        }

        public void ClearCompassHighlight()
        {
            if (_compassCoroutine != null)
            {
                StopCoroutine(_compassCoroutine);
                _compassCoroutine = null;
            }
            _isCompassHighlighted = false;

            if (_bgImage != null && !_isHinted && _currentData != null && _currentData.State == CellState.Closed)
            {
                _bgImage.color = Color.white;
                _bgImage.sprite = _isPressed ? PressedSprite : (_isHovered ? HoverSprite : ClosedSprite);
            }
        }

        public void HighlightCompass(float duration = 4.5f)
        {
            if (_currentData != null && (_currentData.State == CellState.Revealed || _currentData.State == CellState.Exploded))
                return;

            ClearCompassHighlight();
            _isCompassHighlighted = true;
            if (gameObject.activeInHierarchy)
            {
                _compassCoroutine = StartCoroutine(CompassPulseRoutine(duration));
            }
        }

        private IEnumerator CompassPulseRoutine(float duration)
        {
            Color emerald = new Color(52f / 255f, 211f / 255f, 153f / 255f);
            Color baseCol = Color.white;
            float elapsed = 0f;

            while (_isCompassHighlighted && elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (!_isHinted && _bgImage != null && _currentData != null && _currentData.State == CellState.Closed)
                {
                    float pulse = (Mathf.Sin(elapsed * 6f) + 1f) * 0.5f;
                    _bgImage.color = Color.Lerp(baseCol, emerald, 0.35f + 0.55f * pulse);
                }
                yield return null;
            }

            _compassCoroutine = null;
            ClearCompassHighlight();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                _isLeftDown = true;
                _isPressed = true;
                if (_currentData != null && _currentData.State == CellState.Closed)
                {
                    _bgImage.sprite = PressedSprite;
                    if (GameController.Instance != null)
                    {
                        GameController.Instance.SetMouseDownOnBoard(true);
                    }
                }
                else if (_isRightDown && _currentData != null && _currentData.State == CellState.Revealed)
                {
                    // Одновременное нажатие ЛКМ + ПКМ (FR-010, GDD 2.1.2)
                    GameController.Instance?.OnCellChordClick(X, Y);
                }
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                _isRightDown = true;
                if (_isLeftDown && _currentData != null && _currentData.State == CellState.Revealed)
                {
                    // Одновременное нажатие ЛКМ + ПКМ (FR-010, GDD 2.1.2)
                    GameController.Instance?.OnCellChordClick(X, Y);
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                _isLeftDown = false;
                _isPressed = false;
                if (GameController.Instance != null)
                {
                    GameController.Instance.SetMouseDownOnBoard(false);
                }
                if (_currentData != null && _currentData.State == CellState.Closed)
                {
                    _bgImage.sprite = _isHinted
                        ? (HoverSprite != null ? HoverSprite : ClosedSprite)
                        : (_isHovered ? HoverSprite : ClosedSprite);
                }
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                _isRightDown = false;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (GameController.Instance == null) return;

            if (eventData.button == PointerEventData.InputButton.Left)
            {
                if (eventData.clickCount >= 2 && _currentData != null && _currentData.State == CellState.Revealed)
                {
                    // Аккорд по двойному щелчку левой кнопкой (FR-010)
                    GameController.Instance.OnCellChordClick(X, Y);
                }
                else
                {
                    GameController.Instance.OnCellLeftClick(X, Y);
                }
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                GameController.Instance.OnCellRightClick(X, Y);
            }
            else if (eventData.button == PointerEventData.InputButton.Middle)
            {
                // Аккорд по средней кнопке мыши (FR-010)
                GameController.Instance.OnCellChordClick(X, Y);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            if (_currentData != null && _currentData.State == CellState.Closed && !_isPressed)
            {
                _bgImage.sprite = HoverSprite != null ? HoverSprite : ClosedSprite;
                TriggerPunch(1.0f, 1.05f, 0.08f);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            if (_currentData != null && _currentData.State == CellState.Closed && !_isPressed)
            {
                _bgImage.sprite = _isHinted ? (HoverSprite != null ? HoverSprite : ClosedSprite) : ClosedSprite;
                TriggerPunch(transform.localScale.x, 1.0f, 0.08f);
            }
        }

        private void TriggerPunch(float fromScale, float toScale, float duration)
        {
            if (!gameObject.activeInHierarchy) return;
            if (_punchCoroutine != null) StopCoroutine(_punchCoroutine);
            _punchCoroutine = StartCoroutine(PunchRoutine(fromScale, toScale, duration));
        }

        private IEnumerator PunchRoutine(float fromScale, float toScale, float duration)
        {
            float elapsed = 0f;
            transform.localScale = Vector3.one * fromScale;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float s = Mathf.Lerp(fromScale, toScale, Mathf.Sin(t * Mathf.PI * 0.5f));
                transform.localScale = Vector3.one * s;
                yield return null;
            }
            transform.localScale = Vector3.one * toScale;
            _punchCoroutine = null;
        }
    }
}
