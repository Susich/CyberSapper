namespace Minesweeper.Core
{
    public enum ThemeType
    {
        Cyber = 0,
        Classic = 1,
        MerryChristmas = 2
    }

    public static class ThemeTypeExtensions
    {
        public static string GetDisplayName(this ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Classic: return "Классический";
                case ThemeType.MerryChristmas: return "Мерри кристмас";
                default: return "Кибер";
            }
        }

        public static string GetShortTag(this ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Classic: return "RETRO 95";
                case ThemeType.MerryChristmas: return "ЗИМА • ИНЕЙ";
                default: return "ПО УМОЛЧАНИЮ";
            }
        }

        public static ThemeType Next(this ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Cyber: return ThemeType.Classic;
                case ThemeType.Classic: return ThemeType.MerryChristmas;
                default: return ThemeType.Cyber;
            }
        }
    }
}
