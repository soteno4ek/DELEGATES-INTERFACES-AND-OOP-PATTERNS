using System;
using System.Collections.Generic;

/// <summary>
/// Расширяющие методы для типа <see cref="string"/>.
/// </summary>
internal static class StringExtensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом.
    /// Используется обход по индексам.
    /// </summary>
    /// <param name="str">Проверяемая строка.</param>
    /// <returns><c>true</c>, если строка является палиндромом; иначе <c>false</c>.</returns>
    /// <exception cref="Exception">Если строка равна null.</exception>
    public static bool IsPalindrome(this string str)
    {
        if (str == null)
        {
            throw new Exception("Строка не может быть null.");
        }

        int left = 0;
        int right = str.Length - 1;

        while (left < right)
        {
            
            char leftChar = str[left];
            char rightChar = str[right];

            if (leftChar == ' ')
            {
                left++;
                continue;
            }
            
            if (rightChar == ' ')
            {
                right--;
                continue;
            }
            
            if (leftChar >= 'А' && leftChar <= 'Я')
            {
                leftChar = (char)(leftChar + 32);
            }

            if (rightChar >= 'А' && rightChar <= 'Я')
            {
                rightChar = (char)(rightChar + 32);
            }
            
            if (leftChar >= 'A' && leftChar <= 'Z')
            {
                leftChar = (char)(leftChar + 32);
            }

            if (rightChar >= 'A' && rightChar <= 'Z')
            {
                rightChar = (char)(rightChar + 32);
            }

            if (leftChar != rightChar)
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}

/// <summary>
/// Расширяющие методы для коллекции <see cref="List{T}"/> целых чисел.
/// </summary>
internal static class ListExtensions
{
    /// <summary>
    /// Возвращает сумму только чётных чисел коллекции.
    /// </summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма чётных элементов.</returns>
    /// <exception cref="Exception">Если список равен null.</exception>
    public static int SumEven(this List<int> numbers)
    {
        if (numbers == null)
        {
            throw new Exception("Список не может быть null.");
        }

        int sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }
        return sum;
    }
}

/// <summary>
/// Задание 2. Расширяющие методы.
/// </summary>
internal static class Task2Extensions
{
    /// <summary>
    /// Демонстрирует работу расширяющих методов.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    public static void Run(Validator v)
    {
        Console.WriteLine("\n=== Задание 2. Расширяющие методы ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует работу расширяющих методов в заданном режиме.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true - авто-режим, false - ручной ввод.</param>
    public static void Run(Validator v, bool auto)
    {
        Console.WriteLine("\n=== Задание 2. Расширяющие методы ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 2.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true - авто-режим, false - ручной ввод.</param>
    private static void Execute(Validator v, bool auto)
    {
        string s = auto
            ? "шалаш"
            : v.ReadNonEmptyString("Введите строку для проверки на палиндром: ");

        List<int> numbers = auto
            ? new List<int> { 1, 2, 3, 2, 1 }
            : ReadNumbers(v);

        if (auto)
        {
            Console.WriteLine($"Авто: строка = \"{s}\", список = [{string.Join(", ", numbers)}]");
        }

        Console.WriteLine($"Палиндром: {s.IsPalindrome()}");
        Console.WriteLine($"Сумма чётных чисел: {numbers.SumEven()}");
    }

    /// <summary>
    /// Читает с консоли список целых чисел.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <returns>Список введённых чисел.</returns>
    private static List<int> ReadNumbers(Validator v)
    {
        int count = v.ReadRangeInt(
            "Введите количество элементов списка (1..100): ", 1, 100);

        List<int> numbers = new List<int>();

        for (int i = 0; i < count; i++)
        {
            numbers.Add(v.ReadInt($"Элемент [{i + 1}]: "));
        }

        return numbers;
    }
}
