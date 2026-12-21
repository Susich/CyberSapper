using System;

namespace Minesweeper.Core
{
    [Serializable]
    public class GameModeOptions
    {
        public const int MinStartingLives = 2;
        public const int MaxLives = 5;
        public const int MinFogFadeSeconds = 3;
        public const int MaxFogFadeSeconds = 15;
        public const int DefaultFogFadeSeconds = 6;
        public const float FogHoldFraction = 0.25f;

        public bool LivesEnabled = false;
        public int StartingLives = 3;
        public bool BonusesEnabled = false;
        public bool RescueModeEnabled = false;
        public int EnabledBonusesMask = (int)BonusMask.All;
        public bool FogOfWarEnabled = false;
        public int FogFadeSeconds = DefaultFogFadeSeconds;

        public bool HasAnyModifier => LivesEnabled || BonusesEnabled || RescueModeEnabled || FogOfWarEnabled;

        public int ClampedStartingLives =>
            StartingLives < MinStartingLives ? MinStartingLives :
            (StartingLives > MaxLives ? MaxLives : StartingLives);

        public int ClampedFogFadeSeconds =>
            FogFadeSeconds < MinFogFadeSeconds ? MinFogFadeSeconds :
            (FogFadeSeconds > MaxFogFadeSeconds ? MaxFogFadeSeconds : FogFadeSeconds);

        public float GetFogAlpha(float ageSeconds)
        {
            if (!FogOfWarEnabled || ageSeconds <= 0f) return 1f;
            float duration = ClampedFogFadeSeconds;
            if (ageSeconds >= duration) return 0f;

            float holdTime = duration * FogHoldFraction;
            if (ageSeconds <= holdTime) return 1f;

            float fadeDuration = duration - holdTime;
            if (fadeDuration <= 0.0001f) return 0f;

            float t = (ageSeconds - holdTime) / fadeDuration;
            return t >= 1f ? 0f : (t <= 0f ? 1f : 1f - t);
        }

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
                EnabledBonusesMask = EnabledBonusesMask,
                FogOfWarEnabled = FogOfWarEnabled,
                FogFadeSeconds = ClampedFogFadeSeconds
            };
        }
    }
}
