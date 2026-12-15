using System;
using System.Collections.Generic;

namespace Minesweeper.Core
{
    public struct RevealResult
    {
        public bool IsMineDetonated;
        public bool SurvivedMine;
        public bool IsVictory;
        public bool ExitFound;
        public List<CellData> RevealedCells;
        public List<CellData> CollectedBonuses;
        public CellData DetonatedCell;
    }

    public class MinesweeperBoard
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int TotalMines { get; private set; }
        public int FlagsCount { get; private set; }
        public int ExplodedMinesCount { get; private set; }
        public int RevealedSafeCount { get; private set; }
        public bool IsGenerated { get; private set; }
        public bool HasExit { get; private set; }
        public int ExitX { get; private set; } = -1;
        public int ExitY { get; private set; } = -1;
        public bool BonusesPlaced { get; private set; }
        public int TotalBonuses { get; private set; }

        private CellData[,] _grid;

        public MinesweeperBoard(int width, int height, int mines)
        {
            Initialize(width, height, mines);
        }

        public void Initialize(int width, int height, int mines)
        {
            Width = width;
            Height = height;
            TotalMines = mines;
            FlagsCount = 0;
            ExplodedMinesCount = 0;
            RevealedSafeCount = 0;
            IsGenerated = false;
            HasExit = false;
            ExitX = -1;
            ExitY = -1;
            BonusesPlaced = false;
            TotalBonuses = 0;

            _grid = new CellData[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    _grid[x, y] = new CellData(x, y);
                }
            }
        }

        public CellData GetCell(int x, int y)
        {
            if (IsInBounds(x, y))
                return _grid[x, y];
            return null;
        }

        public bool IsInBounds(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        public void GenerateBoard(int firstClickX, int firstClickY, Random customRng = null)
        {
            GenerateBoard(firstClickX, firstClickY, customRng, null);
        }

        public void GenerateBoard(int firstClickX, int firstClickY, Random customRng, GameModeOptions options)
        {
            var rng = customRng ?? new Random();
            var eligibleCells = new List<CellData>();

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    // FR-004: Безопасный первый клик: нажатая ячейка и все 8 соседей не содержат мин
                    bool isProtected = Math.Abs(x - firstClickX) <= 1 && Math.Abs(y - firstClickY) <= 1;
                    if (!isProtected)
                    {
                        eligibleCells.Add(_grid[x, y]);
                    }
                }
            }

            // Запасной вариант для крайних случаев, когда мин больше, чем допустимых ячеек
            if (eligibleCells.Count < TotalMines)
            {
                eligibleCells.Clear();
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height; y++)
                    {
                        if (x != firstClickX || y != firstClickY)
                            eligibleCells.Add(_grid[x, y]);
                    }
                }
            }

            // Перемешивание Fisher-Yates
            for (int i = eligibleCells.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var temp = eligibleCells[i];
                eligibleCells[i] = eligibleCells[j];
                eligibleCells[j] = temp;
            }

            int placedMines = 0;
            int minesToPlace = Math.Min(TotalMines, eligibleCells.Count);
            for (int i = 0; i < minesToPlace; i++)
            {
                eligibleCells[i].IsMine = true;
                placedMines++;
            }
            TotalMines = placedMines;

            // Вычисляем соседние мины (FR-005)
            CalculateAdjacentMines();

            // Режим «Спасение»: размещение скрытого выхода на безопасной клетке подальше от старта
            if (options != null && options.RescueModeEnabled)
            {
                PlaceRescueExit(firstClickX, firstClickY, rng);
            }

            // Случайные бонусы на безопасных клетках (3-8% поля)
            if (options != null && options.BonusesEnabled)
            {
                PlaceBonuses(firstClickX, firstClickY, rng, options.LivesEnabled, HasExit, options.EnabledBonusesMask);
            }

            IsGenerated = true;
        }

        private void PlaceRescueExit(int firstClickX, int firstClickY, Random rng)
        {
            var candidates = new List<CellData>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var c = _grid[x, y];
                    if (c.IsMine) continue;
                    bool isProtected = Math.Abs(x - firstClickX) <= 1 && Math.Abs(y - firstClickY) <= 1;
                    if (!isProtected)
                    {
                        candidates.Add(c);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height; y++)
                    {
                        var c = _grid[x, y];
                        if (!c.IsMine && (x != firstClickX || y != firstClickY))
                            candidates.Add(c);
                    }
                }
            }

            if (candidates.Count == 0) return;

            // Сортируем по убыванию расстояния до первого клика и берём из дальней трети
            candidates.Sort((a, b) =>
            {
                int da = (a.X - firstClickX) * (a.X - firstClickX) + (a.Y - firstClickY) * (a.Y - firstClickY);
                int db = (b.X - firstClickX) * (b.X - firstClickX) + (b.Y - firstClickY) * (b.Y - firstClickY);
                return db.CompareTo(da);
            });

            int poolSize = Math.Max(1, candidates.Count / 3);
            var exitCell = candidates[rng.Next(poolSize)];
            exitCell.IsExit = true;
            exitCell.Bonus = BonusType.None;
            ExitX = exitCell.X;
            ExitY = exitCell.Y;
            HasExit = true;
        }

        private void PlaceBonuses(int firstClickX, int firstClickY, Random rng, bool livesEnabled, bool hasExit, int allowedBonusesMask)
        {
            var pool = new List<BonusType>();
            void TryAdd(BonusType b)
            {
                if ((allowedBonusesMask & (int)b.ToMask()) != 0)
                    pool.Add(b);
            }

            TryAdd(BonusType.AreaReveal);
            TryAdd(BonusType.MineRadar);
            TryAdd(BonusType.Scanner);
            TryAdd(BonusType.FreeHint);
            TryAdd(livesEnabled ? BonusType.ExtraLife : BonusType.Shield);
            if (hasExit)
            {
                TryAdd(BonusType.ExitCompass);
            }

            if (pool.Count == 0)
            {
                return;
            }

            var numberedCandidates = new List<CellData>();
            var emptyCandidates = new List<CellData>();

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var c = _grid[x, y];
                    if (c.IsMine || c.IsExit) continue;
                    bool isProtected = Math.Abs(x - firstClickX) <= 1 && Math.Abs(y - firstClickY) <= 1;
                    if (isProtected) continue;

                    if (c.AdjacentMines > 0)
                        numberedCandidates.Add(c);
                    else
                        emptyCandidates.Add(c);
                }
            }

            Shuffle(numberedCandidates, rng);
            Shuffle(emptyCandidates, rng);

            var candidates = new List<CellData>(numberedCandidates.Count + emptyCandidates.Count);
            candidates.AddRange(numberedCandidates);
            candidates.AddRange(emptyCandidates);

            if (candidates.Count == 0) return;

            // Целевое количество бонусов: ~5% безопасных клеток вне стартовой 3x3 зоны, но от 1 до 16
            int targetCount = (int)Math.Round(candidates.Count * 0.05);
            targetCount = Math.Max(1, Math.Min(16, Math.Min(targetCount, candidates.Count)));

            // Сначала гарантируем по одному из ключевых разрешённых бонусов режима
            var assignedTypes = new List<BonusType>(targetCount);
            var primaryBonus = livesEnabled ? BonusType.ExtraLife : BonusType.Shield;
            if (targetCount >= 2 && pool.Contains(primaryBonus))
            {
                assignedTypes.Add(primaryBonus);
            }
            if (hasExit && pool.Contains(BonusType.ExitCompass) && assignedTypes.Count < targetCount)
            {
                assignedTypes.Add(BonusType.ExitCompass);
            }
            if (pool.Contains(BonusType.Scanner) && assignedTypes.Count < targetCount)
            {
                assignedTypes.Add(BonusType.Scanner);
            }
            while (assignedTypes.Count < targetCount)
            {
                assignedTypes.Add(pool[rng.Next(pool.Count)]);
            }

            Shuffle(assignedTypes, rng);

            for (int i = 0; i < targetCount; i++)
            {
                candidates[i].Bonus = assignedTypes[i];
                candidates[i].BonusCollected = false;
            }

            BonusesPlaced = true;
            TotalBonuses = targetCount;
        }

        private static void Shuffle<T>(List<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        public void CalculateAdjacentMines()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (_grid[x, y].IsMine)
                    {
                        _grid[x, y].AdjacentMines = -1;
                        continue;
                    }

                    int count = 0;
                    foreach (var neighbor in GetNeighbors(x, y))
                    {
                        if (neighbor.IsMine)
                            count++;
                    }
                    _grid[x, y].AdjacentMines = count;
                }
            }
        }

        public IEnumerable<CellData> GetNeighbors(int x, int y)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx;
                    int ny = y + dy;
                    if (IsInBounds(nx, ny))
                    {
                        yield return _grid[nx, ny];
                    }
                }
            }
        }

        public RevealResult Reveal(int x, int y, bool surviveMineHit = false)
        {
            var result = new RevealResult
            {
                IsMineDetonated = false,
                SurvivedMine = false,
                IsVictory = false,
                ExitFound = false,
                RevealedCells = new List<CellData>(),
                CollectedBonuses = new List<CellData>()
            };

            if (!IsInBounds(x, y)) return result;
            var cell = _grid[x, y];

            // FR-009: Ячейка с флагом не открывается
            if (cell.State != CellState.Closed)
                return result;

            if (cell.IsMine)
            {
                cell.State = CellState.Exploded;
                ExplodedMinesCount++;
                result.IsMineDetonated = true;
                result.SurvivedMine = surviveMineHit;
                result.DetonatedCell = cell;
                result.RevealedCells.Add(cell);

                if (surviveMineHit)
                {
                    return result;
                }

                RevealAllMinesOnDefeat(x, y);

                for (int gx = 0; gx < Width; gx++)
                {
                    for (int gy = 0; gy < Height; gy++)
                    {
                        var c = _grid[gx, gy];
                        if (c.State == CellState.Exploded || c.State == CellState.FalseFlag || (c.IsMine && c.State == CellState.Revealed) || c.IsExit)
                        {
                            if (!result.RevealedCells.Contains(c))
                            {
                                result.RevealedCells.Add(c);
                            }
                        }
                    }
                }
                return result;
            }

            // Каскадное открытие BFS для пустых ячеек (FR-007)
            var queue = new Queue<CellData>();
            cell.State = CellState.Revealed;
            RevealedSafeCount++;
            result.RevealedCells.Add(cell);
            TryCollectBonus(cell, result.CollectedBonuses);
            if (cell.IsExit)
            {
                result.ExitFound = true;
            }

            if (cell.AdjacentMines == 0)
            {
                queue.Enqueue(cell);
            }

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var neighbor in GetNeighbors(current.X, current.Y))
                {
                    if (neighbor.State == CellState.Closed && !neighbor.IsMine)
                    {
                        neighbor.State = CellState.Revealed;
                        RevealedSafeCount++;
                        result.RevealedCells.Add(neighbor);
                        TryCollectBonus(neighbor, result.CollectedBonuses);
                        if (neighbor.IsExit)
                        {
                            result.ExitFound = true;
                        }

                        if (neighbor.AdjacentMines == 0)
                        {
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }

            // Проверка условия победы (FR-019 или найден выход в режиме «Спасение»)
            int totalSafeCells = (Width * Height) - TotalMines;
            if (result.ExitFound || RevealedSafeCount >= totalSafeCells)
            {
                result.IsVictory = true;
                FlagAllMinesOnVictory();
                for (int gx = 0; gx < Width; gx++)
                {
                    for (int gy = 0; gy < Height; gy++)
                    {
                        var c = _grid[gx, gy];
                        if ((c.IsMine || c.IsExit) && !result.RevealedCells.Contains(c))
                        {
                            result.RevealedCells.Add(c);
                        }
                    }
                }
            }

            return result;
        }

        private static void TryCollectBonus(CellData cell, List<CellData> collected)
        {
            if (cell.Bonus != BonusType.None && !cell.BonusCollected)
            {
                cell.BonusCollected = true;
                collected.Add(cell);
            }
        }

        /// <summary>Безопасно открывает все закрытые не-минные клетки в зоне 3x3 вокруг (centerX, centerY).</summary>
        public RevealResult RevealAreaAround(int centerX, int centerY)
        {
            var result = new RevealResult
            {
                IsMineDetonated = false,
                SurvivedMine = false,
                IsVictory = false,
                ExitFound = false,
                RevealedCells = new List<CellData>(),
                CollectedBonuses = new List<CellData>()
            };

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = centerX + dx;
                    int ny = centerY + dy;
                    if (!IsInBounds(nx, ny)) continue;
                    var target = _grid[nx, ny];
                    if (target.State == CellState.Closed && !target.IsMine)
                    {
                        var sub = Reveal(nx, ny, false);
                        if (sub.RevealedCells != null)
                        {
                            foreach (var c in sub.RevealedCells)
                            {
                                if (!result.RevealedCells.Contains(c))
                                    result.RevealedCells.Add(c);
                            }
                        }
                        if (sub.CollectedBonuses != null)
                        {
                            result.CollectedBonuses.AddRange(sub.CollectedBonuses);
                        }
                        if (sub.ExitFound) result.ExitFound = true;
                        if (sub.IsVictory)
                        {
                            result.IsVictory = true;
                            return result;
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>Находит ближайшую закрытую неотмеченную мину и сразу ставит на неё флаг.</summary>
        public CellData FlagNearestUnflaggedMine(int fromX, int fromY)
        {
            if (!IsGenerated) return null;

            CellData best = null;
            int bestDistSq = int.MaxValue;

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var c = _grid[x, y];
                    if (c.IsMine && c.State == CellState.Closed)
                    {
                        int distSq = (x - fromX) * (x - fromX) + (y - fromY) * (y - fromY);
                        if (distSq < bestDistSq)
                        {
                            bestDistSq = distSq;
                            best = c;
                        }
                    }
                }
            }

            if (best != null)
            {
                best.State = CellState.Flagged;
                FlagsCount++;
            }

            return best;
        }

        /// <summary>Помечает ячейку как безопасно просканированную мину (выставляет флаг без детонации).</summary>
        public bool MarkScannedMine(int x, int y)
        {
            if (!IsInBounds(x, y)) return false;
            var cell = _grid[x, y];
            if (!cell.IsMine) return false;

            cell.IsScannedMine = true;
            if (cell.State == CellState.Closed)
            {
                cell.State = CellState.Flagged;
                FlagsCount++;
            }
            return true;
        }

        public int ToggleFlag(int x, int y)
        {
            if (!IsInBounds(x, y)) return 0;
            var cell = _grid[x, y];

            if (cell.State == CellState.Closed)
            {
                cell.State = CellState.Flagged;
                FlagsCount++;
                return 1;
            }
            else if (cell.State == CellState.Flagged)
            {
                cell.State = CellState.Closed;
                FlagsCount--;
                return -1;
            }
            return 0;
        }

        public RevealResult Chord(int x, int y, bool surviveMineHit = false)
        {
            var result = new RevealResult
            {
                IsMineDetonated = false,
                SurvivedMine = false,
                IsVictory = false,
                ExitFound = false,
                RevealedCells = new List<CellData>(),
                CollectedBonuses = new List<CellData>()
            };

            if (!IsInBounds(x, y)) return result;
            var cell = _grid[x, y];

            if (cell.State != CellState.Revealed || cell.AdjacentMines <= 0)
                return result;

            int flagCount = 0;
            var closedNeighbors = new List<CellData>();

            foreach (var neighbor in GetNeighbors(x, y))
            {
                if (neighbor.State == CellState.Flagged || neighbor.State == CellState.Exploded)
                    flagCount++;
                else if (neighbor.State == CellState.Closed)
                    closedNeighbors.Add(neighbor);
            }

            if (flagCount == cell.AdjacentMines)
            {
                foreach (var neighbor in closedNeighbors)
                {
                    var subResult = Reveal(neighbor.X, neighbor.Y, surviveMineHit);
                    if (subResult.RevealedCells != null)
                    {
                        result.RevealedCells.AddRange(subResult.RevealedCells);
                    }
                    if (subResult.CollectedBonuses != null)
                    {
                        result.CollectedBonuses.AddRange(subResult.CollectedBonuses);
                    }
                    if (subResult.ExitFound)
                    {
                        result.ExitFound = true;
                    }
                    if (subResult.IsMineDetonated)
                    {
                        result.IsMineDetonated = true;
                        result.SurvivedMine = subResult.SurvivedMine;
                        result.DetonatedCell = subResult.DetonatedCell;
                        return result;
                    }
                    if (subResult.IsVictory)
                    {
                        result.IsVictory = true;
                        return result;
                    }
                }
            }

            return result;
        }

        public void RevealAllMinesOnDefeat(int detonatedX, int detonatedY)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var c = _grid[x, y];
                    if (c.X == detonatedX && c.Y == detonatedY)
                    {
                        c.State = CellState.Exploded;
                    }
                    else if (c.State == CellState.Exploded)
                    {
                        // Уже подорванные мины (при игре с жизнями) остаются взорванными
                    }
                    else if (c.IsMine && c.State != CellState.Flagged)
                    {
                        c.State = CellState.Revealed;
                    }
                    else if (!c.IsMine && c.State == CellState.Flagged)
                    {
                        // FR-021: ошибочно выставленные флаги перечеркиваются красным крестиком
                        c.State = CellState.FalseFlag;
                    }
                    else if (c.IsExit && c.State == CellState.Closed)
                    {
                        // В режиме «Спасение» показываем скрытый выход при поражении
                        c.State = CellState.Revealed;
                    }
                }
            }
        }

        public void FlagAllMinesOnVictory()
        {
            int flags = 0;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var c = _grid[x, y];
                    if (c.IsMine && c.State != CellState.Exploded)
                    {
                        c.State = CellState.Flagged;
                        flags++;
                    }
                }
            }
            FlagsCount = flags;
        }

        /// <summary>
        /// Находит безопасную ячейку для подсказки с учётом приоритетов:
        /// 1) закрытая безопасная рядом с открытой цифрой;
        /// 2) любая закрытая безопасная ячейка;
        /// 3) ошибочно отмеченная флагом безопасная ячейка.
        /// </summary>
        public CellData FindHintCell(CellData excludeCell = null)
        {
            if (!IsGenerated) return null;

            CellData fallbackExcluded = null;

            // Приоритет 1: закрытая безопасная ячейка рядом с открытым числом
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var cell = _grid[x, y];
                    if (cell.State == CellState.Revealed && cell.AdjacentMines > 0)
                    {
                        foreach (var neighbor in GetNeighbors(x, y))
                        {
                            if (neighbor.State == CellState.Closed && !neighbor.IsMine)
                            {
                                if (neighbor != excludeCell)
                                    return neighbor;
                                if (fallbackExcluded == null)
                                    fallbackExcluded = neighbor;
                            }
                        }
                    }
                }
            }

            // Приоритет 2: любая закрытая безопасная ячейка на поле
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var cell = _grid[x, y];
                    if (cell.State == CellState.Closed && !cell.IsMine)
                    {
                        if (cell != excludeCell)
                            return cell;
                        if (fallbackExcluded == null)
                            fallbackExcluded = cell;
                    }
                }
            }

            // Приоритет 3: ошибочно отмеченная флагом безопасная ячейка
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var cell = _grid[x, y];
                    if (cell.State == CellState.Flagged && !cell.IsMine)
                    {
                        if (cell != excludeCell)
                            return cell;
                        if (fallbackExcluded == null)
                            fallbackExcluded = cell;
                    }
                }
            }

            return fallbackExcluded;
        }

        // Для восстановления сохранённого состояния (FR-037)
        public void RestoreState(int width, int height, int mines, int flagsCount, int revealedCount, CellData[,] grid)
        {
            Width = width;
            Height = height;
            TotalMines = mines;
            FlagsCount = flagsCount;
            RevealedSafeCount = revealedCount;
            _grid = grid;
            IsGenerated = true;

            ExplodedMinesCount = 0;
            HasExit = false;
            ExitX = -1;
            ExitY = -1;
            TotalBonuses = 0;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var c = grid[x, y];
                    if (c == null) continue;
                    if (c.State == CellState.Exploded && c.IsMine) ExplodedMinesCount++;
                    if (c.IsExit)
                    {
                        HasExit = true;
                        ExitX = x;
                        ExitY = y;
                    }
                    if (c.Bonus != BonusType.None) TotalBonuses++;
                }
            }
            BonusesPlaced = TotalBonuses > 0;
        }
    }
}
