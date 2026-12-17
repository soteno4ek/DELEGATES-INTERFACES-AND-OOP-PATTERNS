using System;

/// <summary>
/// Класс для чтения и проверки данных с консоли.
/// </summary>
internal class Validator
{
    /// <summary>
    /// Читает неотрицательное десятичное число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённое неотрицательное число.</returns>
    public decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        decimal result = 0m;

        while (!decimal.TryParse(input, out result) || result < 0)
        {
            Console.WriteLine("Число >= 0");
            Console.WriteLine();
            Console.Write(prompt);
            input = Console.ReadLine();
        }
        return result;
    }

    /// <summary>
    /// Читает целое число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённое целое число.</returns>
    public int ReadInt(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        int result = 0;

        while (!int.TryParse(input, out result))
        {
            Console.WriteLine("Только цифры");
            Console.WriteLine();
            Console.Write(prompt);
            input = Console.ReadLine();
        }
        return result;
    }

    /// <summary>
    /// Читает положительное целое число (больше нуля).
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённое положительное число.</returns>
    public int ReadPositiveInt(string prompt)
    {
        int result = 0;
        do
        {
            result = ReadInt(prompt);
            if (result <= 0)
            {
                Console.WriteLine("Число > 0");
            }
        } while (result <= 0);
        return result;
    }

    /// <summary>
    /// Читает целое число в заданном диапазоне.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="min">Минимально допустимое значение.</param>
    /// <param name="max">Максимально допустимое значение.</param>
    /// <returns>Число из диапазона [min; max].</returns>
    public int ReadRangeInt(string prompt, int min, int max)
    {
        int result = 0;
        do
        {
            result = ReadInt(prompt);
            if (result < min || result > max)
            {
                Console.WriteLine($"Ошибка: от {min} до {max}");
            }
        } while (result < min || result > max);
        return result;
    }

    /// <summary>
    /// Читает непустую строку.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённая строка, не состоящая из пробелов.</returns>
    public string ReadNonEmptyString(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Строка не может быть пустой");
            Console.Write(prompt);
            input = Console.ReadLine();
        }
        return input!;
    }

    /// <summary>
    /// Спрашивает у пользователя режим работы: авто (демо-значения) или ручной ввод.
    /// </summary>
    /// <returns><c>true</c> — авто-режим, <c>false</c> — ручной ввод.</returns>
    public bool ReadAutoMode()
    {
        Console.WriteLine("Режим работы:");
        Console.WriteLine("  1. Авто");
        Console.WriteLine("  2. Вручную");
        int choice = ReadRangeInt("Выбор: ", 1, 2);
        return choice == 1;
    }
}