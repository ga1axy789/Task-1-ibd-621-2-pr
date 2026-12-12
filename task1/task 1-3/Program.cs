using System;

namespace Task_1_3
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double resistance = GetNumber("Введите сопротивление проволоки R (Ом) = ");
            double current = GetNumber("Введите силу тока I (А) = ");
            double heat = GetNumber("Введите выделившееся количество теплоты Q (Дж) = ");

            double time = GetTime(resistance, current, heat);

            Console.WriteLine($"Время нагревания t = {time} с");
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
        /// Вычисляет время нагревания проволоки
        /// из закона Джоуля — Ленца Q = I^2*R*t, откуда t = Q/(I^2*R).
        /// </summary>
        /// <param name="resistance">Сопротивление проволоки, Ом.</param>
        /// <param name="current">Сила тока, А.</param>
        /// <param name="heat">Выделившееся количество теплоты, Дж.</param>
        /// <returns>Время нагревания, с.</returns>
        static double GetTime(double resistance, double current, double heat)
        {
            return heat / (current * current * resistance);
        }
    }
}