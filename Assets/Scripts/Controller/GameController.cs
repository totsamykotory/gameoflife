using UnityEngine;
using GameOfLife.Model;

namespace GameOfLife.Controller
{
    /// <summary>
    /// Основной контроллер игры с поддержкой одиночного режима и ПВП
    /// </summary>
    public class GameController : GameControllerBase
    {
        [Header("Game Mode")]
        [SerializeField] private bool pvpMode = false;
        [SerializeField] private int cellsPerPlayer = 20; // Количество клеток для расставления в ПВП
        
        [Header("PvP Settings")]
        [SerializeField] private CellType currentPlayer = CellType.Player1;
        private int player1CellsPlaced = 0;
        private int player2CellsPlaced = 0;
        private bool setupPhaseComplete = false;
        
        [Header("Pattern Placement")]
        [SerializeField] private string selectedPattern = "Glider";
        [SerializeField] private bool patternPlacementMode = false;
        
        private HUDController hudController;

        protected override void Start()
        {
            base.Start();
            
            // Найти HUD контроллер
            hudController = FindFirstObjectByType<HUDController>();
            
            if (pvpMode)
            {
                SetupPvPMode();
            }
            
            UpdateHUD();
        }

        protected override void InitializeSimulation()
        {
            simulation = new LifeSimulation(gridWidth, gridHeight, pvpMode);
        }

        protected override bool IsPvPMode()
        {
            return pvpMode;
        }

        /// <summary>
        /// Настройка режима ПВП
        /// </summary>
        private void SetupPvPMode()
        {
            isPaused = true;
            isRunning = false;
            currentPlayer = CellType.Player1;
            player1CellsPlaced = 0;
            player2CellsPlaced = 0;
            setupPhaseComplete = false;
            
            Debug.Log("PvP Mode: Player 1 (White) places cells. Press P to switch players.");
        }

        protected override void HandleInput()
        {
            base.HandleInput();
            
            if (pvpMode && !setupPhaseComplete)
            {
                if (Input.GetKeyDown(KeyCode.P))
                {
                    SwitchPlayer();
                }
                
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    StartPvPGame();
                }
            }
            
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                patternPlacementMode = !patternPlacementMode;
                UpdateHUD();
            }
            
            if (Input.GetKeyDown(KeyCode.N))
            {
                SelectNextPattern();
            }
        }
        
        protected override void Update()
        {
            base.Update();
            
            if (simulation != null && simulation.IsGameOver && hudController != null)
            {
                ShowGameOver();
            }
        }

        protected override void OnCellClicked(int x, int y)
        {
            if (pvpMode && !setupPhaseComplete)
            {
                // Фаза расстановки в ПВП режиме
                HandlePvPSetupClick(x, y);
            }
            else if (pvpMode && setupPhaseComplete)
            {
                // Во время игры в ПВП можно ставить клетки текущего цвета
                CellType currentCellState = simulation.GetCell(x, y);
                if (currentCellState == CellType.Dead)
                {
                    // Ставим клетку текущего игрока
                    simulation.SetCell(x, y, currentPlayer);
                    cellViews[x, y].SetState(currentPlayer, animate: false);
                }
                else
                {
                    // Убираем клетку
                    simulation.SetCell(x, y, CellType.Dead);
                    cellViews[x, y].SetState(CellType.Dead, animate: false);
                }
            }
            else if (!pvpMode)
            {
                // Одиночный режим
                if (patternPlacementMode)
                {
                    PlacePattern(selectedPattern, x, y, CellType.Player1);
                }
                else
                {
                    simulation.ToggleCell(x, y);
                    cellViews[x, y].SetState(simulation.GetCell(x, y), animate: false);
                }
            }
            
            UpdateHUD();
        }

        /// <summary>
        /// Обработка клика в фазе расстановки ПВП
        /// </summary>
        private void HandlePvPSetupClick(int x, int y)
        {
            CellType currentCellState = simulation.GetCell(x, y);
            
            if (patternPlacementMode)
            {
                // Размещение паттерна
                bool[,] pattern = PatternLibrary.GetPattern(selectedPattern);
                int patternSize = pattern.GetLength(0) * pattern.GetLength(1);
                int aliveInPattern = 0;
                
                // Подсчитываем живые клетки в паттерне
                foreach (bool cell in pattern)
                {
                    if (cell) aliveInPattern++;
                }
                
                // Проверяем лимиты
                if (currentPlayer == CellType.Player1)
                {
                    if (player1CellsPlaced + aliveInPattern <= cellsPerPlayer)
                    {
                        PlacePattern(selectedPattern, x, y, currentPlayer);
                        player1CellsPlaced += aliveInPattern;
                    }
                }
                else if (currentPlayer == CellType.Player2)
                {
                    if (player2CellsPlaced + aliveInPattern <= cellsPerPlayer)
                    {
                        PlacePattern(selectedPattern, x, y, currentPlayer);
                        player2CellsPlaced += aliveInPattern;
                    }
                }
            }
            else
            {
                // Обычное размещение клеток
                if (currentCellState == CellType.Dead)
                {
                    // Попытка поставить клетку текущего игрока
                    if (currentPlayer == CellType.Player1 && player1CellsPlaced < cellsPerPlayer)
                    {
                        simulation.SetCell(x, y, CellType.Player1);
                        cellViews[x, y].SetState(CellType.Player1, animate: false);
                        player1CellsPlaced++;
                    }
                    else if (currentPlayer == CellType.Player2 && player2CellsPlaced < cellsPerPlayer)
                    {
                        simulation.SetCell(x, y, CellType.Player2);
                        cellViews[x, y].SetState(CellType.Player2, animate: false);
                        player2CellsPlaced++;
                    }
                }
                else if (currentCellState == currentPlayer)
                {
                    // Убрать свою клетку
                    simulation.SetCell(x, y, CellType.Dead);
                    cellViews[x, y].SetState(CellType.Dead, animate: false);
                    
                    if (currentPlayer == CellType.Player1)
                        player1CellsPlaced--;
                    else
                        player2CellsPlaced--;
                }
            }
        }

        /// <summary>
        /// Переключить текущего игрока
        /// </summary>
        private void SwitchPlayer()
        {
            if (currentPlayer == CellType.Player1)
                currentPlayer = CellType.Player2;
            else
                currentPlayer = CellType.Player1;
            
            UpdateHUD();
            Debug.Log($"Current player: {currentPlayer}");
        }

        /// <summary>
        /// Начать игру в режиме ПВП
        /// </summary>
        private void StartPvPGame()
        {
            // ПРОВЕРКА: оба игрока должны выставить ВСЕ клетки
            if (player1CellsPlaced >= cellsPerPlayer && player2CellsPlaced >= cellsPerPlayer)
            {
                setupPhaseComplete = true;
                simulation.ResetScores();
                isPaused = false;
                isRunning = true;
                
                UpdateHUD();
                Debug.Log("PvP game started!");
            }
            else
            {
                string message = $"Оба игрока должны выставить все {cellsPerPlayer} клеток!\n";
                message += $"Игрок 1: {player1CellsPlaced}/{cellsPerPlayer}, ";
                message += $"Игрок 2: {player2CellsPlaced}/{cellsPerPlayer}";
                Debug.LogWarning(message);
                
                // Показать сообщение пользователю через HUD
                if (hudController != null)
                {
                    hudController.ShowStartGameWarning(player1CellsPlaced, player2CellsPlaced, cellsPerPlayer);
                }
            }
        }

        /// <summary>
        /// Выбрать следующий паттерн
        /// </summary>
        private void SelectNextPattern()
        {
            var allPatterns = PatternLibrary.GetAllPatterns();
            int currentIndex = -1;
            
            for (int i = 0; i < allPatterns.Length; i++)
            {
                if (allPatterns[i].name == selectedPattern)
                {
                    currentIndex = i;
                    break;
                }
            }
            
            currentIndex = (currentIndex + 1) % allPatterns.Length;
            selectedPattern = allPatterns[currentIndex].name;
            
            UpdateHUD();
            Debug.Log($"Selected pattern: {selectedPattern}");
        }

        protected override void OnStepCompleted()
        {
            base.OnStepCompleted();
            
            // Проверка условий завершения в ПВП режиме
            if (pvpMode && setupPhaseComplete)
            {
                if (!simulation.HasAliveCells())
                {
                    EndPvPGame();
                }
            }
            
            UpdateHUD();
        }

        /// <summary>
        /// Завершить игру в режиме ПВП
        /// </summary>
        private void EndPvPGame()
        {
            isPaused = true;
            isRunning = false;
            
            int player1Score = simulation.Player1Score;
            int player2Score = simulation.Player2Score;
            
            string winner;
            if (player1Score > player2Score)
                winner = "Player 1 (White) Wins!";
            else if (player2Score > player1Score)
                winner = "Player 2 (Black) Wins!";
            else
                winner = "Draw!";
            
            Debug.Log($"Game Over! {winner}");
            Debug.Log($"Player 1 Score: {player1Score}");
            Debug.Log($"Player 2 Score: {player2Score}");
            
            if (hudController != null)
            {
                hudController.ShowGameOver(winner, player1Score, player2Score);
            }
        }

        /// <summary>
        /// Обновить HUD
        /// </summary>
        private void UpdateHUD()
        {
            if (hudController == null)
                return;
            
            hudController.UpdateGameState(isPaused, isRunning, stepDelay);
            
            if (pvpMode)
            {
                if (!setupPhaseComplete)
                {
                    hudController.UpdatePvPSetup(
                        currentPlayer,
                        player1CellsPlaced,
                        player2CellsPlaced,
                        cellsPerPlayer
                    );
                }
                else
                {
                    var (p1Alive, p2Alive) = simulation.CountAliveCells();
                    hudController.UpdatePvPScore(
                        simulation.Player1Score,
                        simulation.Player2Score,
                        p1Alive,
                        p2Alive
                    );
                }
            }
            
            if (patternPlacementMode)
            {
                hudController.UpdatePatternMode(selectedPattern);
            }
        }

        protected override void OnPauseChanged()
        {
            base.OnPauseChanged();
            UpdateHUD();
        }

        protected override void OnSpeedChanged()
        {
            base.OnSpeedChanged();
            UpdateHUD();
        }

        protected override void OnGridCleared()
        {
            base.OnGridCleared();
            
            if (pvpMode && !setupPhaseComplete)
            {
                player1CellsPlaced = 0;
                player2CellsPlaced = 0;
            }
            
            UpdateHUD();
        }

        // Публичные методы для UI
        public void SetPvPMode(bool enabled)
        {
            pvpMode = enabled;
            InitializeSimulation();
            
            if (pvpMode)
            {
                SetupPvPMode();
            }
            
            UpdateHUD();
        }

        public void SetCellsPerPlayer(int count)
        {
            cellsPerPlayer = Mathf.Max(1, count);
        }

        public void SetGridSize(int width, int height)
        {
            gridWidth = Mathf.Max(10, width);
            gridHeight = Mathf.Max(10, height);
        }
    }
}
