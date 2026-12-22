using System;
using UnityEngine;
using Minesweeper.Core;

namespace Minesweeper.UI
{
    [Serializable]
    public class ThemePalette
    {
        public ThemeType Type;
        public string DisplayName;

        [Header("Core Colors")]
        public Color Background;
        public Color TopBar;
        public Color BottomBar;
        public Color SurfaceLowest;
        public Color SurfaceLow;
        public Color Surface;
        public Color SurfaceHigh;
        public Color Outline;

        [Header("Typography")]
        public Color TextPrimary;
        public Color TextSecondary;
        public Color TextOnAccent;
        public Color TextOnDanger;
        public Color TextCounterMines;
        public Color TextCounterTimer;

        [Header("Accents & Status")]
        public Color Accent;
        public Color AccentSoft;
        public Color SecondaryAccent;
        public Color StatusInProgress;
        public Color StatusVictory;
        public Color StatusDefeat;
        public Color StatusPaused;

        [Header("Dropdown & Modal")]
        public Color ModalBackdrop;
        public Color MenuBg;
        public Color MenuText;
        public Color MenuMuted;
        public Color MenuAccent;
        public Color TabActiveFallback;
        public Color TabInactiveFallback;
        public Color CardActiveBg;
        public Color CardInactiveBg;
        public Color DensityLow;
        public Color DensityOptimal;
        public Color DensityHigh;
        public Color DensityExtreme;
        public Color ToastBg;
        public Color SliderTrack;
        public Color ToggleBg;

        [Header("Board Effects")]
        public Color HintColor;
        public Color HintPulseColor;
        public Color CompassColor;
        public Color ExitBgColor;
        public Color[] NumberColors = new Color[8];

        [Header("Sprites (Panels & Controls)")]
        public Sprite BackgroundWallpaper;
        public Sprite PanelDeck;
        public Sprite PanelModal;
        public Sprite PanelDanger;
        public Sprite ButtonNormal;
        public Sprite ButtonAccent;
        public Sprite ButtonDanger;
        public Sprite TabActive;
        public Sprite CardActive;
        public Sprite SlotCounter;
        public Sprite SlotInset;
        public Sprite SlotMini;

        [Header("Sprites (Board Cells & Faces)")]
        public Sprite CellClosed;
        public Sprite CellHover;
        public Sprite CellPressed;
        public Sprite CellRevealed;
        public Sprite CellExploded;
        public Sprite IconFlag;
        public Sprite IconMine;
        public Sprite IconFalseFlag;
        public Sprite FaceNormal;
        public Sprite FaceAlert;
        public Sprite FaceWin;
        public Sprite FaceDefeat;

        [Header("Special Flags")]
        public bool IsLightTheme;
        public bool UseChristmasDecorations;
        public bool ClassicRedCounters;
        public Color RowRank1Bg;
        public Color RowRank2Bg;
        public Color RowRank3Bg;
        public Color RowDefaultBg;

        public Color GetNumberColor(int number)
        {
            if (NumberColors != null && number >= 1 && number <= NumberColors.Length)
            {
                return NumberColors[number - 1];
            }
            return TextPrimary;
        }

        private static Color Hex(string hex, float alpha = 1f)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                c.a = alpha;
                return c;
            }
            return new Color(1f, 1f, 1f, alpha);
        }

        public static ThemePalette CreateCyber()
        {
            return new ThemePalette
            {
                Type = ThemeType.Cyber,
                DisplayName = "Кибер",
                Background = Hex("#0B0E17"),
                TopBar = Hex("#0D121C"),
                BottomBar = Hex("#0A0E16"),
                SurfaceLowest = Hex("#070A11"),
                SurfaceLow = Hex("#111622"),
                Surface = Hex("#181E2B"),
                SurfaceHigh = Hex("#222A3A"),
                Outline = Hex("#2B3548"),
                TextPrimary = Hex("#E0FDFF"),
                TextSecondary = Hex("#929DB2"),
                TextOnAccent = Hex("#003B40"),
                TextOnDanger = Color.white,
                TextCounterMines = Hex("#F43F5E"),
                TextCounterTimer = Hex("#00F2FE"),
                Accent = Hex("#00F2FE"),
                AccentSoft = Hex("#00F2FE", 0.16f),
                SecondaryAccent = Hex("#38BDF8"),
                StatusInProgress = Hex("#00F2FE"),
                StatusVictory = Hex("#34D399"),
                StatusDefeat = Hex("#F43F5E"),
                StatusPaused = Hex("#FBBF24"),
                ModalBackdrop = new Color(0.02f, 0.03f, 0.05f, 0.86f),
                MenuBg = new Color(10f / 255f, 14f / 255f, 23f / 255f, 0.98f),
                MenuText = Hex("#E0FDFF"),
                MenuMuted = Hex("#94A3B8"),
                MenuAccent = Hex("#00F2FE"),
                TabActiveFallback = Hex("#00F2FE", 0.25f),
                TabInactiveFallback = new Color(13f / 255f, 17f / 255f, 26f / 255f, 0.9f),
                CardActiveBg = new Color(17f / 255f, 23f / 255f, 36f / 255f, 1f),
                CardInactiveBg = new Color(13f / 255f, 17f / 255f, 26f / 255f, 1f),
                DensityLow = Hex("#38BDF8"),
                DensityOptimal = Hex("#00F2FE"),
                DensityHigh = Hex("#FBBF24"),
                DensityExtreme = Hex("#F87171"),
                ToastBg = new Color(10f / 255f, 14f / 255f, 23f / 255f, 0.92f),
                SliderTrack = Hex("#222A3A"),
                ToggleBg = Hex("#161F2E"),
                HintColor = Hex("#FBBF24"),
                HintPulseColor = Hex("#FEF08A"),
                CompassColor = Hex("#34D399"),
                ExitBgColor = new Color(16f / 255f, 185f / 255f, 129f / 255f, 0.85f),
                NumberColors = new[]
                {
                    Hex("#00F2FE"), // 1
                    Hex("#00FF66"), // 2
                    Hex("#FF0055"), // 3
                    Hex("#6366F1"), // 4
                    Hex("#F59E0B"), // 5
                    Hex("#14B8A6"), // 6
                    Hex("#A855F7"), // 7
                    Hex("#64748B"), // 8
                },
                IsLightTheme = false,
                UseChristmasDecorations = false,
                ClassicRedCounters = false,
                RowRank1Bg = new Color(38f / 255f, 32f / 255f, 18f / 255f, 0.9f),
                RowRank2Bg = new Color(16f / 255f, 32f / 255f, 38f / 255f, 0.9f),
                RowRank3Bg = new Color(24f / 255f, 28f / 255f, 36f / 255f, 0.9f),
                RowDefaultBg = new Color(15f / 255f, 20f / 255f, 28f / 255f, 0.75f),
            };
        }

        public static ThemePalette CreateClassic()
        {
            return new ThemePalette
            {
                Type = ThemeType.Classic,
                DisplayName = "Классический",
                Background = Hex("#008080"),         // Фирменный бирюзовый фон Windows 95
                TopBar = Hex("#C0C0C0"),
                BottomBar = Hex("#C0C0C0"),
                SurfaceLowest = Hex("#DFDFDF"),
                SurfaceLow = Hex("#D4D0C8"),
                Surface = Hex("#C0C0C0"),
                SurfaceHigh = Hex("#E4E4E4"),
                Outline = Hex("#808080"),
                TextPrimary = Hex("#111111"),
                TextSecondary = Hex("#404040"),
                TextOnAccent = Color.white,
                TextOnDanger = Color.white,
                TextCounterMines = Hex("#FF1E1E"),
                TextCounterTimer = Hex("#FF1E1E"),
                Accent = Hex("#000080"),             // Классический тёмно-синий Win95
                AccentSoft = Hex("#000080", 0.14f),
                SecondaryAccent = Hex("#006666"),
                StatusInProgress = Hex("#000080"),
                StatusVictory = Hex("#008000"),
                StatusDefeat = Hex("#CC0000"),
                StatusPaused = Hex("#996600"),
                ModalBackdrop = new Color(0f, 0.16f, 0.16f, 0.55f),
                MenuBg = new Color(192f / 255f, 192f / 255f, 192f / 255f, 0.99f),
                MenuText = Hex("#111111"),
                MenuMuted = Hex("#4A4A4A"),
                MenuAccent = Hex("#000080"),
                TabActiveFallback = Hex("#000080", 0.18f),
                TabInactiveFallback = Hex("#C0C0C0", 0.95f),
                CardActiveBg = Hex("#D8E2F2"),
                CardInactiveBg = Hex("#C8C8C8"),
                DensityLow = Hex("#0066CC"),
                DensityOptimal = Hex("#008000"),
                DensityHigh = Hex("#B45309"),
                DensityExtreme = Hex("#CC0000"),
                ToastBg = new Color(255f / 255f, 255f / 255f, 224f / 255f, 0.96f),
                SliderTrack = Hex("#808080"),
                ToggleBg = Color.white,
                HintColor = Hex("#FACC15"),
                HintPulseColor = Hex("#FEF08A"),
                CompassColor = Hex("#16A34A"),
                ExitBgColor = Hex("#22C55E", 0.85f),
                NumberColors = new[]
                {
                    Hex("#0000FF"), // 1 синий
                    Hex("#008000"), // 2 зелёный
                    Hex("#FF0000"), // 3 красный
                    Hex("#000080"), // 4 тёмно-синий
                    Hex("#800000"), // 5 бордовый
                    Hex("#008080"), // 6 бирюзовый
                    Hex("#000000"), // 7 чёрный
                    Hex("#808080"), // 8 серый
                },
                IsLightTheme = true,
                UseChristmasDecorations = false,
                ClassicRedCounters = true,
                RowRank1Bg = new Color(245f / 255f, 232f / 255f, 180f / 255f, 0.95f),
                RowRank2Bg = new Color(206f / 255f, 222f / 255f, 240f / 255f, 0.95f),
                RowRank3Bg = new Color(224f / 255f, 214f / 255f, 206f / 255f, 0.95f),
                RowDefaultBg = new Color(236f / 255f, 236f / 255f, 236f / 255f, 0.92f),
            };
        }

        public static ThemePalette CreateChristmas()
        {
            return new ThemePalette
            {
                Type = ThemeType.MerryChristmas,
                DisplayName = "Мерри кристмас",
                Background = Hex("#0A1A26"),         // Глубокое зимнее ночное небо
                TopBar = Hex("#0C202A"),
                BottomBar = Hex("#091922"),
                SurfaceLowest = Hex("#07151D"),
                SurfaceLow = Hex("#102933"),
                Surface = Hex("#14333E"),
                SurfaceHigh = Hex("#1F4B57"),
                Outline = Hex("#5CA8C8"),            // Морозная ледяная окантовка
                TextPrimary = Hex("#F0F9FF"),        // Белоснежный
                TextSecondary = Hex("#A9CEDA"),      // Ледяной голубой
                TextOnAccent = Color.white,
                TextOnDanger = Color.white,
                TextCounterMines = Hex("#FF5C6C"),   // Клюквенно-красный
                TextCounterTimer = Hex("#FFD666"),   // Тёплое золото гирлянд
                Accent = Hex("#FFD666"),             // Праздничное золото
                AccentSoft = Hex("#FFD666", 0.18f),
                SecondaryAccent = Hex("#7DD3FC"),    // Ледяной бирюзовый
                StatusInProgress = Hex("#7DD3FC"),
                StatusVictory = Hex("#4ADE80"),
                StatusDefeat = Hex("#FF5C6C"),
                StatusPaused = Hex("#FFD666"),
                ModalBackdrop = new Color(0.02f, 0.06f, 0.10f, 0.84f),
                MenuBg = new Color(11f / 255f, 28f / 255f, 38f / 255f, 0.98f),
                MenuText = Hex("#F0F9FF"),
                MenuMuted = Hex("#9EC4D2"),
                MenuAccent = Hex("#FFD666"),
                TabActiveFallback = Hex("#FFD666", 0.22f),
                TabInactiveFallback = new Color(14f / 255f, 36f / 255f, 44f / 255f, 0.9f),
                CardActiveBg = new Color(24f / 255f, 68f / 255f, 76f / 255f, 1f),
                CardInactiveBg = new Color(12f / 255f, 32f / 255f, 40f / 255f, 1f),
                DensityLow = Hex("#7DD3FC"),
                DensityOptimal = Hex("#4ADE80"),
                DensityHigh = Hex("#FFD666"),
                DensityExtreme = Hex("#FF5C6C"),
                ToastBg = new Color(10f / 255f, 28f / 255f, 38f / 255f, 0.94f),
                SliderTrack = Hex("#1D4652"),
                ToggleBg = Hex("#0B2129"),
                HintColor = Hex("#FFD666"),
                HintPulseColor = Hex("#FFF3B0"),
                CompassColor = Hex("#4ADE80"),
                ExitBgColor = new Color(34f / 255f, 197f / 255f, 94f / 255f, 0.88f),
                NumberColors = new[]
                {
                    Hex("#7DD3FC"), // 1 ледяной синий
                    Hex("#4ADE80"), // 2 мятно-хвойный
                    Hex("#FF5C6C"), // 3 клюквенно-красный
                    Hex("#FFD666"), // 4 золотой
                    Hex("#F472B6"), // 5 сахарно-сливовый
                    Hex("#2DD4BF"), // 6 морозный бирюзовый
                    Hex("#F1F5F9"), // 7 серебристо-снежный
                    Hex("#94A3B8"), // 8 зимний серо-синий
                },
                IsLightTheme = false,
                UseChristmasDecorations = true,
                ClassicRedCounters = false,
                RowRank1Bg = new Color(56f / 255f, 42f / 255f, 18f / 255f, 0.92f),
                RowRank2Bg = new Color(18f / 255f, 46f / 255f, 56f / 255f, 0.92f),
                RowRank3Bg = new Color(46f / 255f, 22f / 255f, 30f / 255f, 0.92f),
                RowDefaultBg = new Color(14f / 255f, 34f / 255f, 44f / 255f, 0.82f),
            };
        }

        public static ThemePalette CreateLiquidGlass()
        {
            return new ThemePalette
            {
                Type = ThemeType.LiquidGlass,
                DisplayName = "Liquid Glass",
                Background = Hex("#DCE5F0"),         // Прохладная дневная дымка как запасной фон
                TopBar = new Color(1f, 1f, 1f, 0.68f),
                BottomBar = new Color(1f, 1f, 1f, 0.62f),
                SurfaceLowest = new Color(1f, 1f, 1f, 0.56f),
                SurfaceLow = new Color(1f, 1f, 1f, 0.44f),
                Surface = new Color(1f, 1f, 1f, 0.72f),
                SurfaceHigh = new Color(0.91f, 0.94f, 0.98f, 0.82f),
                Outline = new Color(28f / 255f, 28f / 255f, 30f / 255f, 0.14f),
                TextPrimary = Hex("#1C1C1E"),        // Основной текст в стиле Apple
                TextSecondary = Hex("#636366"),      // Вторичный текст в стиле Apple
                TextOnAccent = Color.white,
                TextOnDanger = Color.white,
                TextCounterMines = Hex("#D70015"),   // Системный красный
                TextCounterTimer = Hex("#007AFF"),   // Системный синий Apple
                Accent = Hex("#007AFF"),
                AccentSoft = new Color(0f, 122f / 255f, 1f, 0.12f),
                SecondaryAccent = Hex("#5856D6"),
                StatusInProgress = Hex("#007AFF"),
                StatusVictory = Hex("#248A3D"),
                StatusDefeat = Hex("#D70015"),
                StatusPaused = Hex("#B45309"),
                ModalBackdrop = new Color(0.76f, 0.82f, 0.90f, 0.42f),
                MenuBg = new Color(0.97f, 0.98f, 1f, 0.92f),
                MenuText = Hex("#1C1C1E"),
                MenuMuted = Hex("#636366"),
                MenuAccent = Hex("#007AFF"),
                TabActiveFallback = new Color(1f, 1f, 1f, 0.92f),
                TabInactiveFallback = new Color(1f, 1f, 1f, 0.0f),
                CardActiveBg = new Color(0.94f, 0.97f, 1f, 0.94f),
                CardInactiveBg = new Color(1f, 1f, 1f, 0.62f),
                DensityLow = Hex("#007AFF"),
                DensityOptimal = Hex("#248A3D"),
                DensityHigh = Hex("#B45309"),
                DensityExtreme = Hex("#D70015"),
                ToastBg = new Color(1f, 1f, 1f, 0.92f),
                SliderTrack = new Color(28f / 255f, 28f / 255f, 30f / 255f, 0.16f),
                ToggleBg = new Color(1f, 1f, 1f, 0.90f),
                HintColor = Hex("#F59E0B"),
                HintPulseColor = Hex("#FDE68A"),
                CompassColor = Hex("#30D158"),
                ExitBgColor = new Color(48f / 255f, 209f / 255f, 88f / 255f, 0.78f),
                NumberColors = new[]
                {
                    Hex("#007AFF"), // 1 системный синий
                    Hex("#248A3D"), // 2 системный зелёный
                    Hex("#D70015"), // 3 системный красный
                    Hex("#5856D6"), // 4 системный индиго
                    Hex("#9A3412"), // 5 тёплая сиена
                    Hex("#0E7490"), // 6 глубокий бирюзовый
                    Hex("#1C1C1E"), // 7 графитовый
                    Hex("#636366"), // 8 серо-синий
                },
                IsLightTheme = true,
                UseChristmasDecorations = false,
                ClassicRedCounters = false,
                RowRank1Bg = new Color(1f, 0.95f, 0.78f, 0.85f),
                RowRank2Bg = new Color(0.89f, 0.95f, 1f, 0.85f),
                RowRank3Bg = new Color(0.95f, 0.92f, 0.90f, 0.85f),
                RowDefaultBg = new Color(1f, 1f, 1f, 0.68f),
            };
        }
    }
}
