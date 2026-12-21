using System;

namespace Minesweeper.Core
{
    [Serializable]
    public class CellData
    {
        public int X;
        public int Y;
        public bool IsMine;
        public int AdjacentMines;
        public CellState State = CellState.Closed;
        public BonusType Bonus = BonusType.None;
        public bool BonusCollected = false;
        public bool IsExit = false;
        public bool IsScannedMine = false;
        public float RevealedAtTime = -1f;

        public CellData(int x, int y)
        {
            X = x;
            Y = y;
            IsMine = false;
            AdjacentMines = 0;
            State = CellState.Closed;
            Bonus = BonusType.None;
            BonusCollected = false;
            IsExit = false;
            IsScannedMine = false;
            RevealedAtTime = -1f;
        }

        public bool IsClosed => State == CellState.Closed;
        public bool IsFlagged => State == CellState.Flagged;
        public bool IsRevealed => State == CellState.Revealed;
    }
}
