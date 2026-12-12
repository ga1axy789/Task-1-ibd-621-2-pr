using System;

namespace Task_1_2
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double a = GetNumber("Введите длину стороны a = ");
            double b = GetNumber("Введите длину стороны b = ");

            double perimeter = GetPerimeter(a, b);
            double area = GetArea(a, b);
            double diagonal = GetDiagonal(a, b);

            Console.WriteLine($"Периметр = {perimeter}");
            Console.WriteLine($"Площадь = {area}");
            Console.WriteLine($"Длина диагонали = {diagonal}");
        }

        /// <summary>
        /// Получает число.
        /// </summary>
        /// <param name="message">Сообщение пользователю.</param>
        /// <returns>Число, введенное с клавиатуры.</returns>
        static double GetNumber(string message = "")
        {
            Console.Write(message);
            string input = Console.ReadLine();

            return double.Parse(input);
        }

        /// <summary>
        /// Вычисляет периметр прямоугольника P = 2*(a + b).
        /// </summary>
        /// <param name="a">Первая сторона.</param>
        /// <param name="b">Вторая сторона.</param>
        /// <returns>Периметр.</returns>
        static double GetPerimeter(double a, double b)
        {
            return 2 * (a + b);
        }

        /// <summary>
        /// Вычисляет площадь прямоугольника S = a*b.
        /// </summary>
        /// <param name="a">Первая сторона.</param>
        /// <param name="b">Вторая сторона.</param>
        /// <returns>Площадь.</returns>
        static double GetArea(double a, double b)
        {
            return a * b;
        }

        /// <summary>
        /// Вычисляет длину диагонали прямоугольника d = sqrt(a^2 + b^2).
        /// </summary>
        /// <param name="a">Первая сторона.</param>
        /// <param name="b">Вторая сторона.</param>
        /// <returns>Длина диагонали.</returns>
        static double GetDiagonal(double a, double b)
        {
            return Math.Sqrt(a * a + b * b);
        }
    }
}