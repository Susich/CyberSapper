using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Minesweeper.Core;

namespace Minesweeper.UI
{
    public class BoardGridView : MonoBehaviour
    {
        [Header("Containers")]
        [SerializeField] private RectTransform _gridContainer;
        [SerializeField] private GridLayoutGroup _gridLayout;
        [SerializeField] private RectTransform _consoleFrame;

        [Header("Cell Prefab")]
        [SerializeField] private GameObject _cellPrefab;

        [Header("Grid Metrics")]
        [Tooltip("Width available for the grid inside the console frame, in canvas units.")]
        [SerializeField] private float _availableWidth = 1233.6f;
        [Tooltip("Height available for the grid inside the console frame, in canvas units.")]
        [SerializeField] private float _availableHeight = 724.8f;
        [SerializeField] private float _minCellSize = 24f;
        [SerializeField] private float _maxCellSize = 55f;
        [SerializeField] private float _cellSpacing = 3.6f;

        /// <summary>HUD свёрстан под нативный холст 1920x1080 (одна единица = один пиксель).</summary>
        private const float UI_SCALE = 1.2f;

        [Header("Cell Visual Resources")]
        public Sprite ClosedSprite;
        public Sprite HoverSprite;
        public Sprite PressedSprite;
        public Sprite RevealedSprite;
        public Sprite ExplodedSprite;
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
        public TMPro.TMP_FontAsset FontAsset;

        private CellView[,] _cellViews;
        private CellView _lastHintedCell;
        private int _currentWidth = 0;
        private int _currentHeight = 0;

        private void Start()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnGameInitialized += OnGameInitialized;
                GameController.Instance.OnBoardReset += OnBoardReset;
                GameController.Instance.OnCellUpdated += OnCellUpdated;
                GameController.Instance.OnMultipleCellsUpdated += OnMultipleCellsUpdated;
                GameController.Instance.OnDetonated += OnDetonated;
                GameController.Instance.OnHintGiven += OnHintGiven;
                GameController.Instance.OnCompassActivated += OnCompassActivated;

                if (GameController.Instance.CurrentDifficulty != null)
                {
                    OnGameInitialized(GameController.Instance.CurrentDifficulty);
                }
            }
        }

        private void OnDestroy()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnGameInitialized -= OnGameInitialized;
                GameController.Instance.OnBoardReset -= OnBoardReset;
                GameController.Instance.OnCellUpdated -= OnCellUpdated;
                GameController.Instance.OnMultipleCellsUpdated -= OnMultipleCellsUpdated;
                GameController.Instance.OnDetonated -= OnDetonated;
                GameController.Instance.OnHintGiven -= OnHintGiven;
                GameController.Instance.OnCompassActivated -= OnCompassActivated;
            }
        }

        private void Update()
        {
            var gc = GameController.Instance;
            if (gc == null || _cellViews == null || gc.ActiveOptions == null || !gc.ActiveOptions.FogOfWarEnabled)
                return;

            if (gc.Status != GameStatus.InProgress && gc.Status != GameStatus.Paused)
                return;

            for (int x = 0; x < _currentWidth; x++)
            {
                for (int y = 0; y < _currentHeight; y++)
                {
                    var cv = _cellViews[x, y];
                    if (cv == null) continue;
                    var data = cv.CurrentData;
                    if (data != null && data.State == CellState.Revealed && data.AdjacentMines > 0)
                    {
                        cv.ApplyNumberAlpha(gc.GetCellNumberAlpha(data));
                    }
                }
            }
        }

        private void OnCompassActivated(CellData exitCell, string directionLabel, int distance)
        {
            if (exitCell == null || _cellViews == null) return;

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = exitCell.X + dx;
                    int ny = exitCell.Y + dy;
                    if (nx >= 0 && nx < _currentWidth && ny >= 0 && ny < _currentHeight)
                    {
                        _cellViews[nx, ny]?.HighlightCompass(4.5f);
                    }
                }
            }
        }

        private void OnBoardReset()
        {
            if (_lastHintedCell != null)
            {
                _lastHintedCell.ClearHint();
                _lastHintedCell = null;
            }
        }

        private void OnHintGiven(CellData cellData)
        {
            if (cellData != null && _cellViews != null && cellData.X >= 0 && cellData.X < _currentWidth && cellData.Y >= 0 && cellData.Y < _currentHeight)
            {
                var target = _cellViews[cellData.X, cellData.Y];
                if (_lastHintedCell != null && _lastHintedCell != target)
                {
                    _lastHintedCell.ClearHint();
                }
                _lastHintedCell = target;
                target?.HighlightHint();
            }
        }

        public void ConfigureResources(Sprite closed, Sprite hover, Sprite pressed, Sprite revealed, Sprite exploded, Sprite flag, Sprite mine, Sprite falseFlag, TMPro.TMP_FontAsset font)
        {
            ClosedSprite = closed;
            HoverSprite = hover;
            PressedSprite = pressed;
            RevealedSprite = revealed;
            ExplodedSprite = exploded;
            FlagSprite = flag;
            MineSprite = mine;
            FalseFlagSprite = falseFlag;
            FontAsset = font;
        }

        public void ApplyThemePalette(ThemePalette palette)
        {
            if (palette == null) return;
            if (palette.CellClosed != null) ClosedSprite = palette.CellClosed;
            if (palette.CellHover != null) HoverSprite = palette.CellHover;
            if (palette.CellPressed != null) PressedSprite = palette.CellPressed;
            if (palette.CellRevealed != null) RevealedSprite = palette.CellRevealed;
            if (palette.CellExploded != null) ExplodedSprite = palette.CellExploded;
            if (palette.IconFlag != null) FlagSprite = palette.IconFlag;
            if (palette.IconMine != null) MineSprite = palette.IconMine;
            if (palette.IconFalseFlag != null) FalseFlagSprite = palette.IconFalseFlag;

            if (_cellPrefab != null)
            {
                var prefabCv = _cellPrefab.GetComponent<CellView>();
                if (prefabCv != null)
                {
                    prefabCv.ApplyThemeSprites(ClosedSprite, HoverSprite, PressedSprite, RevealedSprite, ExplodedSprite, FlagSprite, MineSprite, FalseFlagSprite);
                }
            }

            if (_cellViews != null)
            {
                for (int x = 0; x < _currentWidth; x++)
                {
                    for (int y = 0; y < _currentHeight; y++)
                    {
                        var cv = _cellViews[x, y];
                        if (cv != null)
                        {
                            cv.ApplyThemeSprites(ClosedSprite, HoverSprite, PressedSprite, RevealedSprite, ExplodedSprite, FlagSprite, MineSprite, FalseFlagSprite);
                        }
                    }
                }
            }
            else
            {
                // Запасной вариант для превью в режиме редактирования, где _cellViews не сохраняется
                var cells = GetComponentsInChildren<CellView>(true);
                for (int i = 0; i < cells.Length; i++)
                {
                    cells[i]?.ApplyThemeSprites(ClosedSprite, HoverSprite, PressedSprite, RevealedSprite, ExplodedSprite, FlagSprite, MineSprite, FalseFlagSprite);
                }
            }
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

        public void SetCellPrefab(GameObject prefab)
        {
            _cellPrefab = prefab;
        }

        public void SetConsoleFrame(RectTransform frame)
        {
            _consoleFrame = frame;
        }

        private void OnGameInitialized(GameDifficulty difficulty)
        {
            BuildGrid(difficulty.Width, difficulty.Height);
        }

        public void BuildGrid(int width, int height)
        {
            if (_gridContainer == null) _gridContainer = GetComponent<RectTransform>();

            if (_cellPrefab == null)
            {
                _cellPrefab = CreateCellTemplate();
            }

            // Очистка существующих клеток (в том числе в EditMode для предпросмотра)
            if (_gridContainer != null && _gridContainer.childCount > 0)
            {
                for (int i = _gridContainer.childCount - 1; i >= 0; i--)
                {
                    var child = _gridContainer.GetChild(i).gameObject;
                    if (child == _cellPrefab) continue;
                    if (Application.isPlaying) Destroy(child);
                    else DestroyImmediate(child);
                }
            }
            if (_cellViews != null)
            {
                for (int x = 0; x < _currentWidth; x++)
                {
                    for (int y = 0; y < _currentHeight; y++)
                    {
                        if (_cellViews[x, y] != null)
                        {
                            if (Application.isPlaying) Destroy(_cellViews[x, y].gameObject);
                            else DestroyImmediate(_cellViews[x, y].gameObject);
                        }
                    }
                }
            }

            _lastHintedCell = null;
            _currentWidth = width;
            _currentHeight = height;
            _cellViews = new CellView[width, height];

            float cellSize = AdjustGridAndFrame(width, height);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var cellObj = Instantiate(_cellPrefab, _gridContainer);
                    cellObj.name = $"Cell_{x}_{y}";
                    cellObj.SetActive(true);

                    var cellView = cellObj.GetComponent<CellView>();
                    cellView.ApplyThemeSprites(ClosedSprite, HoverSprite, PressedSprite, RevealedSprite, ExplodedSprite, FlagSprite, MineSprite, FalseFlagSprite);
                    cellView.ConfigureBonusSprites(ExitSprite, HeartSprite, ShieldSprite, PulseSprite, RadarSprite, LoupeSprite, CompassSprite, HintSprite);
                    cellView.Initialize(x, y, cellSize);
                    _cellViews[x, y] = cellView;
                }
            }
        }

        private float AdjustGridAndFrame(int width, int height)
        {
            float spacing = _cellSpacing;

            float maxCellW = (_availableWidth - (spacing * (width - 1))) / width;
            float maxCellH = (_availableHeight - (spacing * (height - 1))) / height;

            // Ограничено заданными границами с привязкой к целым пикселям для чёткой отрисовки
            float cellSize = Mathf.Floor(Mathf.Clamp(Mathf.Min(maxCellW, maxCellH), _minCellSize, _maxCellSize));

            if (_gridLayout != null)
            {
                _gridLayout.cellSize = new Vector2(cellSize, cellSize);
                _gridLayout.spacing = new Vector2(spacing, spacing);
                _gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                _gridLayout.constraintCount = width;
            }

            float totalGridW = width * cellSize + (width - 1) * spacing;
            float totalGridH = height * cellSize + (height - 1) * spacing;

            if (_gridContainer != null)
            {
                _gridContainer.sizeDelta = new Vector2(totalGridW, totalGridH);
                _gridContainer.anchoredPosition = Vector2.zero;
            }

            // Консольная панель прижимается к минному полю, чтобы HUD сохранял пропорции макета.
            if (_consoleFrame != null)
            {
                float deckW = Mathf.Clamp(totalGridW + 84f * UI_SCALE, 790f * UI_SCALE, 1344f * UI_SCALE);
                var frameRt = _consoleFrame;
                frameRt.sizeDelta = new Vector2(deckW, frameRt.sizeDelta.y);
            }

            return cellSize;
        }

        private void OnCellUpdated(CellData cellData)
        {
            if (cellData != null && cellData.X >= 0 && cellData.X < _currentWidth && cellData.Y >= 0 && cellData.Y < _currentHeight)
            {
                _cellViews[cellData.X, cellData.Y]?.UpdateVisuals(cellData);
            }
        }

        private void OnMultipleCellsUpdated(List<CellData> cells)
        {
            if (cells == null) return;
            for (int i = 0; i < cells.Count; i++)
            {
                OnCellUpdated(cells[i]);
            }
        }

        private void OnDetonated(CellData hitCell)
        {
            if (hitCell != null)
            {
                OnCellUpdated(hitCell);
            }
        }

        private GameObject CreateCellTemplate()
        {
            var go = new GameObject("CellTemplate", typeof(RectTransform), typeof(Image), typeof(CellView));
            go.SetActive(false);
            go.transform.SetParent(transform, false);

            var img = go.GetComponent<Image>();
            img.sprite = ClosedSprite;
            img.type = Image.Type.Simple;

            var cellView = go.GetComponent<CellView>();
            cellView.ClosedSprite = ClosedSprite;
            cellView.HoverSprite = HoverSprite;
            cellView.PressedSprite = PressedSprite;
            cellView.RevealedSprite = RevealedSprite;
            cellView.ExplodedSprite = ExplodedSprite;
            cellView.FlagSprite = FlagSprite;
            cellView.MineSprite = MineSprite;
            cellView.FalseFlagSprite = FalseFlagSprite;

            // Дочерний объект иконки
            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(go.transform, false);
            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.5f);
            iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.sizeDelta = new Vector2(24, 24);
            var iconImg = iconGo.GetComponent<Image>();
            iconImg.raycastTarget = false;
            iconImg.preserveAspect = true;
            iconGo.SetActive(false);

            // Маленький бейдж бонуса (в правом верхнем углу, чтобы не перекрывать цифру)
            var badgeGo = new GameObject("BonusBadge", typeof(RectTransform), typeof(Image));
            badgeGo.transform.SetParent(go.transform, false);
            var badgeRt = badgeGo.GetComponent<RectTransform>();
            badgeRt.anchorMin = new Vector2(1f, 1f);
            badgeRt.anchorMax = new Vector2(1f, 1f);
            badgeRt.pivot = new Vector2(1f, 1f);
            badgeRt.anchoredPosition = new Vector2(-2f, -2f);
            badgeRt.sizeDelta = new Vector2(12f, 12f);
            var badgeImg = badgeGo.GetComponent<Image>();
            badgeImg.raycastTarget = false;
            badgeImg.preserveAspect = true;
            badgeGo.SetActive(false);
            cellView.SetBonusBadgeImage(badgeImg);

            // Дочерний объект текста с числом
            var textGo = new GameObject("NumberText", typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            var tmp = textGo.GetComponent<TMPro.TextMeshProUGUI>();
            if (FontAsset != null) tmp.font = FontAsset;
            tmp.alignment = TMPro.TextAlignmentOptions.Center;
            tmp.fontSize = 18;
            tmp.fontStyle = TMPro.FontStyles.Bold;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            tmp.overflowMode = TMPro.TextOverflowModes.Overflow;
            textGo.SetActive(false);

            // Связывание сериализованных полей в CellView
            var bgField = typeof(CellView).GetField("_bgImage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            bgField?.SetValue(cellView, img);

            var iconField = typeof(CellView).GetField("_iconImage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            iconField?.SetValue(cellView, iconImg);

            var textField = typeof(CellView).GetField("_numberText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            textField?.SetValue(cellView, tmp);

            return go;
        }
    }
}
