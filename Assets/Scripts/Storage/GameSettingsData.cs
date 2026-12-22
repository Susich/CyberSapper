using System;
using Minesweeper.Core;

namespace Minesweeper.Storage
{
    [Serializable]
    public class GameSettingsData
    {
        public float SoundVolume = 0.8f;
        public bool IsMuted = false;
        public bool TimerTickEnabled = false;
        public DifficultyLevel Difficulty = DifficultyLevel.Beginner;
        public int CustomWidth = 16;
        public int CustomHeight = 16;
        public int CustomMines = 40;
        public string LastPlayerName = "CYBER_OPERATOR";

        // Модификаторы спринта 2
        public bool LivesEnabled = false;
        public int StartingLives = 3;
        public bool BonusesEnabled = false;
        public bool RescueModeEnabled = false;
        public int EnabledBonusesMask = (int)BonusMask.All;

        // Модификатор спринта 3: «Туман войны»
        public bool FogOfWarEnabled = false;
        public int FogFadeSeconds = GameModeOptions.DefaultFogFadeSeconds;

        // Тема оформления интерфейса
        public ThemeType Theme = ThemeType.Cyber;
    }
}
