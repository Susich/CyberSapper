using System;

namespace Minesweeper.Core
{
    public enum BonusType
    {
        None = 0,
        ExtraLife = 1,     // +1 жизнь (режим жизней)
        AreaReveal = 2,    // Безопасное раскрытие области 3x3
        MineRadar = 3,     // Сразу ставит флаг на ближайшую неотмеченную мину
        Scanner = 4,       // +1 заряд лупы (безопасный просмотр клетки)
        ExitCompass = 5,   // Компас выхода (только в режиме «Спасение»)
        FreeHint = 6,      // Бесплатная подсказка (без штрафа +5 сек)
        Shield = 7         // Щит (поглощает 1 подрыв при игре без жизней)
    }

    [Flags]
    public enum BonusMask
    {
        None = 0,
        ExtraLife = 1 << 0,
        AreaReveal = 1 << 1,
        MineRadar = 1 << 2,
        Scanner = 1 << 3,
        ExitCompass = 1 << 4,
        FreeHint = 1 << 5,
        Shield = 1 << 6,
        All = ExtraLife | AreaReveal | MineRadar | Scanner | ExitCompass | FreeHint | Shield
    }

    public static class BonusTypeExtensions
    {
        public static BonusMask ToMask(this BonusType bonus)
        {
            switch (bonus)
            {
                case BonusType.ExtraLife: return BonusMask.ExtraLife;
                case BonusType.AreaReveal: return BonusMask.AreaReveal;
                case BonusType.MineRadar: return BonusMask.MineRadar;
                case BonusType.Scanner: return BonusMask.Scanner;
                case BonusType.ExitCompass: return BonusMask.ExitCompass;
                case BonusType.FreeHint: return BonusMask.FreeHint;
                case BonusType.Shield: return BonusMask.Shield;
                default: return BonusMask.None;
            }
        }
    }
}
