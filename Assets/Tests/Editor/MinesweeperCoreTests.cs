using System;
using System.Collections.Generic;
using NUnit.Framework;
using Minesweeper.Core;
using Minesweeper.Storage;

namespace Minesweeper.Tests
{
    [TestFixture]
    public class MinesweeperCoreTests
    {
        [Test]
        public void TestBoardInitialization()
        {
            var board = new MinesweeperBoard(9, 9, 10);
            Assert.AreEqual(9, board.Width);
            Assert.AreEqual(9, board.Height);
            Assert.AreEqual(10, board.TotalMines);
            Assert.AreEqual(0, board.FlagsCount);
            Assert.AreEqual(0, board.RevealedSafeCount);
            Assert.IsFalse(board.IsGenerated);

            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    var cell = board.GetCell(x, y);
                    Assert.IsNotNull(cell);
                    Assert.AreEqual(CellState.Closed, cell.State);
                    Assert.IsFalse(cell.IsMine);
                }
            }
        }

        [Test]
        public void TestSafeFirstClick_Guarantee3x3SafeZone()
        {
            // FR-004: Безопасный первый клик гарантирует, что нажатая ячейка и все 8 соседей свободны от мин
            var board = new MinesweeperBoard(16, 16, 40);
            int startX = 5;
            int startY = 5;

            board.GenerateBoard(startX, startY, new Random(12345));
            Assert.IsTrue(board.IsGenerated);

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = startX + dx;
                    int ny = startY + dy;
                    var cell = board.GetCell(nx, ny);
                    Assert.IsFalse(cell.IsMine, $"Cell ({nx},{ny}) in 3x3 zone must NOT be a mine!");
                }
            }

            // Проверяем, что общее количество размещённых мин совпадает с запрошенным
            int mineCount = 0;
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    if (board.GetCell(x, y).IsMine) mineCount++;
                }
            }
            Assert.AreEqual(40, mineCount);
        }

        [Test]
        public void TestAdjacentMinesCalculation()
        {
            var board = new MinesweeperBoard(3, 3, 1);
            board.GetCell(0, 0).IsMine = true;
            board.CalculateAdjacentMines();

            Assert.AreEqual(-1, board.GetCell(0, 0).AdjacentMines);
            Assert.AreEqual(1, board.GetCell(1, 0).AdjacentMines);
            Assert.AreEqual(1, board.GetCell(0, 1).AdjacentMines);
            Assert.AreEqual(1, board.GetCell(1, 1).AdjacentMines);
            Assert.AreEqual(0, board.GetCell(2, 2).AdjacentMines);
        }

        [Test]
        public void TestBFSCascadeReveal()
        {
            // Поле 6x6 с минами в (0, 5) и (5, 5)
            // Клик по (0, 0) каскадно открывает пустые нули и останавливается на числах, не вызывая победу
            var board = new MinesweeperBoard(6, 6, 2);
            board.GetCell(0, 5).IsMine = true;
            board.GetCell(5, 5).IsMine = true;
            board.CalculateAdjacentMines();

            Assert.AreEqual(0, board.GetCell(0, 0).AdjacentMines);
            var result = board.Reveal(0, 0);

            Assert.IsFalse(result.IsMineDetonated);
            Assert.IsTrue(result.RevealedCells.Count > 1, "BFS should reveal connected cluster");

            // Мины не должны быть подорваны
            Assert.AreNotEqual(CellState.Exploded, board.GetCell(0, 5).State);
            Assert.AreNotEqual(CellState.Exploded, board.GetCell(5, 5).State);
            // (0, 0) должна быть открыта
            Assert.AreEqual(CellState.Revealed, board.GetCell(0, 0).State);
        }

        [Test]
        public void TestFlagToggleAndCounter()
        {
            var board = new MinesweeperBoard(9, 9, 10);
            var cell = board.GetCell(2, 2);

            Assert.AreEqual(CellState.Closed, cell.State);
            Assert.AreEqual(0, board.FlagsCount);

            int delta1 = board.ToggleFlag(2, 2);
            Assert.AreEqual(1, delta1);
            Assert.AreEqual(CellState.Flagged, cell.State);
            Assert.AreEqual(1, board.FlagsCount);

            int delta2 = board.ToggleFlag(2, 2);
            Assert.AreEqual(-1, delta2);
            Assert.AreEqual(CellState.Closed, cell.State);
            Assert.AreEqual(0, board.FlagsCount);
        }

        [Test]
        public void TestFlaggedCellCannotBeRevealed()
        {
            var board = new MinesweeperBoard(9, 9, 10);
            board.ToggleFlag(3, 3);
            Assert.AreEqual(CellState.Flagged, board.GetCell(3, 3).State);

            var result = board.Reveal(3, 3);
            Assert.AreEqual(0, result.RevealedCells.Count);
            Assert.AreEqual(CellState.Flagged, board.GetCell(3, 3).State);
        }

        [Test]
        public void TestVictoryCondition()
        {
            // Поле 2x2, 1 мина в (1, 1) -> 3 безопасные ячейки
            var board = new MinesweeperBoard(2, 2, 1);
            board.GetCell(1, 1).IsMine = true;
            board.CalculateAdjacentMines();

            board.Reveal(0, 0);
            board.Reveal(0, 1);
            var res = board.Reveal(1, 0);

            Assert.IsTrue(res.IsVictory, "Victory condition should trigger when all safe cells are revealed");
            Assert.AreEqual(CellState.Flagged, board.GetCell(1, 1).State, "Mine should be auto-flagged on victory (FR-020)");
        }

        [Test]
        public void TestDefeatConditionAndFalseFlagCrossout()
        {
            var board = new MinesweeperBoard(3, 3, 1);
            board.GetCell(0, 0).IsMine = true;
            board.CalculateAdjacentMines();

            // Ставим ложный флаг на (2, 2), которая безопасна
            board.ToggleFlag(2, 2);

            // Подрываем мину в (0, 0)
            var result = board.Reveal(0, 0);

            Assert.IsTrue(result.IsMineDetonated);
            Assert.AreEqual(CellState.Exploded, board.GetCell(0, 0).State);
            Assert.AreEqual(CellState.FalseFlag, board.GetCell(2, 2).State, "Incorrect flag must become FalseFlag (FR-021)");
        }

        [Test]
        public void TestChording()
        {
            // Поле 3x3 с 1 миной в (0, 0)
            var board = new MinesweeperBoard(3, 3, 1);
            board.GetCell(0, 0).IsMine = true;
            board.CalculateAdjacentMines();

            // Открываем (1, 1), у которой adjacentMines = 1
            board.Reveal(1, 1);
            Assert.AreEqual(CellState.Revealed, board.GetCell(1, 1).State);
            Assert.AreEqual(1, board.GetCell(1, 1).AdjacentMines);

            // Помечаем флагом мину в (0, 0)
            board.ToggleFlag(0, 0);

            // Аккорд на (1, 1) -> должен безопасно открыть все остальные 7 соседей
            var chordResult = board.Chord(1, 1);
            Assert.IsFalse(chordResult.IsMineDetonated);
            Assert.IsTrue(chordResult.RevealedCells.Count >= 7);
        }

        [Test]
        public void TestCustomDifficultyValidationClamping()
        {
            int w = 5;  // ниже минимума 9
            int h = 30; // выше максимума 24
            int m = 5;  // ниже минимума 10
            GameDifficulty.ValidateCustom(ref w, ref h, ref m);

            Assert.AreEqual(9, w);
            Assert.AreEqual(24, h);
            Assert.AreEqual(10, m);

            int w2 = 100;
            int h2 = 100;
            int m2 = 9999;
            GameDifficulty.ValidateCustom(ref w2, ref h2, ref m2);

            Assert.AreEqual(30, w2);
            Assert.AreEqual(24, h2);
            Assert.AreEqual(30 * 24 - 9, m2);
        }

        [Test]
        public void TestHighScoresRankingAndCustomExclusion()
        {
            var scores = new HighScoresData();
            scores.ResetToDefaults();

            // Особый уровень сложности не должен попадать в рейтинг (FR-025)
            Assert.IsFalse(scores.IsEligibleForHighScore(DifficultyLevel.Custom, 5.0f));
            Assert.AreEqual(-1, scores.AddScore(DifficultyLevel.Custom, new HighScoreEntry("TEST", 5.0f, "date")));

            // Уровень сложности "Новичок"
            Assert.IsTrue(scores.IsEligibleForHighScore(DifficultyLevel.Beginner, 5.0f));
            int rank = scores.AddScore(DifficultyLevel.Beginner, new HighScoreEntry("NEW_RECORD", 5.0f, "date"));
            Assert.AreEqual(1, rank);
            Assert.AreEqual("NEW_RECORD", scores.BeginnerScores[0].PlayerName);
            Assert.AreEqual(5, scores.BeginnerScores.Count);
        }

        [Test]
        public void TestHighScoresClearAllEmptiesEveryTable()
        {
            var scores = HighScoresData.CreateDefault();
            Assert.AreEqual(5, scores.BeginnerScores.Count);
            Assert.AreEqual(5, scores.IntermediateScores.Count);
            Assert.AreEqual(5, scores.ExpertScores.Count);

            scores.ClearAll();

            Assert.AreEqual(0, scores.BeginnerScores.Count);
            Assert.AreEqual(0, scores.IntermediateScores.Count);
            Assert.AreEqual(0, scores.ExpertScores.Count);
        }

        [Test]
        public void TestCannotFlagRevealedCell()
        {
            var board = new MinesweeperBoard(5, 5, 1);
            board.GetCell(4, 4).IsMine = true;
            board.CalculateAdjacentMines();

            board.Reveal(0, 0);
            Assert.AreEqual(CellState.Revealed, board.GetCell(0, 0).State);

            var toggled = board.ToggleFlag(0, 0);
            Assert.IsNotNull(toggled);
            Assert.AreEqual(CellState.Revealed, board.GetCell(0, 0).State);
        }

        [Test]
        public void TestChording_InsufficientFlagsDoesNothing()
        {
            var board = new MinesweeperBoard(3, 3, 2);
            board.GetCell(0, 0).IsMine = true;
            board.GetCell(0, 1).IsMine = true;
            board.CalculateAdjacentMines();

            board.Reveal(1, 1);
            board.ToggleFlag(0, 0); // только 1 флаг из 2 нужных

            var chordResult = board.Chord(1, 1);
            Assert.IsFalse(chordResult.IsMineDetonated);
            Assert.AreEqual(0, chordResult.RevealedCells.Count);
        }

        [Test]
        public void TestChording_WrongFlagTriggersDefeat()
        {
            var board = new MinesweeperBoard(3, 3, 1);
            board.GetCell(0, 0).IsMine = true;
            board.CalculateAdjacentMines();

            board.Reveal(1, 1);
            board.ToggleFlag(0, 1); // неверный флаг

            var chordResult = board.Chord(1, 1);
            Assert.IsTrue(chordResult.IsMineDetonated);
            Assert.AreEqual(CellState.Exploded, board.GetCell(0, 0).State);
        }

        [Test]
        public void TestHighScoreEntryDateAndTimeFields()
        {
            var entry = new HighScoreEntry("TEST_USER", 12.34f, "29.11.2026", 99.0f, 3.5f, "22:45");
            Assert.AreEqual("TEST_USER", entry.PlayerName);
            Assert.AreEqual(12.34f, entry.TimeSeconds);
            Assert.AreEqual("29.11.2026", entry.Date);
            Assert.AreEqual("22:45", entry.TimeOfDay);
        }

        [Test]
        public void TestSavedGameStateSerializationRoundTrip()
        {
            var board = new MinesweeperBoard(9, 9, 10);
            board.GetCell(1, 0).IsMine = true;
            board.CalculateAdjacentMines();
            board.Reveal(0, 0);
            board.ToggleFlag(1, 0);

            var state = SavedGameState.Capture(board, DifficultyLevel.Beginner, 42.5f);
            string json = UnityEngine.JsonUtility.ToJson(state);
            var restored = UnityEngine.JsonUtility.FromJson<SavedGameState>(json);

            Assert.IsNotNull(restored);
            Assert.AreEqual(DifficultyLevel.Beginner, restored.Difficulty);
            Assert.AreEqual(9, restored.Width);
            Assert.AreEqual(9, restored.Height);
            Assert.AreEqual(10, restored.TotalMines);
            Assert.AreEqual(1, restored.FlagsCount);
            Assert.AreEqual(42.5f, restored.ElapsedTime);
            Assert.AreEqual(81, restored.Cells.Count);
        }

        [Test]
        public void TestRevealOutOfBoundsDoesNotCrash()
        {
            var board = new MinesweeperBoard(9, 9, 10);
            var res1 = board.Reveal(-1, -1);
            var res2 = board.Reveal(99, 99);
            Assert.IsFalse(res1.IsMineDetonated);
            Assert.AreEqual(0, res1.RevealedCells.Count);
            Assert.IsFalse(res2.IsMineDetonated);
            Assert.AreEqual(0, res2.RevealedCells.Count);
        }

        [Test]
        public void TestToggleFlagOutOfBoundsDoesNotCrash()
        {
            var board = new MinesweeperBoard(9, 9, 10);
            board.ToggleFlag(-1, 0);
            board.ToggleFlag(9, 9);
            Assert.AreEqual(0, board.FlagsCount);
        }

        [Test]
        public void TestChordOnUnrevealedCellDoesNothing()
        {
            var board = new MinesweeperBoard(3, 3, 1);
            board.GetCell(0, 0).IsMine = true;
            board.CalculateAdjacentMines();

            var res = board.Chord(1, 1); // (1,1) ещё не открыта
            Assert.IsFalse(res.IsMineDetonated);
            Assert.AreEqual(0, res.RevealedCells.Count);
        }

        [Test]
        public void TestChordOnZeroAdjacentCellDoesNothing()
        {
            var board = new MinesweeperBoard(5, 5, 1);
            board.GetCell(4, 4).IsMine = true;
            board.CalculateAdjacentMines();
            board.Reveal(0, 0);

            var res = board.Chord(0, 0); // AdjacentMines == 0
            Assert.IsFalse(res.IsMineDetonated);
            Assert.AreEqual(0, res.RevealedCells.Count);
        }

        [Test]
        public void TestRevealedSafeCountIncrementsAccurately()
        {
            var board = new MinesweeperBoard(3, 3, 1);
            board.GetCell(0, 0).IsMine = true;
            board.CalculateAdjacentMines();

            Assert.AreEqual(0, board.RevealedSafeCount);
            board.Reveal(1, 1);
            Assert.AreEqual(1, board.RevealedSafeCount);
            board.Reveal(1, 1); // повторное открытие той же клетки не увеличивает счётчик
            Assert.AreEqual(1, board.RevealedSafeCount);
        }

        [Test]
        public void TestHighScoresTop5Eviction()
        {
            var scores = HighScoresData.CreateDefault();
            float slowest = scores.BeginnerScores[4].TimeSeconds;

            Assert.IsFalse(scores.IsEligibleForHighScore(DifficultyLevel.Beginner, slowest + 10f));
            int rankSlow = scores.AddScore(DifficultyLevel.Beginner, new HighScoreEntry("SLOW", slowest + 10f, "29.11.2026"));
            Assert.IsTrue(rankSlow <= 0);
            Assert.AreEqual(5, scores.BeginnerScores.Count);
        }

        [Test]
        public void TestGameSettingsDefaults()
        {
            var settings = new GameSettingsData();
            Assert.IsTrue(settings.SoundVolume >= 0f && settings.SoundVolume <= 1f);
            Assert.IsFalse(settings.IsMuted);
        }

        [Test]
        public void TestSavedGameStatePreservesCellStates()
        {
            var board = new MinesweeperBoard(3, 3, 1);
            board.GetCell(0, 0).IsMine = true;
            board.CalculateAdjacentMines();
            board.ToggleFlag(0, 0);
            board.Reveal(2, 2);

            var state = SavedGameState.Capture(board, DifficultyLevel.Beginner, 10f);
            var flagged = state.Cells.Find(c => c.X == 0 && c.Y == 0);
            var revealed = state.Cells.Find(c => c.X == 2 && c.Y == 2);

            Assert.IsNotNull(flagged);
            Assert.IsTrue(flagged.IsMine);
            Assert.AreEqual(CellState.Flagged, (CellState)flagged.State);

            Assert.IsNotNull(revealed);
            Assert.IsFalse(revealed.IsMine);
            Assert.AreEqual(CellState.Revealed, (CellState)revealed.State);
        }

        private static MinesweeperBoard CreateGeneratedBoard(int width, int height, params (int x, int y)[] mines)
        {
            var grid = new CellData[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    grid[x, y] = new CellData(x, y);
                }
            }
            foreach (var (mx, my) in mines)
            {
                grid[mx, my].IsMine = true;
            }

            var board = new MinesweeperBoard(width, height, mines.Length);
            board.RestoreState(width, height, mines.Length, 0, 0, grid);
            board.CalculateAdjacentMines();
            return board;
        }

        [Test]
        public void TestFindHintCell_ReturnsNullBeforeGeneration()
        {
            var board = new MinesweeperBoard(9, 9, 10);
            Assert.IsFalse(board.IsGenerated);
            Assert.IsNull(board.FindHintCell());
        }

        [Test]
        public void TestFindHintCell_PrefersFrontierSafeCell()
        {
            // Поле 4x4 с миной в (3, 3). Открываем только (2, 2) с числом 1.
            // Клетка (0, 0) закрыта и безопасна, но подсказка должна выбрать соседа открытой (2, 2).
            var board = CreateGeneratedBoard(4, 4, (3, 3));
            board.Reveal(2, 2);

            var hint = board.FindHintCell();
            Assert.IsNotNull(hint);
            Assert.IsFalse(hint.IsMine);
            Assert.AreEqual(CellState.Closed, hint.State);
            Assert.IsTrue(Math.Abs(hint.X - 2) <= 1 && Math.Abs(hint.Y - 2) <= 1,
                $"Expected frontier cell adjacent to (2,2), got ({hint.X},{hint.Y})");
        }

        [Test]
        public void TestFindHintCell_FallsBackToAnyClosedSafeCell()
        {
            var board = CreateGeneratedBoard(3, 3, (2, 2));

            var hint = board.FindHintCell();
            Assert.IsNotNull(hint);
            Assert.IsFalse(hint.IsMine);
            Assert.AreEqual(CellState.Closed, hint.State);
        }

        [Test]
        public void TestFindHintCell_ExcludesPreviousHintWhenAlternativeExists()
        {
            var board = CreateGeneratedBoard(3, 3, (2, 2));

            var first = board.FindHintCell();
            var second = board.FindHintCell(first);

            Assert.IsNotNull(first);
            Assert.IsNotNull(second);
            Assert.IsFalse(second.IsMine);
            Assert.AreNotSame(first, second);
        }

        [Test]
        public void TestFindHintCell_FallsBackToMisflaggedSafeCellWhenNoClosedSafeCells()
        {
            // Поле 2x2 с миной в (1, 1); (0, 0) и (0, 1) открыты, безопасная (1, 0) ошибочно помечена флагом.
            var board = CreateGeneratedBoard(2, 2, (1, 1));
            board.Reveal(0, 0);
            board.Reveal(0, 1);
            board.ToggleFlag(1, 0);

            var hint = board.FindHintCell();
            Assert.IsNotNull(hint);
            Assert.AreEqual(1, hint.X);
            Assert.AreEqual(0, hint.Y);
            Assert.AreEqual(CellState.Flagged, hint.State);

            // Если это единственная безопасная клетка, повторный вызов с exclude возвращает её же.
            var fallback = board.FindHintCell(hint);
            Assert.AreSame(hint, fallback);
        }

        [Test]
        public void TestSurviveMineHit_KeepsGameGoingAndTracksExplodedCount()
        {
            var board = CreateGeneratedBoard(4, 4, (0, 0), (3, 3));
            var result = board.Reveal(0, 0, surviveMineHit: true);

            Assert.IsTrue(result.IsMineDetonated);
            Assert.IsTrue(result.SurvivedMine);
            Assert.AreEqual(CellState.Exploded, board.GetCell(0, 0).State);
            Assert.AreEqual(1, board.ExplodedMinesCount);
            // Вторая мина не должна вскрываться при выживании
            Assert.AreEqual(CellState.Closed, board.GetCell(3, 3).State);

            // Аккорд по соседней цифре (1,0) с 1 миной учитывает уже взорванную мину
            board.Reveal(1, 0);
            Assert.AreEqual(1, board.GetCell(1, 0).AdjacentMines);
            var chordRes = board.Chord(1, 0, surviveMineHit: true);
            Assert.IsFalse(chordRes.IsMineDetonated);
            Assert.AreEqual(CellState.Revealed, board.GetCell(0, 1).State);
        }

        [Test]
        public void TestRescueMode_PlacesSafeExitAndWinsWhenFound()
        {
            var board = new MinesweeperBoard(10, 10, 15);
            var opts = new GameModeOptions { RescueModeEnabled = true, LivesEnabled = true, StartingLives = 3 };
            board.GenerateBoard(1, 1, new Random(42), opts);

            Assert.IsTrue(board.HasExit);
            var exitCell = board.GetCell(board.ExitX, board.ExitY);
            Assert.IsNotNull(exitCell);
            Assert.IsTrue(exitCell.IsExit);
            Assert.IsFalse(exitCell.IsMine);
            Assert.IsTrue(Math.Abs(exitCell.X - 1) > 1 || Math.Abs(exitCell.Y - 1) > 1);

            var res = board.Reveal(exitCell.X, exitCell.Y);
            Assert.IsTrue(res.IsVictory);
            Assert.IsTrue(res.ExitFound);
        }

        [Test]
        public void TestBonusPlacement_RespectsModesAndRange()
        {
            // С жизнями + «Спасение» должны быть ExtraLife и ExitCompass, и не должно быть Shield
            var boardLives = new MinesweeperBoard(16, 16, 40);
            boardLives.GenerateBoard(2, 2, new Random(77), new GameModeOptions
            {
                LivesEnabled = true,
                BonusesEnabled = true,
                RescueModeEnabled = true
            });

            bool hasExtraLife = false, hasShield = false, hasCompass = false;
            int totalBonuses = 0;
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    var c = boardLives.GetCell(x, y);
                    if (c.Bonus != BonusType.None)
                    {
                        totalBonuses++;
                        Assert.IsFalse(c.IsMine);
                        Assert.IsFalse(c.IsExit);
                        if (c.Bonus == BonusType.ExtraLife) hasExtraLife = true;
                        if (c.Bonus == BonusType.Shield) hasShield = true;
                        if (c.Bonus == BonusType.ExitCompass) hasCompass = true;
                    }
                }
            }
            Assert.IsTrue(totalBonuses >= 1 && totalBonuses <= 16);
            Assert.IsTrue(hasExtraLife);
            Assert.IsTrue(hasCompass);
            Assert.IsFalse(hasShield);

            // Без жизней и без «Спасения» должен быть Shield и не должно быть ExtraLife/ExitCompass
            var boardClassic = new MinesweeperBoard(16, 16, 40);
            boardClassic.GenerateBoard(2, 2, new Random(77), new GameModeOptions
            {
                LivesEnabled = false,
                BonusesEnabled = true,
                RescueModeEnabled = false
            });

            hasExtraLife = hasShield = hasCompass = false;
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    var b = boardClassic.GetCell(x, y).Bonus;
                    if (b == BonusType.ExtraLife) hasExtraLife = true;
                    if (b == BonusType.Shield) hasShield = true;
                    if (b == BonusType.ExitCompass) hasCompass = true;
                }
            }
            Assert.IsTrue(hasShield);
            Assert.IsFalse(hasExtraLife);
            Assert.IsFalse(hasCompass);
        }

        [Test]
        public void TestAreaRevealBonus_SkipsMinesAndCollectsBonuses()
        {
            // Мины в (0,0) и (2,1) внутри 3x3 вокруг (1,1), плюс мины по краям чтобы не наступила победа каскадом
            var board = CreateGeneratedBoard(6, 6, (0, 0), (2, 1), (0, 3), (1, 3), (2, 3), (3, 0), (3, 1), (3, 2), (3, 3));
            board.GetCell(1, 1).Bonus = BonusType.Scanner;

            var res = board.RevealAreaAround(1, 1);
            Assert.IsFalse(res.IsMineDetonated);
            Assert.IsFalse(res.IsVictory);
            Assert.AreEqual(CellState.Closed, board.GetCell(0, 0).State);
            Assert.AreEqual(CellState.Closed, board.GetCell(2, 1).State);
            Assert.AreEqual(CellState.Revealed, board.GetCell(1, 1).State);
            Assert.AreEqual(CellState.Revealed, board.GetCell(2, 2).State);
            Assert.AreEqual(1, res.CollectedBonuses.Count);
            Assert.AreEqual(BonusType.Scanner, res.CollectedBonuses[0].Bonus);
        }

        [Test]
        public void TestFlagNearestUnflaggedMine_FlagsClosestMine()
        {
            var board = CreateGeneratedBoard(6, 6, (1, 1), (5, 5));
            var flagged = board.FlagNearestUnflaggedMine(0, 0);

            Assert.IsNotNull(flagged);
            Assert.AreEqual(1, flagged.X);
            Assert.AreEqual(1, flagged.Y);
            Assert.AreEqual(CellState.Flagged, flagged.State);
            Assert.AreEqual(1, board.FlagsCount);

            var flaggedSecond = board.FlagNearestUnflaggedMine(0, 0);
            Assert.AreEqual(5, flaggedSecond.X);
            Assert.AreEqual(5, flaggedSecond.Y);
            Assert.AreEqual(2, board.FlagsCount);
        }

        [Test]
        public void TestMarkScannedMine_FlagsWithoutDetonating()
        {
            var board = CreateGeneratedBoard(4, 4, (2, 2));
            bool ok = board.MarkScannedMine(2, 2);

            Assert.IsTrue(ok);
            Assert.AreEqual(CellState.Flagged, board.GetCell(2, 2).State);
            Assert.IsTrue(board.GetCell(2, 2).IsScannedMine);
            Assert.AreEqual(1, board.FlagsCount);
            Assert.AreEqual(0, board.ExplodedMinesCount);
        }

        [Test]
        public void TestSavedGameState_RoundTripsSprint2Fields()
        {
            var board = CreateGeneratedBoard(5, 5, (0, 0), (4, 4));
            board.GetCell(2, 2).IsExit = true;
            board.GetCell(1, 1).Bonus = BonusType.MineRadar;
            board.GetCell(1, 1).BonusCollected = true;
            board.MarkScannedMine(0, 0);
            board.Reveal(4, 4, surviveMineHit: true);

            var opts = new GameModeOptions
            {
                LivesEnabled = true,
                StartingLives = 4,
                BonusesEnabled = true,
                RescueModeEnabled = true
            };

            var saved = SavedGameState.Capture(board, DifficultyLevel.Custom, 12.5f, opts, currentLives: 3, shieldCharges: 1, scannerCharges: 2);
            var restored = new MinesweeperBoard(5, 5, 2);
            saved.RestoreTo(restored);

            Assert.IsTrue(saved.LivesEnabled);
            Assert.AreEqual(4, saved.StartingLives);
            Assert.AreEqual(3, saved.CurrentLives);
            Assert.IsTrue(saved.BonusesEnabled);
            Assert.IsTrue(saved.RescueModeEnabled);
            Assert.AreEqual(1, saved.ShieldCharges);
            Assert.AreEqual(2, saved.ScannerCharges);

            Assert.IsTrue(restored.HasExit);
            Assert.AreEqual(2, restored.ExitX);
            Assert.AreEqual(2, restored.ExitY);
            Assert.AreEqual(BonusType.MineRadar, restored.GetCell(1, 1).Bonus);
            Assert.IsTrue(restored.GetCell(1, 1).BonusCollected);
            Assert.IsTrue(restored.GetCell(0, 0).IsScannedMine);
            Assert.AreEqual(1, restored.ExplodedMinesCount);
        }

        [Test]
        public void TestBonusPlacement_RespectsEnabledBonusesMask()
        {
            var onlyRadarAndPulse = (int)(BonusMask.MineRadar | BonusMask.AreaReveal);
            var board = new MinesweeperBoard(16, 16, 40);
            board.GenerateBoard(2, 2, new Random(123), new GameModeOptions
            {
                LivesEnabled = true,
                BonusesEnabled = true,
                RescueModeEnabled = true,
                EnabledBonusesMask = onlyRadarAndPulse
            });

            Assert.IsTrue(board.TotalBonuses > 0);
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    var b = board.GetCell(x, y).Bonus;
                    if (b != BonusType.None)
                    {
                        Assert.IsTrue(b == BonusType.MineRadar || b == BonusType.AreaReveal,
                            $"Unexpected bonus {b} when mask only allowed MineRadar | AreaReveal");
                    }
                }
            }

            var emptyBoard = new MinesweeperBoard(16, 16, 40);
            emptyBoard.GenerateBoard(2, 2, new Random(123), new GameModeOptions
            {
                BonusesEnabled = true,
                EnabledBonusesMask = (int)BonusMask.None
            });
            Assert.AreEqual(0, emptyBoard.TotalBonuses);
        }

        [Test]
        public void TestFogOfWar_OptionsFlagsClampingAndClone()
        {
            var opts = new GameModeOptions();
            Assert.IsFalse(opts.FogOfWarEnabled);
            Assert.IsFalse(opts.HasAnyModifier);
            Assert.AreEqual(GameModeOptions.DefaultFogFadeSeconds, opts.ClampedFogFadeSeconds);

            opts.FogOfWarEnabled = true;
            opts.FogFadeSeconds = 1; // ниже минимума
            Assert.IsTrue(opts.HasAnyModifier);
            Assert.AreEqual(GameModeOptions.MinFogFadeSeconds, opts.ClampedFogFadeSeconds);

            opts.FogFadeSeconds = 99; // выше максимума
            Assert.AreEqual(GameModeOptions.MaxFogFadeSeconds, opts.ClampedFogFadeSeconds);

            var clone = opts.Clone();
            Assert.IsTrue(clone.FogOfWarEnabled);
            Assert.AreEqual(GameModeOptions.MaxFogFadeSeconds, clone.FogFadeSeconds);
        }

        [Test]
        public void TestFogOfWar_GetFogAlphaCurve()
        {
            var disabled = new GameModeOptions { FogOfWarEnabled = false, FogFadeSeconds = 4 };
            Assert.AreEqual(1f, disabled.GetFogAlpha(10f));

            var opts = new GameModeOptions { FogOfWarEnabled = true, FogFadeSeconds = 8 };
            // При отрицательном или нулевом возрасте — полностью видима
            Assert.AreEqual(1f, opts.GetFogAlpha(-1f));
            Assert.AreEqual(1f, opts.GetFogAlpha(0f));
            // Во время фазы удержания (25% от 8с = 2с) — полностью видима
            Assert.AreEqual(1f, opts.GetFogAlpha(2f), 0.001f);
            // На середине затухания (5с из [2с..8с]) — ровно 0.5
            Assert.AreEqual(0.5f, opts.GetFogAlpha(5f), 0.001f);
            // По истечении времени — полностью скрыта
            Assert.AreEqual(0f, opts.GetFogAlpha(8f), 0.001f);
            Assert.AreEqual(0f, opts.GetFogAlpha(20f), 0.001f);
        }

        [Test]
        public void TestSavedGameState_RoundTripsFogOfWarFields()
        {
            var board = CreateGeneratedBoard(4, 4, (0, 0));
            board.Reveal(2, 2);
            board.GetCell(2, 2).RevealedAtTime = 14.25f;

            var opts = new GameModeOptions
            {
                FogOfWarEnabled = true,
                FogFadeSeconds = 9
            };

            var saved = SavedGameState.Capture(board, DifficultyLevel.Beginner, 18.0f, opts);
            string json = UnityEngine.JsonUtility.ToJson(saved);
            var deserialized = UnityEngine.JsonUtility.FromJson<SavedGameState>(json);

            Assert.IsTrue(deserialized.FogOfWarEnabled);
            Assert.AreEqual(9, deserialized.FogFadeSeconds);

            var restored = new MinesweeperBoard(4, 4, 1);
            deserialized.RestoreTo(restored);

            Assert.AreEqual(14.25f, restored.GetCell(2, 2).RevealedAtTime, 0.001f);
            Assert.AreEqual(-1f, restored.GetCell(0, 0).RevealedAtTime, 0.001f);
        }
    }
}
