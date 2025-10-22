using UnityEngine;
using GameOfLife.Model;

namespace GameOfLife.View
{
    /// <summary>
    /// Визуальное представление клетки с анимациями рождения и смерти
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class CellView : MonoBehaviour
    {
        [Header("Colors")]
        [SerializeField] private Color aliveColor = Color.white;
        [SerializeField] private Color player1Color = Color.white;
        [SerializeField] private Color player2Color = Color.black;
        [SerializeField] private Color deadColor = new Color(0.2f, 0.2f, 0.2f, 0.3f);
        
        [Header("Animation Settings")]
        [SerializeField] private float birthDuration = 0.3f;
        [SerializeField] private float deathDuration = 0.25f;
        [SerializeField] private AnimationCurve birthCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private AnimationCurve deathCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
        
        private SpriteRenderer spriteRenderer;
        private CellType currentState;
        private CellType targetState;
        
        private float animationProgress = 1f;
        private bool isAnimating = false;
        
        private Vector3 birthStartScale = Vector3.zero;
        private Vector3 normalScale = Vector3.one;

        public int X { get; set; }
        public int Y { get; set; }

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            currentState = CellType.Dead;
            targetState = CellType.Dead;
            
            // Установка начального цвета
            UpdateColor(CellType.Dead, instant: true);
        }

        /// <summary>
        /// Установить состояние клетки с анимацией
        /// </summary>
        public void SetState(CellType newState, bool animate = true)
        {
            // НЕ запускаем анимацию если состояние не изменилось
            if (currentState == newState && !isAnimating)
                return;
            
            // Если уже анимируемся к этому же состоянию - ничего не делаем
            if (isAnimating && targetState == newState)
                return;
            
            targetState = newState;
            
            if (animate && Application.isPlaying && currentState != newState)
            {
                StartAnimation();
            }
            else
            {
                currentState = newState;
                UpdateColor(newState, instant: true);
            }
        }

        /// <summary>
        /// Получить текущее состояние
        /// </summary>
        public CellType GetState()
        {
            return currentState;
        }

        /// <summary>
        /// Начать анимацию перехода
        /// </summary>
        private void StartAnimation()
        {
            isAnimating = true;
            animationProgress = 0f;
        }

        private void Update()
        {
            if (!isAnimating)
                return;
            
            // Определяем тип анимации
            bool isBirth = currentState == CellType.Dead && targetState != CellType.Dead;
            bool isDeath = currentState != CellType.Dead && targetState == CellType.Dead;
            
            float duration = isBirth ? birthDuration : deathDuration;
            AnimationCurve curve = isBirth ? birthCurve : deathCurve;
            
            animationProgress += Time.deltaTime / duration;
            
            if (animationProgress >= 1f)
            {
                // Анимация завершена
                animationProgress = 1f;
                isAnimating = false;
                currentState = targetState;
                UpdateColor(currentState, instant: true);
                transform.localScale = normalScale;
            }
            else
            {
                // Обновление анимации
                float t = curve.Evaluate(animationProgress);
                
                if (isBirth)
                {
                    // Анимация рождения: масштабирование от 0 до 1
                    transform.localScale = Vector3.Lerp(birthStartScale, normalScale, t);
                    UpdateColor(targetState, instant: false, alpha: t);
                }
                else if (isDeath)
                {
                    // Анимация смерти: масштабирование от 1 до 0
                    transform.localScale = Vector3.Lerp(normalScale, birthStartScale, t);
                    UpdateColor(currentState, instant: false, alpha: 1f - t);
                }
                else
                {
                    // Переход между цветами (например, смена игрока)
                    Color fromColor = GetColorForState(currentState);
                    Color toColor = GetColorForState(targetState);
                    spriteRenderer.color = Color.Lerp(fromColor, toColor, t);
                }
            }
        }

        /// <summary>
        /// Обновить цвет клетки
        /// </summary>
        private void UpdateColor(CellType state, bool instant, float alpha = 1f)
        {
            Color targetColor = GetColorForState(state);
            targetColor.a *= alpha;
            
            if (instant)
            {
                spriteRenderer.color = targetColor;
            }
            else
            {
                spriteRenderer.color = targetColor;
            }
        }

        /// <summary>
        /// Получить цвет для состояния
        /// </summary>
        private Color GetColorForState(CellType state)
        {
            switch (state)
            {
                case CellType.Player1:
                    return player1Color;
                case CellType.Player2:
                    return player2Color;
                case CellType.Dead:
                default:
                    return deadColor;
            }
        }

        /// <summary>
        /// Мгновенно установить состояние без анимации
        /// </summary>
        public void SetStateInstant(CellType newState)
        {
            currentState = newState;
            targetState = newState;
            isAnimating = false;
            animationProgress = 1f;
            UpdateColor(newState, instant: true);
            transform.localScale = normalScale;
        }

        /// <summary>
        /// Подсветить клетку (для наведения мыши)
        /// </summary>
        public void SetHighlight(bool highlighted)
        {
            if (highlighted)
            {
                // Немного увеличиваем масштаб при наведении
                transform.localScale = normalScale * 1.1f;
            }
            else
            {
                if (!isAnimating)
                    transform.localScale = normalScale;
            }
        }

        private void OnMouseEnter()
        {
            if (!isAnimating)
                SetHighlight(true);
        }

        private void OnMouseExit()
        {
            SetHighlight(false);
        }

        /// <summary>
        /// Настроить цвета для режима игры
        /// </summary>
        public void SetupColors(Color p1Color, Color p2Color, Color dColor)
        {
            player1Color = p1Color;
            player2Color = p2Color;
            deadColor = dColor;
            
            // Обновляем текущий цвет
            if (!isAnimating)
                UpdateColor(currentState, instant: true);
        }
    }
}
