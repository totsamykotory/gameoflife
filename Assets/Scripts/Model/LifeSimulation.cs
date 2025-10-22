using UnityEngine;

namespace GameOfLife.Model
{
    /// <summary>
    /// Типы клеток для режима ПВП
    /// </summary>
    public enum CellType
    {
        Dead = 0,
        Player1 = 1,  // Белая фишка
        Player2 = 2   // Черная фишка
    }

    /// <summary>
    /// Модель клеточного автомата "Жизнь" по правилам Конвея
    /// Поддерживает одиночный режим и режим ПВП для двух игроков
    /// </summary>
    public class LifeSimulation
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        
        private CellType[,] grid;
        private CellType[,] nextGrid;
        
        public int Player1Score { get; private set; }
        public int Player2Score { get; private set; }
        
        public bool IsPvPMode { get; set; }
        public bool IsGameOver { get; private set; }

        public LifeSimulation(int width, int height, bool isPvP = false)
        {
            Width = width;
            Height = height;
            IsPvPMode = isPvP;
            
            grid = new CellType[width, height];
            nextGrid = new CellType[width, height];
            
            Clear();
        }

        /// <summary>
        /// Очистить все поле
        /// </summary>
        public void Clear()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    grid[x, y] = CellType.Dead;
                    nextGrid[x, y] = CellType.Dead;
                }
            }
            
            Player1Score = 0;
            Player2Score = 0;
        }

        /// <summary>
        /// Получить состояние клетки
        /// </summary>
        public CellType GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return CellType.Dead;
            
            return grid[x, y];
        }

        /// <summary>
        /// Установить состояние клетки
        /// </summary>
        public void SetCell(int x, int y, CellType type)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return;
            
            grid[x, y] = type;
        }

        /// <summary>
        /// Переключить состояние клетки (для одиночного режима)
        /// </summary>
        public void ToggleCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return;
            
            if (IsPvPMode)
                return; // В ПВП режиме используем SetCell с конкретным игроком
            
            grid[x, y] = grid[x, y] == CellType.Dead ? CellType.Player1 : CellType.Dead;
        }

        /// <summary>
        /// Заполнить поле случайным образом
        /// </summary>
        public void Randomize(float fillPercentage = 0.3f)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (Random.value < fillPercentage)
                    {
                        grid[x, y] = CellType.Player1;
                    }
                    else
                    {
                        grid[x, y] = CellType.Dead;
                    }
                }
            }
        }

        /// <summary>
        /// Выполнить один шаг симуляции
        /// </summary>
        public void Step()
        {
            // Сбросить счетчики новых рождений для текущего шага
            int newPlayer1Cells = 0;
            int newPlayer2Cells = 0;
            int capturedByP1 = 0;
            int capturedByP2 = 0;
            
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    int aliveNeighbors = CountAliveNeighbors(x, y);
                    CellType currentCell = grid[x, y];
                    
                    // Правила Конвея
                    if (currentCell != CellType.Dead)
                    {
                        // Живая клетка
                        if (aliveNeighbors < 2 || aliveNeighbors > 3)
                        {
                            // Смерть от одиночества или перенаселения
                            nextGrid[x, y] = CellType.Dead;
                        }
                        else
                        {
                            // Выживание (2-3 соседа)
                            // PvP МЕХАНИКА: ЗАХВАТ ТЕРРИТОРИИ!
                            if (IsPvPMode && aliveNeighbors >= 2)
                            {
                                CellType dominantType = GetDominantNeighborType(x, y);
                                
                                // Если окружена противником - конвертируется!
                                if (dominantType != CellType.Dead && dominantType != currentCell)
                                {
                                    int enemyCount = CountNeighborsByType(x, y, dominantType);
                                    
                                    // Если 5+ вражеских соседей - захват!
                                    if (enemyCount >= 5)
                                    {
                                        nextGrid[x, y] = dominantType;
                                        
                                        if (dominantType == CellType.Player1)
                                            capturedByP1++;
                                        else
                                            capturedByP2++;
                                    }
                                    else
                                    {
                                        nextGrid[x, y] = currentCell;
                                    }
                                }
                                else
                                {
                                    nextGrid[x, y] = currentCell;
                                }
                            }
                            else
                            {
                                nextGrid[x, y] = currentCell;
                            }
                        }
                    }
                    else
                    {
                        // Мертвая клетка
                        if (aliveNeighbors == 3)
                        {
                            // Рождение новой клетки
                            if (IsPvPMode)
                            {
                                // В режиме ПВП определяем цвет по большинству соседей
                                CellType newCellType = DetermineNewCellType(x, y);
                                nextGrid[x, y] = newCellType;
                                
                                // Начисляем очки за рождение
                                if (newCellType == CellType.Player1)
                                    newPlayer1Cells++;
                                else if (newCellType == CellType.Player2)
                                    newPlayer2Cells++;
                            }
                            else
                            {
                                // В одиночном режиме всегда Player1
                                nextGrid[x, y] = CellType.Player1;
                            }
                        }
                        else
                        {
                            nextGrid[x, y] = CellType.Dead;
                        }
                    }
                }
            }
            
            Player1Score += newPlayer1Cells * 2 + capturedByP1 * 5;
            Player2Score += newPlayer2Cells * 2 + capturedByP2 * 5;
            
            CellType[,] temp = grid;
            grid = nextGrid;
            nextGrid = temp;
            
            if (IsPvPMode)
            {
                CheckGameOver();
            }
        }

        /// <summary>
        /// Подсчитать количество живых соседей
        /// </summary>
        private int CountAliveNeighbors(int x, int y)
        {
            int count = 0;
            
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue;
                    
                    int nx = x + dx;
                    int ny = y + dy;
                    
                    if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                    {
                        if (grid[nx, ny] != CellType.Dead)
                            count++;
                    }
                }
            }
            
            return count;
        }

        /// <summary>
        /// Определить тип новой клетки по большинству соседей (для ПВП режима)
        /// </summary>
        private CellType DetermineNewCellType(int x, int y)
        {
            int player1Count = 0;
            int player2Count = 0;
            
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue;
                    
                    int nx = x + dx;
                    int ny = y + dy;
                    
                    if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                    {
                        if (grid[nx, ny] == CellType.Player1)
                            player1Count++;
                        else if (grid[nx, ny] == CellType.Player2)
                            player2Count++;
                    }
                }
            }
            
            // Определяем победителя по большинству
            if (player1Count > player2Count)
                return CellType.Player1;
            else if (player2Count > player1Count)
                return CellType.Player2;
            else
                // При равенстве выбираем случайно
                return Random.value > 0.5f ? CellType.Player1 : CellType.Player2;
        }
        
        /// <summary>
        /// Получить доминирующий тип соседей (для захвата территории)
        /// </summary>
        private CellType GetDominantNeighborType(int x, int y)
        {
            int player1Count = CountNeighborsByType(x, y, CellType.Player1);
            int player2Count = CountNeighborsByType(x, y, CellType.Player2);
            
            if (player1Count > player2Count)
                return CellType.Player1;
            else if (player2Count > player1Count)
                return CellType.Player2;
            else
                return CellType.Dead;
        }
        
        /// <summary>
        /// Подсчитать соседей определенного типа
        /// </summary>
        private int CountNeighborsByType(int x, int y, CellType type)
        {
            int count = 0;
            
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue;
                    
                    int nx = x + dx;
                    int ny = y + dy;
                    
                    if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                    {
                        if (grid[nx, ny] == type)
                            count++;
                    }
                }
            }
            
            return count;
        }

        /// <summary>
        /// Проверить, есть ли живые клетки на поле
        /// </summary>
        public bool HasAliveCells()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (grid[x, y] != CellType.Dead)
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Подсчитать живые клетки каждого игрока
        /// </summary>
        public (int player1Alive, int player2Alive) CountAliveCells()
        {
            int player1 = 0;
            int player2 = 0;
            
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (grid[x, y] == CellType.Player1)
                        player1++;
                    else if (grid[x, y] == CellType.Player2)
                        player2++;
                }
            }
            
            return (player1, player2);
        }

        /// <summary>
        /// Разместить фигуру на поле
        /// </summary>
        public void PlacePattern(int startX, int startY, bool[,] pattern, CellType cellType)
        {
            int patternWidth = pattern.GetLength(0);
            int patternHeight = pattern.GetLength(1);
            
            for (int x = 0; x < patternWidth; x++)
            {
                for (int y = 0; y < patternHeight; y++)
                {
                    if (pattern[x, y])
                    {
                        int worldX = startX + x;
                        int worldY = startY + y;
                        
                        if (worldX >= 0 && worldX < Width && worldY >= 0 && worldY < Height)
                        {
                            grid[worldX, worldY] = cellType;
                        }
                    }
                }
            }
        }

        public void ResetScores()
        {
            Player1Score = 0;
            Player2Score = 0;
            IsGameOver = false;
        }
        
        private void CheckGameOver()
        {
            int p1Count = 0;
            int p2Count = 0;
            
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (grid[x, y] == CellType.Player1)
                        p1Count++;
                    else if (grid[x, y] == CellType.Player2)
                        p2Count++;
                }
            }
            
            if (p1Count == 0 || p2Count == 0)
            {
                IsGameOver = true;
            }
        }
    }
}
