using UnityEngine;

namespace GameOfLife.View
{
    /// <summary>
    /// Контроллер камеры с поддержкой zoom и панорамирования
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [Header("Zoom Settings")]
        [SerializeField] private float minZoom = 2f;
        [SerializeField] private float maxZoom = 50f;
        [SerializeField] private float zoomSpeed = 2f;
        [SerializeField] private float zoomSmoothness = 5f;
        
        [Header("Pan Settings")]
        [SerializeField] private bool limitPanning = true;
        [SerializeField] private Vector2 minPanBounds = new Vector2(-50, -50);
        [SerializeField] private Vector2 maxPanBounds = new Vector2(50, 50);
        
        private Camera cam;
        private float targetZoom;
        private Vector3 dragOrigin;
        private bool isDragging;
        
        private void Awake()
        {
            cam = GetComponent<Camera>();
            targetZoom = cam.orthographicSize;
        }

        private void Update()
        {
            HandleZoom();
            HandlePanning();
        }

        /// <summary>
        /// Обработка зума колесиком мыши
        /// </summary>
        private void HandleZoom()
        {
            float scrollInput = Input.GetAxis("Mouse ScrollWheel");
            
            if (Mathf.Abs(scrollInput) > 0.01f)
            {
                // Получаем позицию мыши в мировых координатах ДО зума
                Vector3 mouseWorldPosBefore = cam.ScreenToWorldPoint(Input.mousePosition);
                mouseWorldPosBefore.z = 0;
                
                // Изменяем целевой zoom
                targetZoom -= scrollInput * zoomSpeed;
                targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
                
                // Плавно применяем zoom
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSmoothness);
                
                // Получаем позицию мыши в мировых координатах ПОСЛЕ зума
                Vector3 mouseWorldPosAfter = cam.ScreenToWorldPoint(Input.mousePosition);
                mouseWorldPosAfter.z = 0;
                
                // Смещаем камеру чтобы точка под мышью осталась на месте
                Vector3 offset = mouseWorldPosBefore - mouseWorldPosAfter;
                Vector3 newPos = transform.position + offset;
                newPos.z = transform.position.z;
                
                if (limitPanning)
                {
                    newPos.x = Mathf.Clamp(newPos.x, minPanBounds.x, maxPanBounds.x);
                    newPos.y = Mathf.Clamp(newPos.y, minPanBounds.y, maxPanBounds.y);
                }
                
                transform.position = newPos;
            }
            else
            {
                // Плавное приближение к целевому zoom без скролла
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSmoothness);
            }
        }

        /// <summary>
        /// Обработка панорамирования средней кнопкой мыши или Ctrl+ЛКМ
        /// </summary>
        private void HandlePanning()
        {
            // Начало перетаскивания
            if (Input.GetMouseButtonDown(2) || (Input.GetKey(KeyCode.LeftControl) && Input.GetMouseButtonDown(0)))
            {
                dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
                dragOrigin.z = 0;
                isDragging = true;
            }
            
            // Процесс перетаскивания
            if (isDragging && (Input.GetMouseButton(2) || (Input.GetKey(KeyCode.LeftControl) && Input.GetMouseButton(0))))
            {
                Vector3 currentMousePos = cam.ScreenToWorldPoint(Input.mousePosition);
                currentMousePos.z = 0;
                
                Vector3 difference = dragOrigin - currentMousePos;
                Vector3 newPos = transform.position + difference;
                newPos.z = transform.position.z;
                
                if (limitPanning)
                {
                    newPos.x = Mathf.Clamp(newPos.x, minPanBounds.x, maxPanBounds.x);
                    newPos.y = Mathf.Clamp(newPos.y, minPanBounds.y, maxPanBounds.y);
                }
                
                transform.position = newPos;
            }
            
            // Завершение перетаскивания
            if (Input.GetMouseButtonUp(2) || Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }
        }

        /// <summary>
        /// Установить границы панорамирования на основе размера поля
        /// </summary>
        public void SetPanBounds(int gridWidth, int gridHeight, float margin = 10f)
        {
            minPanBounds = new Vector2(-margin, -margin);
            maxPanBounds = new Vector2(gridWidth + margin, gridHeight + margin);
        }

        /// <summary>
        /// Центрировать камеру на поле
        /// </summary>
        public void CenterOnGrid(int gridWidth, int gridHeight)
        {
            Vector3 center = new Vector3(gridWidth / 2f, gridHeight / 2f, transform.position.z);
            transform.position = center;
        }

        /// <summary>
        /// Сбросить камеру к начальному виду
        /// </summary>
        public void ResetCamera(int gridWidth, int gridHeight)
        {
            CenterOnGrid(gridWidth, gridHeight);
            
            // Автоматически подобрать zoom чтобы влезало все поле
            float aspectRatio = (float)Screen.width / Screen.height;
            float verticalSize = gridHeight / 2f + 2f;
            float horizontalSize = (gridWidth / 2f + 2f) / aspectRatio;
            
            targetZoom = Mathf.Max(verticalSize, horizontalSize);
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
            cam.orthographicSize = targetZoom;
        }

        /// <summary>
        /// Проверить, перетаскивается ли камера сейчас
        /// </summary>
        public bool IsDragging()
        {
            return isDragging;
        }

        /// <summary>
        /// Установить диапазон зума
        /// </summary>
        public void SetZoomRange(float min, float max)
        {
            minZoom = min;
            maxZoom = max;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }
    }
}
