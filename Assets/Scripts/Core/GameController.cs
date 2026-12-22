using System;
using System.Collections.Generic;
using UnityEngine;
using Minesweeper.Storage;
using Minesweeper.Audio;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Minesweeper.Core
{
    public class GameController : MonoBehaviour
    {
        public static GameController Instance { get; private set; }

        public event Action<GameStatus> OnGameStatusChanged;
        public event Action<int> OnMineCounterChanged;
        public event Action<int> OnTimerChanged;
        public event Action<CellData> OnCellUpdated;
        public event Action<List<CellData>> OnMultipleCellsUpdated;
        public event Action<CellData> OnDetonated;
        public event Action<CellData> OnHintGiven;
        public event Action<GameDifficulty> OnGameInitialized;
        public event Action OnBoardReset;

        // События спринта 2 (жизни, щит, лупа, компас, уведомления о бонусах)
        public event Action<int, bool> OnLivesChanged;
        public event Action<int> OnShieldChanged;
        public event Action<int, bool> OnScannerChanged;
        public event Action<CellData, string, int> OnCompassActivated;
        public event Action<string, Color> OnStatusToast;

        // Событие спринта 3 («Туман войны»)
        public event Action<bool, int> OnFogOfWarChanged;

        // Событие смены темы оформления
        public event Action<ThemeType> OnThemeChanged;

        public GameStatus Status { get; private set; } = GameStatus.WaitingForStart;
        public ThemeType CurrentTheme => _settings != null ? _settings.Theme : ThemeType.Cyber;
        public MinesweeperBoard Board { get; private set; }
        public GameDifficulty CurrentDifficulty { get; private set; }
        public GameModeOptions ActiveOptions { get; private set; } = new GameModeOptions();
        public bool HasActiveModifiers => ActiveOptions != null && ActiveOptions.HasAnyModifier;
        public int CurrentLives { get; private set; } = 1;
        public int ShieldCharges { get; private set; } = 0;
        public int ScannerCharges { get; private set; } = 0;
        public bool IsScannerActive { get; private set; } = false;
        public bool LastVictoryByExit { get; private set; } = false;
        public string LastCompassDirection { get; private set; } = "";
        public int LastCompassDistance { get; private set; } = -1;
        public float ElapsedTime { get; private set; } = 0f;
        public int ElapsedSeconds => Mathf.Clamp((int)ElapsedTime, 0, 999);
        public int RemainingMines => Board != null ? Board.TotalMines - Board.FlagsCount - Board.ExplodedMinesCount : 0;

        // Статистика текущего раунда
        public int TotalClicks { get; private set; } = 0;
        public int TotalSafeClicks { get; private set; } = 0;
        public int HintsUsed { get; private set; } = 0;
        public CellData LastDetonatedCell { get; private set; }

        private SaveManager _saveManager;
        private GameSettingsData _settings;
        private HighScoresData _highScores;
        private int _lastTickedSecond = -1;
        private bool _isMouseDownOnBoard = false;
        private CellData _activeHintCell;

        public bool IsMouseDownOnBoard => _isMouseDownOnBoard;
        public SaveManager SaveMgr => _saveManager;
        public GameSettingsData Settings => _settings;
        public HighScoresData HighScores => _highScores;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _saveManager = new SaveManager();
            _settings = _saveManager.LoadSettings();
            _highScores = _saveManager.LoadHighScores();
        }

        private void Start()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.InitializeSettings(_settings.SoundVolume, _settings.IsMuted, _settings.TimerTickEnabled);
            }

            // Проверяем сохранённую незавершённую сессию (FR-037)
            OnThemeChanged?.Invoke(CurrentTheme);
            var savedSession = _saveManager.LoadSession();
            if (savedSession != null && savedSession.Cells != null && savedSession.Cells.Count > 0)
            {
                RestoreSavedSession(savedSession);
            }
            else
            {
                StartNewGame(_settings.Difficulty, _settings.CustomWidth, _settings.CustomHeight, _settings.CustomMines);
            }
        }

        private void Update()
        {
            if (Status == GameStatus.InProgress)
            {
                ElapsedTime += Time.deltaTime;
                if (ElapsedTime > 999f) ElapsedTime = 999f;

                int currentSec = ElapsedSeconds;
                if (currentSec != _lastTickedSecond)
                {
                    _lastTickedSecond = currentSec;
                    OnTimerChanged?.Invoke(currentSec);

                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayTimerTick();
                    }
                }
            }

            // Горячая клавиша быстрого перезапуска F2 / Space (FR-026, GDD 2.1.2)
            if (CheckRestartHotkeys())
            {
                RestartGame();
            }

            // Горячая клавиша переключения полноэкранного режима (F11)
            if (CheckFullscreenPressed())
            {
                Minesweeper.UI.WindowSizeGuard.ToggleFullscreen();
            }

            // Горячая клавиша подсказки (H)
            if (CheckHintHotkey())
            {
                GiveHint();
            }

            // Горячая клавиша активации лупы/сканера (Q)
            if (CheckScannerHotkey())
            {
                ToggleScannerMode();
            }
        }

        private bool CheckRestartHotkeys()
        {
            // Не срабатывать по горячей клавише, если поле ввода в фокусе
            if (UnityEngine.EventSystems.EventSystem.current != null && 
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject != null &&
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null)
            {
                return false;
            }

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && (Keyboard.current.f2Key.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame))
                return true;
#endif
            try
            {
                return Input.GetKeyDown(KeyCode.F2) || Input.GetKeyDown(KeyCode.Space);
            }
            catch
            {
                return false;
            }
        }

        private bool CheckFullscreenPressed()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.f11Key.wasPressedThisFrame)
                return true;
#endif
            try
            {
                return Input.GetKeyDown(KeyCode.F11);
            }
            catch
            {
                return false;
            }
        }

        private bool CheckHintHotkey()
        {
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject != null &&
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null)
            {
                return false;
            }

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
                return true;
#endif
            try
            {
                return Input.GetKeyDown(KeyCode.H);
            }
            catch
            {
                return false;
            }
        }

        private bool CheckScannerHotkey()
        {
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject != null &&
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<TMPro.TMP_InputField>() != null)
            {
                return false;
            }

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
                return true;
#endif
            try
            {
                return Input.GetKeyDown(KeyCode.Q);
            }
            catch
            {
                return false;
            }
        }

        public void ToggleScannerMode()
        {
            if (Status != GameStatus.InProgress || Board == null || !Board.IsGenerated) return;
            if (ScannerCharges <= 0)
            {
                IsScannerActive = false;
                OnScannerChanged?.Invoke(ScannerCharges, false);
                return;
            }

            IsScannerActive = !IsScannerActive;
            OnScannerChanged?.Invoke(ScannerCharges, IsScannerActive);
            if (IsScannerActive)
            {
                OnStatusToast?.Invoke("ЛУПА АКТИВНА: ВЫБЕРИТЕ ЗАКРЫТУЮ КЛЕТКУ", new Color(192f / 255f, 132f / 255f, 252f / 255f));
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play(SoundType.Scanner);
                }
            }
        }

        public void GiveHint()
        {
            GiveHint(false);
        }

        public void GiveHint(bool isFree)
        {
            if (Status != GameStatus.InProgress || Board == null || !Board.IsGenerated) return;

            CellData exclude = (_activeHintCell != null &&
                                (_activeHintCell.State == CellState.Closed || _activeHintCell.State == CellState.Flagged) &&
                                !_activeHintCell.IsMine)
                ? _activeHintCell
                : null;

            var candidate = Board.FindHintCell(exclude);
            if (candidate == null) return;

            if (candidate == _activeHintCell)
            {
                OnHintGiven?.Invoke(candidate);
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play(SoundType.Hint);
                }
                return;
            }

            _activeHintCell = candidate;
            if (!isFree)
            {
                HintsUsed++;

                // Штраф +5 секунд согласно GDD 9.2
                ElapsedTime = Mathf.Min(ElapsedTime + 5f, 999f);
                OnTimerChanged?.Invoke(ElapsedSeconds);
            }

            OnHintGiven?.Invoke(candidate);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play(SoundType.Hint);
            }
        }

        public void SetTheme(ThemeType theme)
        {
            if (_settings == null) _settings = new GameSettingsData();
            if (_settings.Theme == theme) return;
            _settings.Theme = theme;
            _saveManager?.SaveSettings(_settings);
            OnThemeChanged?.Invoke(theme);
        }

        public void PreviewTheme(ThemeType theme)
        {
            OnThemeChanged?.Invoke(theme);
        }

        public void ApplyModeSettings(
            bool livesEnabled,
            int startingLives,
            bool bonusesEnabled,
            bool rescueModeEnabled,
            int enabledBonusesMask = (int)BonusMask.All,
            bool fogOfWarEnabled = false,
            int fogFadeSeconds = GameModeOptions.DefaultFogFadeSeconds)
        {
            _settings.LivesEnabled = livesEnabled;
            _settings.StartingLives = Mathf.Clamp(startingLives, GameModeOptions.MinStartingLives, GameModeOptions.MaxLives);
            _settings.BonusesEnabled = bonusesEnabled;
            _settings.RescueModeEnabled = rescueModeEnabled;
            _settings.EnabledBonusesMask = enabledBonusesMask;
            _settings.FogOfWarEnabled = fogOfWarEnabled;
            _settings.FogFadeSeconds = Mathf.Clamp(fogFadeSeconds, GameModeOptions.MinFogFadeSeconds, GameModeOptions.MaxFogFadeSeconds);
            _saveManager.SaveSettings(_settings);
        }

        public float GetCellNumberAlpha(CellData data)
        {
            if (data == null || data.State != CellState.Revealed || data.AdjacentMines <= 0)
                return 1f;
            if (ActiveOptions == null || !ActiveOptions.FogOfWarEnabled)
                return 1f;
            if (Status == GameStatus.Victory || Status == GameStatus.Defeat)
                return 1f;
            if (data.RevealedAtTime < 0f)
                return 1f;
            return ActiveOptions.GetFogAlpha(ElapsedTime - data.RevealedAtTime);
        }

        private void StampRevealTimes(List<CellData> cells)
        {
            if (cells == null) return;
            for (int i = 0; i < cells.Count; i++)
            {
                var c = cells[i];
                if (c != null && c.State == CellState.Revealed && !c.IsMine && !c.IsExit && c.RevealedAtTime < 0f)
                {
                    c.RevealedAtTime = ElapsedTime;
                }
            }
        }

        public void StartNewGame(DifficultyLevel level, int customW = 9, int customH = 9, int customMines = 10)
        {
            CurrentDifficulty = GameDifficulty.Create(level, customW, customH, customMines);
            _settings.Difficulty = level;
            if (level == DifficultyLevel.Custom)
            {
                _settings.CustomWidth = CurrentDifficulty.Width;
                _settings.CustomHeight = CurrentDifficulty.Height;
                _settings.CustomMines = CurrentDifficulty.Mines;
            }
            _saveManager.SaveSettings(_settings);

            ResetGame();
        }

        public void RestartGame()
        {
            ResetGame();
        }

        private void ResetGame()
        {
            _saveManager.ClearSession();

            ActiveOptions = new GameModeOptions
            {
                LivesEnabled = _settings.LivesEnabled,
                StartingLives = _settings.StartingLives,
                BonusesEnabled = _settings.BonusesEnabled,
                RescueModeEnabled = _settings.RescueModeEnabled,
                EnabledBonusesMask = _settings.EnabledBonusesMask,
                FogOfWarEnabled = _settings.FogOfWarEnabled,
                FogFadeSeconds = _settings.FogFadeSeconds
            };

            CurrentLives = ActiveOptions.LivesEnabled ? ActiveOptions.ClampedStartingLives : 1;
            ShieldCharges = 0;
            ScannerCharges = 0;
            IsScannerActive = false;
            LastVictoryByExit = false;
            LastCompassDirection = "";
            LastCompassDistance = -1;

            Board = new MinesweeperBoard(CurrentDifficulty.Width, CurrentDifficulty.Height, CurrentDifficulty.Mines);
            ElapsedTime = 0f;
            _lastTickedSecond = 0;
            TotalClicks = 0;
            TotalSafeClicks = 0;
            HintsUsed = 0;
            LastDetonatedCell = null;
            _activeHintCell = null;
            _isMouseDownOnBoard = false;

            Status = GameStatus.WaitingForStart;

            OnBoardReset?.Invoke();
            OnGameInitialized?.Invoke(CurrentDifficulty);
            OnMineCounterChanged?.Invoke(RemainingMines);
            OnTimerChanged?.Invoke(0);
            OnLivesChanged?.Invoke(CurrentLives, ActiveOptions.LivesEnabled);
            OnShieldChanged?.Invoke(ShieldCharges);
            OnScannerChanged?.Invoke(ScannerCharges, IsScannerActive);
            OnFogOfWarChanged?.Invoke(ActiveOptions.FogOfWarEnabled, ActiveOptions.ClampedFogFadeSeconds);
            OnGameStatusChanged?.Invoke(Status);
        }

        public void SetMouseDownOnBoard(bool isDown)
        {
            if (Status == GameStatus.WaitingForStart || Status == GameStatus.InProgress)
            {
                _isMouseDownOnBoard = isDown;
                OnGameStatusChanged?.Invoke(Status);
            }
        }

        public void OnCellLeftClick(int x, int y)
        {
            if (Status == GameStatus.Paused)
            {
                ResumeGame();
            }

            if (Status != GameStatus.WaitingForStart && Status != GameStatus.InProgress)
                return;

            TotalClicks++;

            // Первый клик: генерация с безопасным первым кликом (FR-003, FR-004)
            if (Status == GameStatus.WaitingForStart)
            {
                Board.GenerateBoard(x, y, null, ActiveOptions);
                Status = GameStatus.InProgress;
                _lastTickedSecond = 0;
                OnGameStatusChanged?.Invoke(Status);
            }

            // Активный режим Лупы (Сканера)
            if (IsScannerActive && ScannerCharges > 0 && Status == GameStatus.InProgress)
            {
                UseScannerOnCell(x, y);
                return;
            }

            bool canSurvive = CanSurviveMineHit();
            var result = Board.Reveal(x, y, canSurvive);
            ProcessRevealResult(result);
        }

        private bool CanSurviveMineHit()
        {
            if (ActiveOptions != null && ActiveOptions.LivesEnabled)
            {
                return CurrentLives > 1;
            }
            return ShieldCharges > 0;
        }

        private void UseScannerOnCell(int x, int y)
        {
            var cell = Board.GetCell(x, y);
            if (cell == null || cell.State == CellState.Revealed || cell.State == CellState.Exploded)
            {
                return;
            }

            ScannerCharges = Mathf.Max(0, ScannerCharges - 1);
            IsScannerActive = false;
            OnScannerChanged?.Invoke(ScannerCharges, false);

            if (cell.IsMine)
            {
                Board.MarkScannedMine(x, y);
                OnCellUpdated?.Invoke(cell);
                OnMineCounterChanged?.Invoke(RemainingMines);
                OnStatusToast?.Invoke("ЛУПА: МИНА ОБНАРУЖЕНА (ФЛАГ)", new Color(251f / 255f, 191f / 255f, 36f / 255f));
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play(SoundType.Scanner);
                }
            }
            else
            {
                if (cell.State == CellState.Flagged)
                {
                    Board.ToggleFlag(x, y);
                    OnCellUpdated?.Invoke(cell);
                    OnMineCounterChanged?.Invoke(RemainingMines);
                }
                OnStatusToast?.Invoke("ЛУПА: КЛЕТКА БЕЗОПАСНА", new Color(52f / 255f, 211f / 255f, 153f / 255f));
                var result = Board.Reveal(x, y, CanSurviveMineHit());
                ProcessRevealResult(result);
            }
        }

        public void OnCellRightClick(int x, int y)
        {
            if (Status == GameStatus.Paused)
            {
                ResumeGame();
            }

            if (Status != GameStatus.WaitingForStart && Status != GameStatus.InProgress)
                return;

            TotalClicks++;
            int delta = Board.ToggleFlag(x, y);
            if (delta != 0)
            {
                var cell = Board.GetCell(x, y);
                OnCellUpdated?.Invoke(cell);
                OnMineCounterChanged?.Invoke(RemainingMines);

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play(delta > 0 ? SoundType.Flag : SoundType.Unflag);
                }
            }
        }

        public void OnCellChordClick(int x, int y)
        {
            if (Status != GameStatus.InProgress) return;

            TotalClicks++;
            var result = Board.Chord(x, y, CanSurviveMineHit());
            ProcessRevealResult(result);
        }

        private void ProcessRevealResult(RevealResult result)
        {
            if (_activeHintCell != null && _activeHintCell.State != CellState.Closed && _activeHintCell.State != CellState.Flagged)
            {
                _activeHintCell = null;
            }

            if (result.RevealedCells == null || result.RevealedCells.Count == 0)
                return;

            if (result.IsMineDetonated)
            {
                LastDetonatedCell = result.DetonatedCell;

                if (result.SurvivedMine)
                {
                    bool usedShield = !(ActiveOptions != null && ActiveOptions.LivesEnabled);
                    if (usedShield)
                    {
                        ShieldCharges = Mathf.Max(0, ShieldCharges - 1);
                        OnShieldChanged?.Invoke(ShieldCharges);
                        OnStatusToast?.Invoke("ЩИТ ПОГЛОТИЛ ВЗРЫВ!", new Color(56f / 255f, 189f / 255f, 248f / 255f));
                        if (AudioManager.Instance != null)
                        {
                            AudioManager.Instance.Play(SoundType.ShieldBreak);
                        }
                    }
                    else
                    {
                        CurrentLives = Mathf.Max(0, CurrentLives - 1);
                        OnLivesChanged?.Invoke(CurrentLives, true);
                        OnStatusToast?.Invoke($"МИНА! ОСТАЛОСЬ ЖИЗНЕЙ: {CurrentLives}", new Color(248f / 255f, 113f / 255f, 113f / 255f));
                        if (AudioManager.Instance != null)
                        {
                            AudioManager.Instance.Play(SoundType.Explosion);
                        }
                    }

                    OnDetonated?.Invoke(LastDetonatedCell);
                    OnMultipleCellsUpdated?.Invoke(result.RevealedCells);
                    OnMineCounterChanged?.Invoke(RemainingMines);
                    return;
                }

                // Окончательное поражение
                if (ActiveOptions != null && ActiveOptions.LivesEnabled)
                {
                    CurrentLives = 0;
                    OnLivesChanged?.Invoke(0, true);
                }

                Status = GameStatus.Defeat;
                IsScannerActive = false;
                OnScannerChanged?.Invoke(ScannerCharges, false);
                _isMouseDownOnBoard = false;
                _saveManager.ClearSession();

                OnDetonated?.Invoke(LastDetonatedCell);

                var allBoardCells = GetAllBoardCells();
                OnMultipleCellsUpdated?.Invoke(allBoardCells.Count > 0 ? allBoardCells : result.RevealedCells);
                OnGameStatusChanged?.Invoke(Status);

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play(SoundType.Explosion);
                }
                return;
            }

            // Безопасное открытие (и обработка бонусов)
            TotalSafeClicks += result.RevealedCells.Count;
            StampRevealTimes(result.RevealedCells);
            OnMultipleCellsUpdated?.Invoke(result.RevealedCells);

            bool isVictory = result.IsVictory;
            bool exitFound = result.ExitFound;

            if (!isVictory && result.CollectedBonuses != null && result.CollectedBonuses.Count > 0)
            {
                ApplyCollectedBonuses(result.CollectedBonuses, ref isVictory, ref exitFound);
            }

            if (isVictory)
            {
                LastVictoryByExit = exitFound;
                Status = GameStatus.Victory;
                IsScannerActive = false;
                OnScannerChanged?.Invoke(ScannerCharges, false);
                _isMouseDownOnBoard = false;
                _saveManager.ClearSession();

                var allBoardCells = GetAllBoardCells();
                OnMultipleCellsUpdated?.Invoke(allBoardCells.Count > 0 ? allBoardCells : result.RevealedCells);
                OnMineCounterChanged?.Invoke(RemainingMines);
                OnGameStatusChanged?.Invoke(Status);

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play(exitFound ? SoundType.ExitFound : SoundType.Victory);
                }
            }
            else
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play(result.RevealedCells.Count > 1 ? SoundType.Cascade : SoundType.Click);
                }
            }
        }

        private List<CellData> GetAllBoardCells()
        {
            var allBoardCells = new List<CellData>();
            if (Board != null)
            {
                for (int gx = 0; gx < Board.Width; gx++)
                {
                    for (int gy = 0; gy < Board.Height; gy++)
                    {
                        allBoardCells.Add(Board.GetCell(gx, gy));
                    }
                }
            }
            return allBoardCells;
        }

        private void ApplyCollectedBonuses(List<CellData> initialBonuses, ref bool isVictory, ref bool exitFound)
        {
            var queue = new Queue<CellData>(initialBonuses);
            bool anyBonusSound = false;
            int safetyIterations = 0;

            while (queue.Count > 0 && safetyIterations++ < 64)
            {
                var bonusCell = queue.Dequeue();
                if (bonusCell == null) continue;

                switch (bonusCell.Bonus)
                {
                    case BonusType.ExtraLife:
                        if (ActiveOptions != null && ActiveOptions.LivesEnabled && CurrentLives < GameModeOptions.MaxLives)
                        {
                            CurrentLives++;
                            OnLivesChanged?.Invoke(CurrentLives, true);
                            OnStatusToast?.Invoke($"БОНУС: +1 ЖИЗНЬ ({CurrentLives}/{GameModeOptions.MaxLives})", new Color(244f / 255f, 63f / 255f, 94f / 255f));
                        }
                        else
                        {
                            ScannerCharges++;
                            OnScannerChanged?.Invoke(ScannerCharges, IsScannerActive);
                            OnStatusToast?.Invoke("ЖИЗНИ МАКС → +1 ЛУПА [Q]", new Color(192f / 255f, 132f / 255f, 252f / 255f));
                        }
                        anyBonusSound = true;
                        break;

                    case BonusType.Shield:
                        ShieldCharges++;
                        OnShieldChanged?.Invoke(ShieldCharges);
                        OnStatusToast?.Invoke($"БОНУС: +1 ЩИТ (ЗАРЯДОВ: {ShieldCharges})", new Color(56f / 255f, 189f / 255f, 248f / 255f));
                        anyBonusSound = true;
                        break;

                    case BonusType.AreaReveal:
                        var areaResult = Board.RevealAreaAround(bonusCell.X, bonusCell.Y);
                        if (areaResult.RevealedCells != null && areaResult.RevealedCells.Count > 0)
                        {
                            TotalSafeClicks += areaResult.RevealedCells.Count;
                            StampRevealTimes(areaResult.RevealedCells);
                            OnMultipleCellsUpdated?.Invoke(areaResult.RevealedCells);
                        }
                        if (areaResult.ExitFound) exitFound = true;
                        if (areaResult.IsVictory) isVictory = true;
                        if (areaResult.CollectedBonuses != null && !isVictory)
                        {
                            foreach (var nb in areaResult.CollectedBonuses)
                            {
                                queue.Enqueue(nb);
                            }
                        }
                        OnStatusToast?.Invoke("БОНУС: ИМПУЛЬС 3×3", new Color(0f, 242f / 255f, 254f / 255f));
                        anyBonusSound = true;
                        break;

                    case BonusType.MineRadar:
                        var flaggedMine = Board.FlagNearestUnflaggedMine(bonusCell.X, bonusCell.Y);
                        if (flaggedMine != null)
                        {
                            OnCellUpdated?.Invoke(flaggedMine);
                            OnMineCounterChanged?.Invoke(RemainingMines);
                            OnStatusToast?.Invoke("БОНУС: РАДАР ПОМЕТИЛ МИНУ", new Color(251f / 255f, 191f / 255f, 36f / 255f));
                        }
                        else
                        {
                            OnStatusToast?.Invoke("РАДАР: ВСЕ МИНЫ УЖЕ ОТМЕЧЕНЫ", new Color(251f / 255f, 191f / 255f, 36f / 255f));
                        }
                        anyBonusSound = true;
                        break;

                    case BonusType.Scanner:
                        ScannerCharges++;
                        OnScannerChanged?.Invoke(ScannerCharges, IsScannerActive);
                        OnStatusToast?.Invoke($"БОНУС: +1 ЛУПА [Q] (ВСЕГО: {ScannerCharges})", new Color(192f / 255f, 132f / 255f, 252f / 255f));
                        anyBonusSound = true;
                        break;

                    case BonusType.ExitCompass:
                        if (Board.HasExit)
                        {
                            var exitCell = Board.GetCell(Board.ExitX, Board.ExitY);
                            string dir = GetCompassDirection(bonusCell.X, bonusCell.Y, Board.ExitX, Board.ExitY);
                            int dist = Math.Abs(Board.ExitX - bonusCell.X) + Math.Abs(Board.ExitY - bonusCell.Y);
                            LastCompassDirection = dir;
                            LastCompassDistance = dist;
                            OnCompassActivated?.Invoke(exitCell, dir, dist);
                            OnStatusToast?.Invoke($"КОМПАС ВЫХОДА: {dir} • {dist} КЛ.", new Color(52f / 255f, 211f / 255f, 153f / 255f));
                        }
                        anyBonusSound = true;
                        break;

                    case BonusType.FreeHint:
                        GiveHint(isFree: true);
                        OnStatusToast?.Invoke("БОНУС: БЕСПЛАТНАЯ ПОДСКАЗКА", new Color(52f / 255f, 211f / 255f, 153f / 255f));
                        anyBonusSound = true;
                        break;
                }

                if (isVictory) break;
            }

            if (anyBonusSound && AudioManager.Instance != null)
            {
                AudioManager.Instance.Play(SoundType.Bonus);
            }
        }

        private static string GetCompassDirection(int fromX, int fromY, int toX, int toY)
        {
            int dx = toX - fromX;
            int dy = toY - fromY;
            if (dx == 0 && dy == 0) return "ЗДЕСЬ";

            string v = dy < 0 ? "С" : (dy > 0 ? "Ю" : "");
            string h = dx < 0 ? "З" : (dx > 0 ? "В" : "");
            string arrow = "";
            if (dy < 0 && dx == 0) arrow = "↑";
            else if (dy > 0 && dx == 0) arrow = "↓";
            else if (dy == 0 && dx < 0) arrow = "←";
            else if (dy == 0 && dx > 0) arrow = "→";
            else if (dy < 0 && dx > 0) arrow = "↗";
            else if (dy < 0 && dx < 0) arrow = "↖";
            else if (dy > 0 && dx > 0) arrow = "↘";
            else if (dy > 0 && dx < 0) arrow = "↙";

            return $"{arrow} {v}{h}";
        }

        public void PauseGame()
        {
            if (Status == GameStatus.InProgress)
            {
                Status = GameStatus.Paused;
                OnGameStatusChanged?.Invoke(Status);
                SaveCurrentSession();
            }
        }

        public void ResumeGame()
        {
            if (Status == GameStatus.Paused)
            {
                Status = GameStatus.InProgress;
                OnGameStatusChanged?.Invoke(Status);
            }
        }

        public void TogglePause()
        {
            if (Status == GameStatus.InProgress)
                PauseGame();
            else if (Status == GameStatus.Paused)
                ResumeGame();
        }

        /// <summary>
        /// Приостанавливает раунд для информационного модального окна.
        /// Возвращает true только если этот вызов действительно приостановил идущую игру, чтобы модальное окно
        /// могло восстановить то же самое состояние при закрытии (issue #4 - вручную приостановленная игра
        /// должна оставаться на паузе после закрытия модального окна).
        /// </summary>
        public bool PauseForModal()
        {
            if (Status != GameStatus.InProgress)
                return false;

            PauseGame();
            return true;
        }

        /// <summary>Возобновляет раунд после модального окна, но только если именно оно его приостановило.</summary>
        public void ResumeAfterModal(bool pausedByModal)
        {
            if (pausedByModal)
            {
                ResumeGame();
            }
        }

        private void SaveCurrentSession()
        {
            if (Status == GameStatus.InProgress || Status == GameStatus.Paused)
            {
                var session = SavedGameState.Capture(
                    Board,
                    CurrentDifficulty.Level,
                    ElapsedTime,
                    ActiveOptions,
                    CurrentLives,
                    ShieldCharges,
                    ScannerCharges);
                _saveManager.SaveSession(session);
            }
            else
            {
                _saveManager.ClearSession();
            }
        }

        private void RestoreSavedSession(SavedGameState session)
        {
            CurrentDifficulty = GameDifficulty.Create(session.Difficulty, session.Width, session.Height, session.TotalMines);
            ActiveOptions = new GameModeOptions
            {
                LivesEnabled = session.LivesEnabled,
                StartingLives = session.StartingLives > 0 ? session.StartingLives : 3,
                BonusesEnabled = session.BonusesEnabled,
                RescueModeEnabled = session.RescueModeEnabled,
                EnabledBonusesMask = session.EnabledBonusesMask,
                FogOfWarEnabled = session.FogOfWarEnabled,
                FogFadeSeconds = session.FogFadeSeconds > 0 ? session.FogFadeSeconds : GameModeOptions.DefaultFogFadeSeconds
            };
            CurrentLives = ActiveOptions.LivesEnabled ? Mathf.Max(1, session.CurrentLives) : 1;
            ShieldCharges = Mathf.Max(0, session.ShieldCharges);
            ScannerCharges = Mathf.Max(0, session.ScannerCharges);
            IsScannerActive = false;
            LastVictoryByExit = false;
            LastCompassDirection = "";
            LastCompassDistance = -1;

            Board = new MinesweeperBoard(session.Width, session.Height, session.TotalMines);
            session.RestoreTo(Board);

            ElapsedTime = session.ElapsedTime;
            _lastTickedSecond = ElapsedSeconds;
            HintsUsed = 0;
            _activeHintCell = null;

            // Восстановленная игра начинается в состоянии Paused до действия игрока (FR-037)
            Status = GameStatus.Paused;

            OnBoardReset?.Invoke();
            OnGameInitialized?.Invoke(CurrentDifficulty);
            OnMineCounterChanged?.Invoke(RemainingMines);
            OnTimerChanged?.Invoke(ElapsedSeconds);
            OnLivesChanged?.Invoke(CurrentLives, ActiveOptions.LivesEnabled);
            OnShieldChanged?.Invoke(ShieldCharges);
            OnScannerChanged?.Invoke(ScannerCharges, IsScannerActive);
            OnFogOfWarChanged?.Invoke(ActiveOptions.FogOfWarEnabled, ActiveOptions.ClampedFogFadeSeconds);
            OnGameStatusChanged?.Invoke(Status);

            // Уведомляем UI о восстановленных ячейках
            var allCells = GetAllBoardCells();
            OnMultipleCellsUpdated?.Invoke(allCells);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && Status == GameStatus.InProgress)
            {
                PauseGame();
            }
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause && Status == GameStatus.InProgress)
            {
                PauseGame();
            }
        }

        private void OnApplicationQuit()
        {
            SaveCurrentSession();
        }

        public float CalculateAccuracy()
        {
            if (TotalClicks == 0) return 100f;
            float acc = ((float)TotalSafeClicks / Mathf.Max(1, TotalClicks)) * 100f;
            return Mathf.Clamp(acc, 0f, 100f);
        }

        public float CalculateEfficiency()
        {
            if (ElapsedTime <= 0.05f) return 0f;
            return (float)Math.Round(TotalClicks / ElapsedTime, 2);
        }

        public bool CheckHighScoreEligibility()
        {
            if (HasActiveModifiers) return false;
            return _highScores.IsEligibleForHighScore(CurrentDifficulty.Level, ElapsedTime);
        }

        public int RegisterHighScore(string playerName)
        {
            // FR-023: от 1 до 16 символов, пробелы по краям обрезаются
            playerName = (playerName ?? "").Trim();
            if (string.IsNullOrWhiteSpace(playerName))
                playerName = "Player";

            if (playerName.Length > 16)
                playerName = playerName.Substring(0, 16);

            _settings.LastPlayerName = playerName;
            _saveManager.SaveSettings(_settings);

            var entry = new HighScoreEntry(
                playerName,
                (float)Math.Round(ElapsedTime, 2),
                DateTime.Now.ToString("dd.MM.yyyy"),
                (float)Math.Round(CalculateAccuracy(), 1),
                CalculateEfficiency(),
                DateTime.Now.ToString("HH:mm")
            );

            int rank = _highScores.AddScore(CurrentDifficulty.Level, entry);
            _saveManager.SaveHighScores(_highScores);
            return rank;
        }
    }
}
