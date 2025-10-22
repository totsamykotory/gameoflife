using UnityEngine;
using TMPro;
using UnityEngine.UI;
using GameOfLife.Controller;
using GameOfLife.View;

namespace GameOfLife
{
    /// <summary>
    /// Автоматическая настройка всей игры - создает все необходимые объекты
    /// Просто добавьте этот скрипт на пустой GameObject и нажмите Play!
    /// </summary>
    public class GameSetup : MonoBehaviour
    {
        [Header("Game Settings")]
        [SerializeField] private int gridWidth = 30;
        [SerializeField] private int gridHeight = 30;
        [SerializeField] private bool startInPvPMode = false;
        [SerializeField] private int cellsPerPlayer = 15;
        
        [Header("Visual Settings")]
        [SerializeField] private Color player1Color = new Color(0.0f, 0.5f, 1f);
        [SerializeField] private Color player2Color = new Color(1f, 0.0f, 0.0f);
        [SerializeField] private Color deadColor = new Color(0.2f, 0.2f, 0.2f, 0.3f);
        [SerializeField] private float cellSize = 1f;
        
        [Header("Camera Settings")]
        [SerializeField] private float cameraZDistance = -10f;

        private void Start()
        {
            Debug.Log("=== GameSetup: Starting automatic setup ===");
            
            // Создаем все необходимые объекты
            Debug.Log("GameSetup: Step 1/5 - Creating camera...");
            CreateCamera();
            
            Debug.Log("GameSetup: Step 2/5 - Creating cell prefab...");
            GameObject cellPrefab = CreateCellPrefab();
            
            Debug.Log("GameSetup: Step 3/5 - Creating canvas...");
            GameObject canvas = CreateCanvas();
            
            Debug.Log("GameSetup: Step 4/5 - Creating HUD...");
            GameObject hudController = CreateHUD(canvas);
            
            Debug.Log("GameSetup: Step 5/5 - Creating game controller...");
            CreateGameController(cellPrefab, hudController);
            
            Debug.Log("=== GameSetup: Setup complete! Game is ready to play ===");
            Debug.Log("Controls: SPACE - pause/play, R - random, C - clear, S - step, +/- - speed");
        }

        /// <summary>
        /// Создать и настроить камеру
        /// </summary>
        private void CreateCamera()
        {
            Camera mainCam = Camera.main;
            
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
            }
            
            // Настройка камеры для 2D
            mainCam.orthographic = true;
            mainCam.orthographicSize = Mathf.Max(gridWidth, gridHeight) / 2f + 5f;
            mainCam.transform.position = new Vector3(gridWidth / 2f, gridHeight / 2f, cameraZDistance);
            mainCam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            
            // Добавить контроллер камеры
            CameraController camController = mainCam.GetComponent<CameraController>();
            if (camController == null)
            {
                camController = mainCam.gameObject.AddComponent<CameraController>();
            }
            
            Debug.Log("GameSetup: Camera created and configured");
        }

        /// <summary>
        /// Создать префаб клетки программно
        /// </summary>
        private GameObject CreateCellPrefab()
        {
            GameObject cellPrefab = new GameObject("Cell Prefab");
            cellPrefab.transform.localScale = Vector3.one * cellSize;
            
            // Sprite Renderer
            SpriteRenderer spriteRenderer = cellPrefab.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = CreateSquareSprite();
            spriteRenderer.sortingOrder = 0;
            
            // Box Collider для кликов
            BoxCollider2D collider = cellPrefab.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            
            // CellView компонент
            CellView cellView = cellPrefab.AddComponent<CellView>();
            
            // Настроить цвета через рефлексию (так как поля private с SerializeField)
            var cellViewType = typeof(CellView);
            var player1ColorField = cellViewType.GetField("player1Color", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var player2ColorField = cellViewType.GetField("player2Color", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var deadColorField = cellViewType.GetField("deadColor", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (player1ColorField != null) player1ColorField.SetValue(cellView, player1Color);
            if (player2ColorField != null) player2ColorField.SetValue(cellView, player2Color);
            if (deadColorField != null) deadColorField.SetValue(cellView, deadColor);
            
            cellPrefab.SetActive(false); // Отключаем префаб
            
            Debug.Log($"GameSetup: Cell prefab created (Active: {cellPrefab.activeSelf})");
            Debug.Log($"GameSetup: Cell prefab has {cellPrefab.GetComponents<Component>().Length} components");
            return cellPrefab;
        }

        /// <summary>
        /// Создать простой квадратный спрайт
        /// </summary>
        private Sprite CreateSquareSprite()
        {
            // Создаем текстуру 8x8 белого цвета
            Texture2D texture = new Texture2D(8, 8);
            Color[] pixels = new Color[64];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }
            texture.SetPixels(pixels);
            texture.filterMode = FilterMode.Point;
            texture.Apply();
            
            // Создаем спрайт из текстуры
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, 8, 8),
                new Vector2(0.5f, 0.5f),
                8f
            );
            
            return sprite;
        }

        /// <summary>
        /// Создать Canvas для UI
        /// </summary>
        private GameObject CreateCanvas()
        {
            GameObject canvasObj = new GameObject("Game Canvas");
            
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            GraphicRaycaster raycaster = canvasObj.AddComponent<GraphicRaycaster>();
            raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None; // НЕ блокируем клики на игровом поле
            
            // Убедимся что есть EventSystem
            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            
            Debug.Log("GameSetup: Canvas created");
            return canvasObj;
        }

        /// <summary>
        /// Создать HUD элементы
        /// </summary>
        private GameObject CreateHUD(GameObject canvas)
        {
            GameObject hudObj = new GameObject("HUD Controller");
            hudObj.transform.SetParent(canvas.transform, false);
            
            HUDController hudController = hudObj.AddComponent<HUDController>();
            
            // Создать текстовые элементы (без дополнительного фона)
            GameObject statusText = CreateTextElement("Status Text", canvas.transform, 
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -10), new Vector2(300, 50), 20);
            
            GameObject speedText = CreateTextElement("Speed Text", canvas.transform,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -40), new Vector2(300, 50), 20);
            
            GameObject controlsText = CreateTextElement("Controls Text", canvas.transform,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(800, 80), 16);
            controlsText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;
            
            // Добавить полупрозрачный фон для читаемости
            GameObject controlsBg = new GameObject("Controls Background");
            controlsBg.transform.SetParent(controlsText.transform, false);
            controlsBg.transform.SetAsFirstSibling(); // За текстом
            
            Image controlsBgImage = controlsBg.AddComponent<Image>();
            controlsBgImage.color = new Color(0, 0, 0, 0.7f);
            
            RectTransform controlsBgRt = controlsBg.GetComponent<RectTransform>();
            controlsBgRt.anchorMin = Vector2.zero;
            controlsBgRt.anchorMax = Vector2.one;
            controlsBgRt.sizeDelta = Vector2.zero;
            controlsBgRt.offsetMin = new Vector2(-10, -5);
            controlsBgRt.offsetMax = new Vector2(10, 5);
            
            // Создать панель ПВП
            GameObject pvpPanel = CreatePanel("PvP Panel", canvas.transform,
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -10), new Vector2(300, 200));
            pvpPanel.SetActive(false);
            
            GameObject p1ScoreText = CreateTextElement("P1 Score", pvpPanel.transform,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -10), new Vector2(280, 30), 18);
            
            GameObject p2ScoreText = CreateTextElement("P2 Score", pvpPanel.transform,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -50), new Vector2(280, 30), 18);
            
            GameObject p1AliveText = CreateTextElement("P1 Alive", pvpPanel.transform,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -90), new Vector2(280, 30), 16);
            
            GameObject p2AliveText = CreateTextElement("P2 Alive", pvpPanel.transform,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -120), new Vector2(280, 30), 16);
            
            GameObject currentPlayerText = CreateTextElement("Current Player", pvpPanel.transform,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -160), new Vector2(280, 30), 16);
            
            // Создать панель паттернов
            GameObject patternPanel = CreatePanel("Pattern Panel", canvas.transform,
                new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(280, 120));
            patternPanel.SetActive(false);
            patternPanel.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.2f, 0.9f);
            
            GameObject patternNameText = CreateTextElement("Pattern Name", patternPanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(260, 100), 14);
            patternNameText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;
            
            // Создать панель Game Over
            GameObject gameOverPanel = CreatePanel("Game Over Panel", canvas.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(600, 400));
            gameOverPanel.SetActive(false);
            
            // Затемнение фона
            Image bgImage = gameOverPanel.GetComponent<Image>();
            bgImage.color = new Color(0, 0, 0, 0.9f);
            
            GameObject winnerText = CreateTextElement("Winner Text", gameOverPanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(550, 80), 36);
            winnerText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;
            winnerText.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            GameObject finalScoreText = CreateTextElement("Final Score", gameOverPanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(550, 100), 24);
            finalScoreText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;
            
            GameObject restartButton = CreateButton("Restart Button", gameOverPanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -130), new Vector2(200, 60),
                "Рестарт", 24);
            
            // ГЛАВНОЕ МЕНЮ
            GameObject mainMenuPanel = CreatePanel("Main Menu Panel", canvas.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(500, 400));
            mainMenuPanel.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            GameObject menuTitle = CreateTextElement("Menu Title", mainMenuPanel.transform,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(450, 60), 32);
            menuTitle.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;
            menuTitle.GetComponent<TextMeshProUGUI>().text = "GAME OF LIFE";
            menuTitle.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            
            GameObject singlePlayerBtn = CreateButton("Single Player Button", mainMenuPanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(300, 60),
                "Одиночная игра", 24);
            
            GameObject pvpBtn = CreateButton("PvP Button", mainMenuPanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -50), new Vector2(300, 60),
                "Режим ПВП (2 игрока)", 24);
            
            GameObject menuBtn = CreateButton("Menu Button", canvas.transform,
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(-120, -10), new Vector2(100, 40),
                "Меню", 16);
            
            // Связать все с HUDController через рефлексию
            var hudType = typeof(HUDController);
            SetField(hudType, hudController, "statusText", statusText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "speedText", speedText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "controlsText", controlsText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "pvpPanel", pvpPanel);
            SetField(hudType, hudController, "player1ScoreText", p1ScoreText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "player2ScoreText", p2ScoreText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "player1AliveText", p1AliveText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "player2AliveText", p2AliveText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "currentPlayerText", currentPlayerText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "patternPanel", patternPanel);
            SetField(hudType, hudController, "patternNameText", patternNameText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "gameOverPanel", gameOverPanel);
            SetField(hudType, hudController, "winnerText", winnerText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "finalScoreText", finalScoreText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "restartButton", restartButton.GetComponent<Button>());
            SetField(hudType, hudController, "mainMenuPanel", mainMenuPanel);
            SetField(hudType, hudController, "singlePlayerButton", singlePlayerBtn.GetComponent<Button>());
            SetField(hudType, hudController, "pvpModeButton", pvpBtn.GetComponent<Button>());
            SetField(hudType, hudController, "menuButton", menuBtn.GetComponent<Button>());
            SetField(hudType, hudController, "gameOverPanel", gameOverPanel);
            SetField(hudType, hudController, "winnerText", winnerText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "finalScoreText", finalScoreText.GetComponent<TextMeshProUGUI>());
            SetField(hudType, hudController, "restartButton", restartButton.GetComponent<Button>());
            
            Debug.Log("GameSetup: HUD created");
            return hudObj;
        }

        /// <summary>
        /// Создать контроллер игры
        /// </summary>
        private void CreateGameController(GameObject cellPrefab, GameObject hudController)
        {
            GameObject controllerObj = new GameObject("Game Controller");
            
            // ВАЖНО: сначала отключаем объект, чтобы компонент не запустился
            controllerObj.SetActive(false);
            
            GameController controller = controllerObj.AddComponent<GameController>();
            
            // Настроить через рефлексию
            var controllerType = typeof(GameController);
            var baseType = typeof(GameControllerBase);
            
            SetField(baseType, controller, "gridWidth", gridWidth);
            SetField(baseType, controller, "gridHeight", gridHeight);
            SetField(baseType, controller, "cellPrefab", cellPrefab);
            SetField(baseType, controller, "cameraController", Camera.main.GetComponent<CameraController>());
            
            SetField(controllerType, controller, "pvpMode", startInPvPMode);
            SetField(controllerType, controller, "cellsPerPlayer", cellsPerPlayer);
            
            // Теперь включаем но компонент остается disabled до выбора режима в меню
            controllerObj.SetActive(true);
            controller.enabled = false; // Отключаем до выбора в меню
            
            Debug.Log("GameSetup: Game Controller created (disabled, waiting for menu)");
        }

        /// <summary>
        /// Создать текстовый элемент
        /// </summary>
        private GameObject CreateTextElement(string name, Transform parent, 
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, int fontSize)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            
            RectTransform rt = textObj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            
            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.color = Color.white;
            text.text = name;
            
            return textObj;
        }

        /// <summary>
        /// Создать панель
        /// </summary>
        private GameObject CreatePanel(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject panelObj = new GameObject(name);
            panelObj.transform.SetParent(parent, false);
            
            RectTransform rt = panelObj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = anchorMin;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            
            Image image = panelObj.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0.7f);
            
            return panelObj;
        }

        /// <summary>
        /// Создать ScrollView для списка
        /// </summary>
        private GameObject CreateScrollView(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject scrollViewObj = new GameObject(name);
            scrollViewObj.transform.SetParent(parent, false);
            
            RectTransform rt = scrollViewObj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            
            Image bgImage = scrollViewObj.AddComponent<Image>();
            bgImage.color = new Color(0.05f, 0.05f, 0.1f, 0.9f);
            
            ScrollRect scrollRect = scrollViewObj.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            
            // Viewport
            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollViewObj.transform, false);
            
            RectTransform viewportRt = viewport.AddComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.sizeDelta = Vector2.zero;
            
            viewport.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            
            // Content
            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            
            RectTransform contentRt = content.AddComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(0, 800); // Высота контента
            
            VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.spacing = 5;
            layout.padding = new RectOffset(10, 10, 10, 10);
            
            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            scrollRect.viewport = viewportRt;
            scrollRect.content = contentRt;
            
            return scrollViewObj;
        }

        /// <summary>
        /// Создать кнопку
        /// </summary>
        private GameObject CreateButton(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta,
            string buttonText, int fontSize)
        {
            GameObject buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent, false);
            
            RectTransform rt = buttonObj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            
            Image image = buttonObj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.6f, 0.2f, 1f);
            
            Button button = buttonObj.AddComponent<Button>();
            button.targetGraphic = image;
            
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);
            
            RectTransform textRt = textObj.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.sizeDelta = Vector2.zero;
            
            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = buttonText;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            
            return buttonObj;
        }

        /// <summary>
        /// Установить приватное поле через рефлексию
        /// </summary>
        private void SetField(System.Type type, object instance, string fieldName, object value)
        {
            var field = type.GetField(fieldName, 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance | 
                System.Reflection.BindingFlags.Public);
            
            if (field != null)
            {
                field.SetValue(instance, value);
            }
            else
            {
                Debug.LogWarning($"GameSetup: Field '{fieldName}' not found in {type.Name}");
            }
        }
    }
}
