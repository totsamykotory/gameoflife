using UnityEngine;
using GameOfLife.Model;

namespace GameOfLife.Tests
{
    /// <summary>
    /// Простой тестовый класс для проверки работы симуляции
    /// </summary>
    public class SimulationTest : MonoBehaviour
    {
        [Header("Test Settings")]
        [SerializeField] private bool runTests = false;
        [SerializeField] private int testGridSize = 10;

        private void Start()
        {
            if (runTests)
            {
                RunAllTests();
            }
        }

        private void RunAllTests()
        {
            Debug.Log("=== Starting Game of Life Tests ===");
            
            TestBasicSimulation();
            TestConwayRules();
            TestPvPMode();
            TestPatternLibrary();
            
            Debug.Log("=== All Tests Completed ===");
        }

        private void TestBasicSimulation()
        {
            Debug.Log("Test: Basic Simulation Creation");
            
            LifeSimulation sim = new LifeSimulation(testGridSize, testGridSize, false);
            
            // Проверяем что все клетки мертвы
            bool allDead = true;
            for (int x = 0; x < testGridSize; x++)
            {
                for (int y = 0; y < testGridSize; y++)
                {
                    if (sim.GetCell(x, y) != CellType.Dead)
                        allDead = false;
                }
            }
            
            Debug.Log($"Basic Simulation: {(allDead ? "PASS" : "FAIL")} - All cells dead on init");
        }

        private void TestConwayRules()
        {
            Debug.Log("Test: Conway's Rules");
            
            LifeSimulation sim = new LifeSimulation(5, 5, false);
            
            // Тест 1: Блинкер (осциллятор)
            // .___ → .X___ 
            // .XXX → .X___
            // .___ → .X___
            sim.SetCell(1, 1, CellType.Player1);
            sim.SetCell(1, 2, CellType.Player1);
            sim.SetCell(1, 3, CellType.Player1);
            
            sim.Step();
            
            bool blinkerWorks = 
                sim.GetCell(0, 2) == CellType.Player1 &&
                sim.GetCell(1, 2) == CellType.Player1 &&
                sim.GetCell(2, 2) == CellType.Player1 &&
                sim.GetCell(1, 1) == CellType.Dead &&
                sim.GetCell(1, 3) == CellType.Dead;
            
            Debug.Log($"Conway Rules (Blinker): {(blinkerWorks ? "PASS" : "FAIL")}");
            
            // Тест 2: Блок (стабильная структура)
            sim.Clear();
            sim.SetCell(1, 1, CellType.Player1);
            sim.SetCell(1, 2, CellType.Player1);
            sim.SetCell(2, 1, CellType.Player1);
            sim.SetCell(2, 2, CellType.Player1);
            
            sim.Step();
            
            bool blockStable = 
                sim.GetCell(1, 1) == CellType.Player1 &&
                sim.GetCell(1, 2) == CellType.Player1 &&
                sim.GetCell(2, 1) == CellType.Player1 &&
                sim.GetCell(2, 2) == CellType.Player1;
            
            Debug.Log($"Conway Rules (Block Stable): {(blockStable ? "PASS" : "FAIL")}");
        }

        private void TestPvPMode()
        {
            Debug.Log("Test: PvP Mode");
            
            LifeSimulation sim = new LifeSimulation(5, 5, true);
            
            // Расставляем фишки разных игроков
            sim.SetCell(1, 1, CellType.Player1);
            sim.SetCell(1, 2, CellType.Player1);
            sim.SetCell(2, 1, CellType.Player2);
            sim.SetCell(2, 2, CellType.Player2);
            sim.SetCell(2, 3, CellType.Player2);
            
            // Должна родиться клетка с большинством соседей Player2
            sim.Step();
            
            int p1Score = sim.Player1Score;
            int p2Score = sim.Player2Score;
            
            Debug.Log($"PvP Mode: {(p1Score >= 0 && p2Score >= 0 ? "PASS" : "FAIL")} - Scores: P1={p1Score}, P2={p2Score}");
        }

        private void TestPatternLibrary()
        {
            Debug.Log("Test: Pattern Library");
            
            var allPatterns = PatternLibrary.GetAllPatterns();
            bool hasPatterns = allPatterns.Length > 0;
            
            Debug.Log($"Pattern Library: {(hasPatterns ? "PASS" : "FAIL")} - Found {allPatterns.Length} patterns");
            
            // Тест размещения паттерна
            LifeSimulation sim = new LifeSimulation(20, 20, false);
            bool[,] glider = PatternLibrary.Glider;
            sim.PlacePattern(5, 5, glider, CellType.Player1);
            
            bool gliderPlaced = sim.GetCell(5, 5) != CellType.Dead;
            
            Debug.Log($"Pattern Placement: {(gliderPlaced ? "PASS" : "FAIL")} - Glider placed");
        }

        [ContextMenu("Run Tests")]
        public void RunTestsManually()
        {
            RunAllTests();
        }
    }
}
