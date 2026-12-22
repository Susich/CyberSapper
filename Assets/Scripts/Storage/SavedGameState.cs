using System;
using System.Collections.Generic;
using Minesweeper.Core;

namespace Minesweeper.Storage
{
    [Serializable]
    public class SavedCellRecord
    {
        public int X;
        public int Y;
        public bool IsMine;
        public int AdjacentMines;
        public int State;
        public int Bonus;
        public bool BonusCollected;
        public bool IsExit;
        public bool IsScannedMine;
        public float RevealedAtTime = -1f;
    }

    [Serializable]
    public class SavedGameState
    {
        public DifficultyLevel Difficulty;
        public int Width;
        public int Height;
        public int TotalMines;
        public int FlagsCount;
        public int RevealedSafeCount;
        public float ElapsedTime;

        // Режимы и бонусы (спринт 2)
        public bool LivesEnabled;
        public int StartingLives = 3;
        public int CurrentLives = 3;
        public bool BonusesEnabled;
        public bool RescueModeEnabled;
        public int EnabledBonusesMask = (int)BonusMask.All;
        public int ShieldCharges;
        public int ScannerCharges;

        // Модификатор «Туман войны» (спринт 3)
        public bool FogOfWarEnabled;
        public int FogFadeSeconds = GameModeOptions.DefaultFogFadeSeconds;

        public List<SavedCellRecord> Cells = new List<SavedCellRecord>();

        public static SavedGameState Capture(
            MinesweeperBoard board,
            DifficultyLevel diff,
            float elapsedTime,
            GameModeOptions options = null,
            int currentLives = 1,
            int shieldCharges = 0,
            int scannerCharges = 0)
        {
            var state = new SavedGameState
            {
                Difficulty = diff,
                Width = board.Width,
                Height = board.Height,
                TotalMines = board.TotalMines,
                FlagsCount = board.FlagsCount,
                RevealedSafeCount = board.RevealedSafeCount,
                ElapsedTime = elapsedTime,
                LivesEnabled = options != null && options.LivesEnabled,
                StartingLives = options != null ? options.ClampedStartingLives : 3,
                CurrentLives = currentLives,
                BonusesEnabled = options != null && options.BonusesEnabled,
                RescueModeEnabled = options != null && options.RescueModeEnabled,
                EnabledBonusesMask = options != null ? options.EnabledBonusesMask : (int)BonusMask.All,
                ShieldCharges = shieldCharges,
                ScannerCharges = scannerCharges,
                FogOfWarEnabled = options != null && options.FogOfWarEnabled,
                FogFadeSeconds = options != null ? options.ClampedFogFadeSeconds : GameModeOptions.DefaultFogFadeSeconds
            };

            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var c = board.GetCell(x, y);
                    state.Cells.Add(new SavedCellRecord
                    {
                        X = c.X,
                        Y = c.Y,
                        IsMine = c.IsMine,
                        AdjacentMines = c.AdjacentMines,
                        State = (int)c.State,
                        Bonus = (int)c.Bonus,
                        BonusCollected = c.BonusCollected,
                        IsExit = c.IsExit,
                        IsScannedMine = c.IsScannedMine,
                        RevealedAtTime = c.RevealedAtTime
                    });
                }
            }
            return state;
        }

        public void RestoreTo(MinesweeperBoard board)
        {
            var grid = new CellData[Width, Height];
            foreach (var r in Cells)
            {
                var c = new CellData(r.X, r.Y)
                {
                    IsMine = r.IsMine,
                    AdjacentMines = r.AdjacentMines,
                    State = (CellState)r.State,
                    Bonus = (BonusType)r.Bonus,
                    BonusCollected = r.BonusCollected,
                    IsExit = r.IsExit,
                    IsScannedMine = r.IsScannedMine,
                    RevealedAtTime = r.RevealedAtTime
                };
                grid[r.X, r.Y] = c;
            }
            board.RestoreState(Width, Height, TotalMines, FlagsCount, RevealedSafeCount, grid);
        }
    }
}
