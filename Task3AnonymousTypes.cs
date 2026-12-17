using System;

/// <summary>
/// Книга с названием, автором и годом издания.
/// </summary>
internal class Book
{
    /// <summary>
    /// Название книги.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Автор книги.
    /// </summary>
    public string Author { get; set; }

    /// <summary>
    /// Год издания.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Создаёт новый экземпляр книги.
    /// </summary>
    /// <param name="title">Название книги.</param>
    /// <param name="author">Автор книги.</param>
    /// <param name="year">Год издания.</param>
    /// <exception cref="Exception">
    /// Если название или автор пустые, либо год не положительный.
    /// </exception>
    public Book(string title, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new Exception("Название книги не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new Exception("Автор книги не может быть пустым.");
        }

        if (year <= 0)
        {
            throw new Exception("Год должен быть положительным.");
        }

        Title = title;
        Author = author;
        Year = year;
    }
}

/// <summary>
/// Задание 3. Анонимные типы.
/// </summary>
internal static class Task3AnonymousTypes
{
    /// <summary>
    /// Демонстрирует создание анонимных типов и массива из них.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    public static void Run(Validator v)
    {
        Console.WriteLine("\n=== Задание 3. Анонимные типы ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует создание анонимных типов в заданном режиме.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true - авто-режим, false - ручной ввод.</param>
    public static void Run(Validator v, bool auto)
    {
        Console.WriteLine("\n=== Задание 3. Анонимные типы ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 3.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true - авто-режим, false - ручной ввод.</param>
    private static void Execute(Validator v, bool auto)
{
    string title = auto
        ? "Война и мир"
        : v.ReadNonEmptyString("Название книги: ");
    string author = auto
        ? "Лев Толстой"
        : v.ReadNonEmptyString("Автор книги: ");
    int year = auto
        ? 1869
        : v.ReadPositiveInt("Год издания: ");

    if (auto)
    {
        Console.WriteLine($"Авто: Title = {title}, Author = {author}, Year = {year}");
    }

    Book book = new Book(title, author, year);

    var shortBook = new
    {
        book.Title,
        book.Author
    };

    Console.WriteLine($"Анонимный тип: Title = {shortBook.Title}, Author = {shortBook.Author}");

    Random rnd = new Random();

    var points = new[]
    {
        new { X = rnd.Next(1, 101), Y = rnd.Next(1, 101) },
        new { X = rnd.Next(1, 101), Y = rnd.Next(1, 101) },
        new { X = rnd.Next(1, 101), Y = rnd.Next(1, 101) },
        new { X = rnd.Next(1, 101), Y = rnd.Next(1, 101) },
        new { X = rnd.Next(1, 101), Y = rnd.Next(1, 101) }
    };

    Console.WriteLine("Массив анонимных координат:");

    foreach (var point in points)
    {
        Console.WriteLine($"X = {point.X}, Y = {point.Y}");
    }
}
}
