using System;

namespace Minesweeper.Core
{
    [Serializable]
    public class GameModeOptions
    {
        public const int MinStartingLives = 2;
        public const int MaxLives = 5;

        public bool LivesEnabled = false;
        public int StartingLives = 3;
        public bool BonusesEnabled = false;
        public bool RescueModeEnabled = false;
        public int EnabledBonusesMask = (int)BonusMask.All;

        public bool HasAnyModifier => LivesEnabled || BonusesEnabled || RescueModeEnabled;

        public int ClampedStartingLives =>
            StartingLives < MinStartingLives ? MinStartingLives :
            (StartingLives > MaxLives ? MaxLives : StartingLives);

        public bool IsBonusAllowed(BonusType bonus)
        {
            var bit = bonus.ToMask();
            return bit != BonusMask.None && (EnabledBonusesMask & (int)bit) != 0;
        }

        public GameModeOptions Clone()
        {
            return new GameModeOptions
            {
                LivesEnabled = LivesEnabled,
                StartingLives = ClampedStartingLives,
                BonusesEnabled = BonusesEnabled,
                RescueModeEnabled = RescueModeEnabled,
                EnabledBonusesMask = EnabledBonusesMask
            };
        }
    }
}
