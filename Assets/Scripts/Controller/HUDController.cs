using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GameOfLife.Model;
using System.Linq;

namespace GameOfLife.Controller
{
    /// <summary>
    /// Контроллер HUD для отображения состояния игры
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Main UI")]
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI speedText;
        [SerializeField] private TextMeshProUGUI controlsText;
        
        [Header("PvP UI")]
        [SerializeField] private GameObject pvpPanel;
        [SerializeField] private TextMeshProUGUI player1ScoreText;
        [SerializeField] private TextMeshProUGUI player2ScoreText;
        [SerializeField] private TextMeshProUGUI player1AliveText;
        [SerializeField] private TextMeshProUGUI player2AliveText;
        [SerializeField] private TextMeshProUGUI currentPlayerText;
        
        [Header("Pattern UI")]
        [SerializeField] private GameObject patternPanel;
        [SerializeField] private TextMeshProUGUI patternNameText;
        
        [Header("Game Over UI")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI winnerText;
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private Button restartButton;
        
        [Header("Menu UI")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button singlePlayerButton;
        [SerializeField] private Button pvpModeButton;
        [SerializeField] private Button menuButton;
        
        private GameController gameController;

        private void Start()
        {
            Debug.Log("=== HUD START CALLED ===");
            
            gameController = FindFirstObjectByType<GameController>();
            
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
            
            if (patternPanel != null)
                patternPanel.SetActive(false);
            
            if (pvpPanel != null)
                pvpPanel.SetActive(false);
            
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(true);
            
            // Скрыть кнопки во время меню
            if (menuButton != null)
                menuButton.gameObject.SetActive(false);
            
            SetupButtons();
            UpdateControls();
            
            Debug.Log("=== HUD START COMPLETED ===");
        }

        private void SetupButtons()
        {
            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);
            
            if (singlePlayerButton != null)
                singlePlayerButton.onClick.AddListener(() => StartGameWithMode(false));
            
            if (pvpModeButton != null)
                pvpModeButton.onClick.AddListener(() => StartGameWithMode(true));
            
            if (menuButton != null)
                menuButton.onClick.AddListener(OnReturnToMenu);
        }

        private void StartGameWithMode(bool pvp)
        {
            if (gameController != null)
            {
                gameController.SetPvPMode(pvp);
            }
            
            OnStartGame();
        }

        private void OnStartGame()
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);
            
            // Показать кнопку меню
            if (menuButton != null)
                menuButton.gameObject.SetActive(true);
            
            if (gameController != null)
            {
                gameController.enabled = true;
            }
        }
        
        /// <summary>
        /// Показать предупреждение о недостаточном количестве клеток для старта
        /// </summary>
        public void ShowStartGameWarning(int p1Cells, int p2Cells, int requiredCells)
        {
            if (statusText != null)
            {
                statusText.text = $"<color=red>ВНИМАНИЕ!</color> Каждый игрок должен выставить {requiredCells} клеток!\n" +
                                  $"Игрок 1: {p1Cells}/{requiredCells} | Игрок 2: {p2Cells}/{requiredCells}";
            }
        }

        private void OnReturnToMenu()
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(true);
            
            // Скрыть кнопку меню
            if (menuButton != null)
                menuButton.gameObject.SetActive(false);
            
            if (gameController != null)
            {
                gameController.Clear();
                gameController.enabled = false;
            }
            
            HideGameOver();
        }



        /// <summary>
        /// Обновить состояние игры
        /// </summary>
        public void UpdateGameState(bool isPaused, bool isRunning, float stepDelay)
        {
            if (statusText != null)
            {
                string status = isPaused ? "[ПАУЗА]" : (isRunning ? "[ИГРАЕТ]" : "[ОСТАНОВЛЕНО]");
                statusText.text = $"Статус: {status}";
                statusText.color = isPaused ? Color.yellow : (isRunning ? Color.green : Color.gray);
            }
            
            if (speedText != null)
            {
                float stepsPerSecond = stepDelay > 0 ? 1f / stepDelay : 0;
                speedText.text = $"Скорость: {stepsPerSecond:F1} шаг/сек";
            }
        }

        /// <summary>
        /// Обновить информацию о расстановке в ПВП
        /// </summary>
        public void UpdatePvPSetup(CellType currentPlayer, int p1Placed, int p2Placed, int maxCells)
        {
            if (pvpPanel != null)
                pvpPanel.SetActive(true);
            
            if (currentPlayerText != null)
            {
                string playerName = currentPlayer == CellType.Player1 ? "Игрок 1 (Голубой)" : "Игрок 2 (Красный)";
                currentPlayerText.text = $"Ход: {playerName}";
            }
            
            if (player1ScoreText != null)
            {
                player1ScoreText.text = $"П1 размещено: {p1Placed}/{maxCells}";
            }
            
            if (player2ScoreText != null)
            {
                player2ScoreText.text = $"П2 размещено: {p2Placed}/{maxCells}";
            }
            
            if (player1AliveText != null)
                player1AliveText.text = "";
            
            if (player2AliveText != null)
                player2AliveText.text = "";
        }

        /// <summary>
        /// Обновить счет в ПВП режиме
        /// </summary>
        public void UpdatePvPScore(int p1Score, int p2Score, int p1Alive, int p2Alive)
        {
            if (pvpPanel != null)
                pvpPanel.SetActive(true);
            
            if (currentPlayerText != null)
                currentPlayerText.text = "Игра идёт";
            
            if (player1ScoreText != null)
            {
                player1ScoreText.text = $"П1 Очки: {p1Score}";
            }
            
            if (player2ScoreText != null)
            {
                player2ScoreText.text = $"П2 Очки: {p2Score}";
            }
            
            if (player1AliveText != null)
            {
                player1AliveText.text = $"П1 Живых: {p1Alive}";
            }
            
            if (player2AliveText != null)
            {
                player2AliveText.text = $"П2 Живых: {p2Alive}";
            }
        }

        /// <summary>
        /// Обновить режим размещения паттернов - ПАНЕЛЬ СПРАВА УБРАНА!
        /// </summary>
        public void UpdatePatternMode(string patternName)
        {
            // УБРАЛ ПАНЕЛЬ СПРАВА - МЕШАЕТ!
            // if (patternPanel != null)
            //     patternPanel.SetActive(true);
            
            Debug.Log($"HUD: Pattern selected: {patternName}");
        }

        /// <summary>
        /// Скрыть панель паттернов
        /// </summary>
        public void HidePatternPanel()
        {
            if (patternPanel != null)
                patternPanel.SetActive(false);
        }

        /// <summary>
        /// Показать экран окончания игры
        /// </summary>
        public void ShowGameOver(string winner, int p1Score, int p2Score)
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            
            if (winnerText != null)
            {
                winnerText.text = winner;
            }
            
            if (finalScoreText != null)
            {
                finalScoreText.text = $"Игрок 1: {p1Score} очков\nИгрок 2: {p2Score} очков";
            }
        }

        /// <summary>
        /// Скрыть экран окончания игры
        /// </summary>
        public void HideGameOver()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
        }

        /// <summary>
        /// Обновить текст управления
        /// </summary>
        private void UpdateControls()
        {
            if (controlsText != null)
            {
                controlsText.text = 
                    "<b>УПРАВЛЕНИЕ</b>\n" +
                    "SPACE-Пауза | S-Шаг | C-Очистить | R-Случайно | +/-Скорость\n" +
                    "P - Смена Игрока";
                    
                // Включить перенос слов чтобы не разбивало
                controlsText.enableWordWrapping = true;
                controlsText.overflowMode = TextOverflowModes.Overflow;
            }
        }

        /// <summary>
        /// Обработчик кнопки рестарта
        /// </summary>
        private void OnRestartClicked()
        {
            HideGameOver();
            
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
}
