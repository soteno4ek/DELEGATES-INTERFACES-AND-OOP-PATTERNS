using System;
using System.Collections.Generic;

/// <summary>
/// Задание 2. Расширяющие методы.
/// </summary>
internal static class Task2Extensions
{
    /// <summary>
    /// Демонстрирует работу расширяющих методов.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    public static void Run(Validator v)
    {
        Console.WriteLine(
            "\n=== Задание 2. Расширяющие методы ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует работу расширяющих методов
    /// в заданном режиме.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    /// <param name="auto">
    /// true - авто-режим, false - ручной ввод.
    /// </param>
    public static void Run(Validator v, bool auto)
    {
        Console.WriteLine(
            "\n=== Задание 2. Расширяющие методы ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 2.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    /// <param name="auto">
    /// true - авто-режим, false - ручной ввод.
    /// </param>
    private static void Execute(
        Validator v, bool auto)
    {
        string s = auto
            ? "шалаш"
            : v.ReadNonEmptyString(
                "Введите строку для проверки " +
                "на палиндром: ");

        List<int> numbers = auto
            ? new List<int> { 1, 2, 3, 2, 1 }
            : ReadNumbers(v);

        if (auto)
        {
            Console.WriteLine(
                $"Авто: строка = \"{s}\", " +
                $"список = " +
                $"[{string.Join(", ", numbers)}]");
        }

        Console.WriteLine(
            $"Палиндром: {s.IsPalindrome()}");
        Console.WriteLine(
            $"Сумма чётных чисел: " +
            $"{numbers.SumEven()}");
    }

    /// <summary>
    /// Читает с консоли список целых чисел.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    /// <returns>Список введённых чисел.</returns>
    private static List<int> ReadNumbers(Validator v)
    {
        int count = v.ReadRangeInt(
            "Введите количество элементов " +
            "списка (1..100): ", 1, 100);

        List<int> numbers = new List<int>();

        for (int i = 0; i < count; i++)
        {
            numbers.Add(
                v.ReadInt($"Элемент [{i + 1}]: "));
        }

        return numbers;
    }
}