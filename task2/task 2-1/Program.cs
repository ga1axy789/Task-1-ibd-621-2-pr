using System;

namespace Task_2_1
{
    /// <summary>
    /// Фигура, для которой выполняется расчёт.
    /// </summary>
    internal enum ShapeType
    {
        /// <summary>Равносторонний треугольник.</summary>
        Triangle = 1,

        /// <summary>Правильный шестиугольник.</summary>
        Hexagon = 2
    }

    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            ShapeType shape = ReadShape();

            double side = ReadPositive("Введите сторону a = ");

            switch (shape)
            {
                case ShapeType.Triangle:
                    {
                        double area = GetTriangleArea(side);
                        double height = GetTriangleHeight(side);
                        double inRadius = GetTriangleInRadius(side);
                        double circumRadius = GetTriangleCircumRadius(side);

                        Console.WriteLine($"Площадь треугольника = {area}");
                        Console.WriteLine($"Высота = {height}");
                        Console.WriteLine($"Радиус вписанной окружности = {inRadius}");
                        Console.WriteLine($"Радиус описанной окружности = {circumRadius}");
                        break;
                    }
                case ShapeType.Hexagon:
                    {
                        double area = GetHexagonArea(side);
                        double height = GetHexagonHeight(side);
                        double inRadius = GetHexagonInRadius(side);
                        double circumRadius = GetHexagonCircumRadius(side);

                        Console.WriteLine($"Площадь шестиугольника = {area}");
                        Console.WriteLine($"Высота (расстояние между противоположными сторонами) = {height}");
                        Console.WriteLine($"Радиус вписанной окружности = {inRadius}");
                        Console.WriteLine($"Радиус описанной окружности = {circumRadius}");
                        break;
                    }
            }
        }

        /// <summary>
        /// Запрашивает вещественное число, пока оно не будет введено корректно.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Корректное конечное вещественное число.</returns>
        static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out double value) && double.IsFinite(value))
                {
                    return value;
                }

                Console.WriteLine("Ошибка: нужно ввести число. Повторите ввод.");
            }
        }

        /// <summary>
        /// Запрашивает положительное вещественное число (длину), пока оно не будет введено корректно.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Положительное вещественное число.</returns>
        static double ReadPositive(string message)
        {
            while (true)
            {
                double value = ReadDouble(message);

                if (value > 0)
                {
                    return value;
                }

                Console.WriteLine("Ошибка: длина должна быть больше нуля. Повторите ввод.");
            }
        }

        /// <summary>
        /// Предлагает выбрать фигуру и возвращает выбор пользователя.
        /// </summary>
        /// <returns>Выбранная фигура.</returns>
        static ShapeType ReadShape()
        {
            while (true)
            {
                Console.WriteLine("Выберите фигуру:");
                Console.WriteLine("1 - равносторонний треугольник");
                Console.WriteLine("2 - правильный шестиугольник");

                double choice = ReadDouble("Ваш выбор = ");

                if (choice == 1 || choice == 2)
                {
                    return (ShapeType)(int)choice;
                }

                Console.WriteLine("Ошибка: такого пункта нет.");
            }
        }

        /// <summary>
        /// Вычисляет площадь равностороннего треугольника S = a^2*sqrt(3)/4.
        /// </summary>
        /// <param name="side">Сторона треугольника.</param>
        /// <returns>Площадь.</returns>
        static double GetTriangleArea(double side)
        {
            return side * side * Math.Sqrt(3) / 4;
        }

        /// <summary>
        /// Вычисляет высоту равностороннего треугольника h = a*sqrt(3)/2.
        /// </summary>
        /// <param name="side">Сторона треугольника.</param>
        /// <returns>Высота.</returns>
        static double GetTriangleHeight(double side)
        {
            return side * Math.Sqrt(3) / 2;
        }

        /// <summary>
        /// Вычисляет радиус вписанной окружности равностороннего треугольника r = a*sqrt(3)/6.
        /// </summary>
        /// <param name="side">Сторона треугольника.</param>
        /// <returns>Радиус вписанной окружности.</returns>
        static double GetTriangleInRadius(double side)
        {
            return side * Math.Sqrt(3) / 6;
        }

        /// <summary>
        /// Вычисляет радиус описанной окружности равностороннего треугольника R = a*sqrt(3)/3.
        /// </summary>
        /// <param name="side">Сторона треугольника.</param>
        /// <returns>Радиус описанной окружности.</returns>
        static double GetTriangleCircumRadius(double side)
        {
            return side * Math.Sqrt(3) / 3;
        }

        /// <summary>
        /// Вычисляет площадь правильного шестиугольника S = 3*sqrt(3)*a^2/2.
        /// </summary>
        /// <param name="side">Сторона шестиугольника.</param>
        /// <returns>Площадь.</returns>
        static double GetHexagonArea(double side)
        {
            return 3 * Math.Sqrt(3) * side * side / 2;
        }

        /// <summary>
        /// Вычисляет высоту правильного шестиугольника
        /// (расстояние между противоположными сторонами) h = a*sqrt(3).
        /// </summary>
        /// <param name="side">Сторона шестиугольника.</param>
        /// <returns>Высота.</returns>
        static double GetHexagonHeight(double side)
        {
            return side * Math.Sqrt(3);
        }

        /// <summary>
        /// Вычисляет радиус вписанной окружности правильного шестиугольника r = a*sqrt(3)/2.
        /// </summary>
        /// <param name="side">Сторона шестиугольника.</param>
        /// <returns>Радиус вписанной окружности.</returns>
        static double GetHexagonInRadius(double side)
        {
            return side * Math.Sqrt(3) / 2;
        }

        /// <summary>
        /// Вычисляет радиус описанной окружности правильного шестиугольника R = a.
        /// </summary>
        /// <param name="side">Сторона шестиугольника.</param>
        /// <returns>Радиус описанной окружности.</returns>
        static double GetHexagonCircumRadius(double side)
        {
            return side;
        }
    }
}