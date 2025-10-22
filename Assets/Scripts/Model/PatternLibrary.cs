using UnityEngine;

namespace GameOfLife.Model
{
    /// <summary>
    /// Библиотека предопределенных фигур для Game of Life
    /// </summary>
    public static class PatternLibrary
    {
        // Статические структуры
        public static bool[,] Block => new bool[,]
        {
            { true, true },
            { true, true }
        };

        public static bool[,] Beehive => new bool[,]
        {
            { false, true, true, false },
            { true, false, false, true },
            { false, true, true, false }
        };

        public static bool[,] Boat => new bool[,]
        {
            { true, true, false },
            { true, false, true },
            { false, true, false }
        };

        public static bool[,] Loaf => new bool[,]
        {
            { false, true, true, false },
            { true, false, false, true },
            { false, true, false, true },
            { false, false, true, false }
        };

        // Осцилляторы (периодические)
        public static bool[,] Blinker => new bool[,]
        {
            { true, true, true }
        };

        public static bool[,] Toad => new bool[,]
        {
            { false, true, true, true },
            { true, true, true, false }
        };

        public static bool[,] Beacon => new bool[,]
        {
            { true, true, false, false },
            { true, true, false, false },
            { false, false, true, true },
            { false, false, true, true }
        };

        public static bool[,] Pulsar => new bool[,]
        {
            { false, false, true, true, true, false, false, false, true, true, true, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false },
            { true, false, false, false, false, true, false, true, false, false, false, false, true },
            { true, false, false, false, false, true, false, true, false, false, false, false, true },
            { true, false, false, false, false, true, false, true, false, false, false, false, true },
            { false, false, true, true, true, false, false, false, true, true, true, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, true, true, true, false, false, false, true, true, true, false, false },
            { true, false, false, false, false, true, false, true, false, false, false, false, true },
            { true, false, false, false, false, true, false, true, false, false, false, false, true },
            { true, false, false, false, false, true, false, true, false, false, false, false, true },
            { false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, true, true, true, false, false, false, true, true, true, false, false }
        };

        // Космические корабли (движущиеся)
        public static bool[,] Glider => new bool[,]
        {
            { false, true, false },
            { false, false, true },
            { true, true, true }
        };

        public static bool[,] LightweightSpaceship => new bool[,]
        {
            { false, true, false, false, true },
            { true, false, false, false, false },
            { true, false, false, false, true },
            { true, true, true, true, false }
        };

        public static bool[,] MiddleweightSpaceship => new bool[,]
        {
            { false, false, true, false, false, false },
            { true, false, false, false, true, false },
            { false, false, false, false, false, true },
            { true, false, false, false, false, true },
            { false, true, true, true, true, true }
        };

        // Ружья (генераторы)
        public static bool[,] GosperGliderGun => new bool[,]
        {
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, true, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, true, false, true, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, true, true, false, false, false, false, false, false, true, true, false, false, false, false, false, false, false, false, false, false, false, false, true, true },
            { false, false, false, false, false, false, false, false, false, false, false, true, false, false, false, true, false, false, false, false, true, true, false, false, false, false, false, false, false, false, false, false, false, false, true, true },
            { true, true, false, false, false, false, false, false, false, false, true, false, false, false, false, false, true, false, false, false, true, true, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { true, true, false, false, false, false, false, false, false, false, true, false, false, false, true, false, true, true, false, false, false, false, true, false, true, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, true, false, false, false, false, false, true, false, false, false, false, false, false, false, true, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, true, false, false, false, true, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, true, true, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false }
        };

        // Упрощенное ружье для меньших полей
        public static bool[,] SimpleGliderGun => new bool[,]
        {
            { false, false, false, false, true, true, false, false, false },
            { false, false, false, false, true, true, false, false, false },
            { false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false },
            { true, true, false, false, false, false, false, true, true },
            { true, true, false, false, false, false, false, true, true }
        };

        // Метузелы (маленькие структуры с долгой эволюцией)
        public static bool[,] RPentomino => new bool[,]
        {
            { false, true, true },
            { true, true, false },
            { false, true, false }
        };

        public static bool[,] Diehard => new bool[,]
        {
            { false, false, false, false, false, false, true, false },
            { true, true, false, false, false, false, false, false },
            { false, true, false, false, false, true, true, true }
        };

        public static bool[,] Acorn => new bool[,]
        {
            { false, true, false, false, false, false, false },
            { false, false, false, true, false, false, false },
            { true, true, false, false, true, true, true }
        };

        /// <summary>
        /// Получить все доступные паттерны с названиями
        /// </summary>
        public static (string name, bool[,] pattern)[] GetAllPatterns()
        {
            return new[]
            {
                // Статические
                ("Block", Block),
                ("Beehive", Beehive),
                ("Boat", Boat),
                ("Loaf", Loaf),
                
                // Осцилляторы
                ("Blinker", Blinker),
                ("Toad", Toad),
                ("Beacon", Beacon),
                ("Pulsar", Pulsar),
                
                // Корабли
                ("Glider", Glider),
                ("LWSS", LightweightSpaceship),
                ("MWSS", MiddleweightSpaceship),
                
                // Ружья
                ("Gosper Gun", GosperGliderGun),
                ("Simple Gun", SimpleGliderGun),
                
                // Метузелы
                ("R-Pentomino", RPentomino),
                ("Diehard", Diehard),
                ("Acorn", Acorn)
            };
        }

        /// <summary>
        /// Получить паттерн по имени
        /// </summary>
        public static bool[,] GetPattern(string name)
        {
            switch (name.ToLower())
            {
                case "block": return Block;
                case "beehive": return Beehive;
                case "boat": return Boat;
                case "loaf": return Loaf;
                case "blinker": return Blinker;
                case "toad": return Toad;
                case "beacon": return Beacon;
                case "pulsar": return Pulsar;
                case "glider": return Glider;
                case "lwss": return LightweightSpaceship;
                case "mwss": return MiddleweightSpaceship;
                case "gosper gun": return GosperGliderGun;
                case "simple gun": return SimpleGliderGun;
                case "r-pentomino": return RPentomino;
                case "diehard": return Diehard;
                case "acorn": return Acorn;
                default: return Block;
            }
        }
    }
}
