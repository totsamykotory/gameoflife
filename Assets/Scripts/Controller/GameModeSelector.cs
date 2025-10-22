using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

namespace GameOfLife.Controller
{
    /// <summary>
    /// Селектор режима игры (одиночная/ПВП) с настройками
    /// </summary>
    public class GameModeSelector : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private Button singlePlayerButton;
        [SerializeField] private Button pvpButton;
        [SerializeField] private Button startButton;
        
        [Header("Settings")]
        [SerializeField] private Slider gridSizeSlider;
        [SerializeField] private TextMeshProUGUI gridSizeText;
        [SerializeField] private Slider cellsPerPlayerSlider;
        [SerializeField] private TextMeshProUGUI cellsPerPlayerText;
        [SerializeField] private GameObject pvpSettings;
        
        [Header("Game Scene")]
        [SerializeField] private string gameSceneName = "SampleScene";
        
        private bool isPvPMode = false;
        private int gridSize = 50;
        private int cellsPerPlayer = 20;

        private void Start()
        {
            SetupUI();
            UpdateUI();
        }

        private void SetupUI()
        {
            if (singlePlayerButton != null)
                singlePlayerButton.onClick.AddListener(() => SelectMode(false));
            
            if (pvpButton != null)
                pvpButton.onClick.AddListener(() => SelectMode(true));
            
            if (startButton != null)
                startButton.onClick.AddListener(StartGame);
            
            if (gridSizeSlider != null)
            {
                gridSizeSlider.minValue = 20;
                gridSizeSlider.maxValue = 100;
                gridSizeSlider.value = gridSize;
                gridSizeSlider.onValueChanged.AddListener(OnGridSizeChanged);
            }
            
            if (cellsPerPlayerSlider != null)
            {
                cellsPerPlayerSlider.minValue = 5;
                cellsPerPlayerSlider.maxValue = 50;
                cellsPerPlayerSlider.value = cellsPerPlayer;
                cellsPerPlayerSlider.onValueChanged.AddListener(OnCellsPerPlayerChanged);
            }
            
            if (pvpSettings != null)
                pvpSettings.SetActive(false);
        }

        private void SelectMode(bool pvp)
        {
            isPvPMode = pvp;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (pvpSettings != null)
                pvpSettings.SetActive(isPvPMode);
            
            if (gridSizeText != null)
                gridSizeText.text = $"Grid Size: {gridSize}x{gridSize}";
            
            if (cellsPerPlayerText != null)
                cellsPerPlayerText.text = $"Cells per Player: {cellsPerPlayer}";
            
            // Подсветить выбранную кнопку
            if (singlePlayerButton != null)
            {
                var colors = singlePlayerButton.colors;
                colors.normalColor = isPvPMode ? Color.white : Color.green;
                singlePlayerButton.colors = colors;
            }
            
            if (pvpButton != null)
            {
                var colors = pvpButton.colors;
                colors.normalColor = isPvPMode ? Color.green : Color.white;
                pvpButton.colors = colors;
            }
        }

        private void OnGridSizeChanged(float value)
        {
            gridSize = Mathf.RoundToInt(value);
            UpdateUI();
        }

        private void OnCellsPerPlayerChanged(float value)
        {
            cellsPerPlayer = Mathf.RoundToInt(value);
            UpdateUI();
        }

        private void StartGame()
        {
            // Сохранить настройки в PlayerPrefs
            PlayerPrefs.SetInt("IsPvPMode", isPvPMode ? 1 : 0);
            PlayerPrefs.SetInt("GridSize", gridSize);
            PlayerPrefs.SetInt("CellsPerPlayer", cellsPerPlayer);
            PlayerPrefs.Save();
            
            // Скрыть меню и начать игру
            if (menuPanel != null)
                menuPanel.SetActive(false);
            
            // Если мы в той же сцене, активируем контроллер игры
            GameController gameController = FindFirstObjectByType<GameController>();
            if (gameController != null)
            {
                gameController.SetPvPMode(isPvPMode);
                gameController.SetGridSize(gridSize, gridSize);
                gameController.SetCellsPerPlayer(cellsPerPlayer);
                gameController.enabled = true;
            }
            else
            {
                // Иначе загружаем игровую сцену
                SceneManager.LoadScene(gameSceneName);
            }
        }

        /// <summary>
        /// Показать меню снова (для кнопки выхода в меню)
        /// </summary>
        public void ShowMenu()
        {
            if (menuPanel != null)
                menuPanel.SetActive(true);
            
            // Остановить игру
            GameController gameController = FindFirstObjectByType<GameController>();
            if (gameController != null)
            {
                gameController.enabled = false;
            }
        }

        /// <summary>
        /// Загрузить настройки из предыдущей сессии
        /// </summary>
        public static void LoadSettings(GameController controller)
        {
            if (PlayerPrefs.HasKey("IsPvPMode"))
            {
                bool pvp = PlayerPrefs.GetInt("IsPvPMode") == 1;
                int size = PlayerPrefs.GetInt("GridSize", 50);
                int cells = PlayerPrefs.GetInt("CellsPerPlayer", 20);
                
                controller.SetPvPMode(pvp);
                controller.SetGridSize(size, size);
                controller.SetCellsPerPlayer(cells);
            }
        }
    }
}
