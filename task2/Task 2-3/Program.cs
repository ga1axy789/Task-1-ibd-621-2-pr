using System;

namespace Task_2_3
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
            double x1 = ReadDouble("Введите x1 (точка A) = ");
            double y1 = ReadDouble("Введите y1 (точка A) = ");
            double x2 = ReadDouble("Введите x2 (точка B) = ");
            double y2 = ReadDouble("Введите y2 (точка B) = ");
            double x3 = ReadDouble("Введите x3 (точка C) = ");
            double y3 = ReadDouble("Введите y3 (точка C) = ");

            if (AreCollinear(x1, y1, x2, y2, x3, y3))
            {
                Console.WriteLine("Точки A, B и C расположены на одной прямой.");
            }
            else
            {
                double angle = GetAngle(x1, y1, x2, y2, x3, y3);

                Console.WriteLine("Точки A, B и C не лежат на одной прямой.");
                Console.WriteLine($"Угол ABC = {angle} градусов");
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
        /// Проверяет, лежат ли три точки на одной прямой. Площадь треугольника ABC
        /// (модуль векторного произведения AB x AC) для таких точек равна нулю.
        /// Совпадающие точки считаются лежащими на одной прямой.
        /// </summary>
        /// <param name="x1">Абсцисса точки A.</param>
        /// <param name="y1">Ордината точки A.</param>
        /// <param name="x2">Абсцисса точки B.</param>
        /// <param name="y2">Ордината точки B.</param>
        /// <param name="x3">Абсцисса точки C.</param>
        /// <param name="y3">Ордината точки C.</param>
        /// <returns>true, если точки лежат на одной прямой.</returns>
        static bool AreCollinear(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            double cross = (x2 - x1) * (y3 - y1) - (y2 - y1) * (x3 - x1);
            double scale = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1))
                         * Math.Sqrt((x3 - x1) * (x3 - x1) + (y3 - y1) * (y3 - y1));

            return Math.Abs(cross) <= Epsilon * scale;
        }

        /// <summary>
        /// Вычисляет угол ABC (с вершиной в точке B) через скалярное произведение
        /// векторов BA и BC: cos(ABC) = (BA * BC) / (|BA| * |BC|).
        /// Предполагается, что точки не лежат на одной прямой.
        /// </summary>
        /// <param name="x1">Абсцисса точки A.</param>
        /// <param name="y1">Ордината точки A.</param>
        /// <param name="x2">Абсцисса точки B.</param>
        /// <param name="y2">Ордината точки B.</param>
        /// <param name="x3">Абсцисса точки C.</param>
        /// <param name="y3">Ордината точки C.</param>
        /// <returns>Угол ABC в градусах.</returns>
        static double GetAngle(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            double bax = x1 - x2;
            double bay = y1 - y2;
            double bcx = x3 - x2;
            double bcy = y3 - y2;

            double dot = bax * bcx + bay * bcy;
            double lengths = Math.Sqrt(bax * bax + bay * bay) * Math.Sqrt(bcx * bcx + bcy * bcy);

            double cos = Math.Clamp(dot / lengths, -1.0, 1.0);

            return Math.Acos(cos) * 180.0 / Math.PI;
        }
    }
}