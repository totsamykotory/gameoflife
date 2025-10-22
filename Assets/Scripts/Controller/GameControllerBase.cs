using UnityEngine;
using GameOfLife.Model;
using GameOfLife.View;

namespace GameOfLife.Controller
{
    /// <summary>
    /// Базовый класс контроллера игры с общей логикой
    /// </summary>
    public abstract class GameControllerBase : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] protected int gridWidth = 50;
        [SerializeField] protected int gridHeight = 50;
        
        [Header("Simulation Settings")]
        [SerializeField] protected float minStepDelay = 0.05f;
        [SerializeField] protected float maxStepDelay = 2f;
        [SerializeField] protected float defaultStepDelay = 0.2f;
        
        [Header("References")]
        [SerializeField] protected GameObject cellPrefab;
        [SerializeField] protected Transform gridContainer;
        [SerializeField] protected CameraController cameraController;
        
        protected LifeSimulation simulation;
        protected CellView[,] cellViews;
        
        protected bool isRunning = false;
        protected bool isPaused = true;
        protected float stepDelay;
        protected float timeSinceLastStep = 0f;
        
        protected virtual void Awake()
        {
            stepDelay = defaultStepDelay;
        }

        protected virtual void Start()
        {
            Debug.Log($"GameController.Start: Initializing with grid {gridWidth}x{gridHeight}");
            
            if (cellPrefab == null)
            {
                Debug.LogError("GameController.Start: Cell prefab is NULL!");
                return;
            }
            
            InitializeSimulation();
            Debug.Log($"GameController.Start: Simulation created");
            
            CreateGrid();
            Debug.Log($"GameController.Start: Grid created with {gridWidth * gridHeight} cells");
            
            if (cameraController != null)
            {
                cameraController.ResetCamera(gridWidth, gridHeight);
                cameraController.SetPanBounds(gridWidth, gridHeight);
                Debug.Log($"GameController.Start: Camera configured");
            }
            else
            {
                Debug.LogWarning("GameController.Start: Camera controller is NULL!");
            }
            
            Debug.Log("GameController.Start: Initialization complete!");
        }

        /// <summary>
        /// Инициализация симуляции
        /// </summary>
        protected virtual void InitializeSimulation()
        {
            simulation = new LifeSimulation(gridWidth, gridHeight, IsPvPMode());
        }

        /// <summary>
        /// Создать визуальную сетку
        /// </summary>
        protected virtual void CreateGrid()
        {
            if (cellPrefab == null)
            {
                Debug.LogError("Cell prefab is not assigned!");
                return;
            }
            
            if (gridContainer == null)
            {
                GameObject container = new GameObject("Grid Container");
                gridContainer = container.transform;
            }
            
            cellViews = new CellView[gridWidth, gridHeight];
            
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    Vector3 position = new Vector3(x, y, 0);
                    GameObject cellObj = Instantiate(cellPrefab, position, Quaternion.identity, gridContainer);
                    cellObj.name = $"Cell ({x}, {y})";
                    cellObj.SetActive(true); // Активируем клетку
                    
                    CellView cellView = cellObj.GetComponent<CellView>();
                    if (cellView != null)
                    {
                        cellView.X = x;
                        cellView.Y = y;
                        cellView.SetStateInstant(CellType.Dead);
                        cellViews[x, y] = cellView;
                    }
                    else
                    {
                        Debug.LogError($"CellView component not found on cell ({x}, {y})!");
                    }
                }
            }
        }

        protected virtual void Update()
        {
            if (simulation == null || cellViews == null)
                return;
            
            HandleInput();
            
            if (isRunning && !isPaused)
            {
                timeSinceLastStep += Time.deltaTime;
                
                if (timeSinceLastStep >= stepDelay)
                {
                    Step();
                    timeSinceLastStep = 0f;
                    
                    if (simulation.IsGameOver)
                    {
                        isRunning = false;
                        isPaused = true;
                    }
                }
            }
        }

        /// <summary>
        /// Обработка ввода
        /// </summary>
        protected virtual void HandleInput()
        {
            // Пауза/Продолжить
            if (Input.GetKeyDown(KeyCode.Space))
            {
                TogglePause();
            }
            
            // Один шаг (только на паузе)
            if (Input.GetKeyDown(KeyCode.S) && isPaused)
            {
                Step();
            }
            
            // Очистить поле
            if (Input.GetKeyDown(KeyCode.C))
            {
                Clear();
            }
            
            // Рандом
            if (Input.GetKeyDown(KeyCode.R))
            {
                Randomize();
            }
            
            // Изменение скорости
            if (Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyDown(KeyCode.Equals))
            {
                IncreaseSpeed();
            }
            
            if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus) || Input.GetKeyDown(KeyCode.Underscore))
            {
                DecreaseSpeed();
            }
            
            // Клик по клетке - ТЕПЕРЬ РАБОТАЕТ ВСЕГДА, не только на паузе
            if (Input.GetMouseButtonDown(0) && !IsCameraDragging())
            {
                HandleCellClick();
            }
        }

        /// <summary>
        /// Переключить паузу
        /// </summary>
        public virtual void TogglePause()
        {
            if (!isRunning)
            {
                isRunning = true;
                isPaused = false;
            }
            else
            {
                isPaused = !isPaused;
            }
            
            OnPauseChanged();
        }

        /// <summary>
        /// Выполнить один шаг симуляции
        /// </summary>
        public virtual void Step()
        {
            if (simulation == null)
                return;
            
            simulation.Step();
            UpdateGrid();
            OnStepCompleted();
        }

        /// <summary>
        /// Очистить поле
        /// </summary>
        public virtual void Clear()
        {
            if (simulation == null)
                return;
            
            simulation.Clear();
            UpdateGrid(instant: true);
            OnGridCleared();
        }

        /// <summary>
        /// Заполнить поле случайным образом
        /// </summary>
        public virtual void Randomize()
        {
            if (simulation == null)
                return;
            
            simulation.Randomize(0.3f);
            UpdateGrid(instant: true);
        }

        /// <summary>
        /// Обновить визуальное представление сетки
        /// </summary>
        protected virtual void UpdateGrid(bool instant = false)
        {
            if (simulation == null || cellViews == null)
                return;
            
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    CellType cellState = simulation.GetCell(x, y);
                    
                    if (instant)
                        cellViews[x, y].SetStateInstant(cellState);
                    else
                        cellViews[x, y].SetState(cellState, animate: true);
                }
            }
        }

        /// <summary>
        /// Увеличить скорость симуляции
        /// </summary>
        public virtual void IncreaseSpeed()
        {
            stepDelay = Mathf.Max(stepDelay * 0.75f, minStepDelay);
            OnSpeedChanged();
        }

        /// <summary>
        /// Уменьшить скорость симуляции
        /// </summary>
        public virtual void DecreaseSpeed()
        {
            stepDelay = Mathf.Min(stepDelay * 1.33f, maxStepDelay);
            OnSpeedChanged();
        }

        /// <summary>
        /// Обработка клика по клетке
        /// </summary>
        protected virtual void HandleCellClick()
        {
            if (cellViews == null || simulation == null)
                return;
            
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            int x = Mathf.RoundToInt(worldPos.x);
            int y = Mathf.RoundToInt(worldPos.y);
            
            if (x >= 0 && x < gridWidth && y >= 0 && y < gridHeight)
            {
                OnCellClicked(x, y);
            }
        }

        /// <summary>
        /// Проверить, перетаскивается ли камера
        /// </summary>
        protected bool IsCameraDragging()
        {
            return cameraController != null && cameraController.IsDragging();
        }

        /// <summary>
        /// Разместить паттерн на поле
        /// </summary>
        public virtual void PlacePattern(string patternName, int x, int y, CellType cellType)
        {
            if (simulation == null)
                return;
            
            bool[,] pattern = PatternLibrary.GetPattern(patternName);
            simulation.PlacePattern(x, y, pattern, cellType);
            UpdateGrid(instant: true);
        }

        // События для переопределения в наследниках
        protected virtual void OnPauseChanged() { }
        protected virtual void OnStepCompleted() { }
        protected virtual void OnGridCleared() { }
        protected virtual void OnSpeedChanged() { }
        protected virtual void OnCellClicked(int x, int y) { }
        
        // Свойства
        public bool IsRunning => isRunning;
        public bool IsPaused => isPaused;
        public float StepDelay => stepDelay;
        public LifeSimulation Simulation => simulation;
        
        // Абстрактные методы
        protected abstract bool IsPvPMode();
    }
}
