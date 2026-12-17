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
    /// Если название или автор пустые, либо
    /// год не положительный.
    /// </exception>
    public Book(string title, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new Exception(
                "Название книги не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new Exception(
                "Автор книги не может быть пустым.");
        }

        if (year <= 0)
        {
            throw new Exception(
                "Год должен быть положительным.");
        }

        Title = title;
        Author = author;
        Year = year;
    }
}