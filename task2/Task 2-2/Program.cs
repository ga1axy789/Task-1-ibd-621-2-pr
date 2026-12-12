using System;

namespace Task_2_2
{
    internal static class Program
    {
        /// <summary>
        /// Допустимая относительная погрешность при сравнении вещественных чисел.
        /// </summary>
        const double Epsilon = 1e-9;

        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double a = ReadPositive("Введите сторону a = ");
            double b = ReadPositive("Введите сторону b = ");
            double c = ReadPositive("Введите сторону c = ");

            if (!IsTriangle(a, b, c))
            {
                Console.WriteLine("Треугольник с такими сторонами не существует.");
            }
            else if (IsRight(a, b, c))
            {
                Console.WriteLine("Треугольник является прямоугольным.");
            }
            else
            {
                Console.WriteLine("Треугольник не является прямоугольным.");
            }
        }

        /// <summary>
        /// Запрашивает положительное вещественное число, пока оно не будет введено корректно.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Положительное конечное вещественное число.</returns>
        static double ReadPositive(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value) || !double.IsFinite(value))
                {
                    Console.WriteLine("Ошибка: нужно ввести число. Повторите ввод.");
                }
                else if (value <= 0)
                {
                    Console.WriteLine("Ошибка: длина должна быть больше нуля. Повторите ввод.");
                }
                else
                {
                    return value;
                }
            }
        }

        /// <summary>
        /// Проверяет, существует ли треугольник с заданными сторонами
        /// (сумма любых двух сторон должна быть больше третьей).
        /// </summary>
        /// <param name="a">Первая сторона.</param>
        /// <param name="b">Вторая сторона.</param>
        /// <param name="c">Третья сторона.</param>
        /// <returns>true, если треугольник существует.</returns>
        static bool IsTriangle(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }

        /// <summary>
        /// Проверяет по теореме Пифагора, является ли треугольник прямоугольным:
        /// сумма квадратов двух меньших сторон равна квадрату большей.
        /// </summary>
        /// <param name="a">Первая сторона.</param>
        /// <param name="b">Вторая сторона.</param>
        /// <param name="c">Третья сторона.</param>
        /// <returns>true, если треугольник прямоугольный.</returns>
        static bool IsRight(double a, double b, double c)
        {
            double max;
            double first;
            double second;

            if (a >= b && a >= c)
            {
                max = a;
                first = b;
                second = c;
            }
            else if (b >= a && b >= c)
            {
                max = b;
                first = a;
                second = c;
            }
            else
            {
                max = c;
                first = a;
                second = b;
            }

            double difference = Math.Abs(first * first + second * second - max * max);

            return difference <= Epsilon * max * max;
        }
    }
}