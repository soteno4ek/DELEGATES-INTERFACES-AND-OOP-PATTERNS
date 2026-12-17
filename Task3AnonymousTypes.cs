using System;

/// <summary>
/// Задание 3. Анонимные типы.
/// </summary>
internal static class Task3AnonymousTypes
{
    /// <summary>
    /// Демонстрирует создание анонимных типов и
    /// массива из них.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    public static void Run(Validator v)
    {
        Console.WriteLine(
            "\n=== Задание 3. Анонимные типы ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует создание анонимных типов в
    /// заданном режиме.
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
            "\n=== Задание 3. Анонимные типы ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 3.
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
        string title = auto
            ? "Война и мир"
            : v.ReadNonEmptyString(
                "Название книги: ");
        string author = auto
            ? "Лев Толстой"
            : v.ReadNonEmptyString(
                "Автор книги: ");
        int year = auto
            ? 1869
            : v.ReadPositiveInt(
                "Год издания: ");

        if (auto)
        {
            Console.WriteLine(
                $"Авто: Title = {title}, " +
                $"Author = {author}, Year = {year}");
        }

        Book book = new Book(title, author, year);

        var shortBook = new
        {
            book.Title,
            book.Author
        };

        Console.WriteLine(
            $"Анонимный тип: " +
            $"Title = {shortBook.Title}, " +
            $"Author = {shortBook.Author}");

        Random rnd = new Random();

        var points = new[]
        {
            new { X = rnd.Next(1, 101),
                  Y = rnd.Next(1, 101) },
            new { X = rnd.Next(1, 101),
                  Y = rnd.Next(1, 101) },
            new { X = rnd.Next(1, 101),
                  Y = rnd.Next(1, 101) },
            new { X = rnd.Next(1, 101),
                  Y = rnd.Next(1, 101) },
            new { X = rnd.Next(1, 101),
                  Y = rnd.Next(1, 101) }
        };

        Console.WriteLine(
            "Массив анонимных координат:");

        foreach (var point in points)
        {
            Console.WriteLine(
                $"X = {point.X}, Y = {point.Y}");
        }
    }
}