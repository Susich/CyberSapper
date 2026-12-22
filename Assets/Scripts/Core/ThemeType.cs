namespace Minesweeper.Core
{
    public enum ThemeType
    {
        Cyber = 0,
        Classic = 1,
        MerryChristmas = 2,
        LiquidGlass = 3
    }

    public static class ThemeTypeExtensions
    {
        public static string GetDisplayName(this ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Classic: return "Классический";
                case ThemeType.MerryChristmas: return "Мерри кристмас";
                case ThemeType.LiquidGlass: return "Liquid Glass";
                default: return "Кибер";
            }
        }

        public static string GetShortTag(this ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Classic: return "RETRO 95";
                case ThemeType.MerryChristmas: return "ЗИМА • ИНЕЙ";
                case ThemeType.LiquidGlass: return "СТЕКЛО";
                default: return "ПО УМОЛЧАНИЮ";
            }
        }

        public static ThemeType Next(this ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Cyber: return ThemeType.Classic;
                case ThemeType.Classic: return ThemeType.MerryChristmas;
                case ThemeType.MerryChristmas: return ThemeType.LiquidGlass;
                default: return ThemeType.Cyber;
            }
        }
    }
}
