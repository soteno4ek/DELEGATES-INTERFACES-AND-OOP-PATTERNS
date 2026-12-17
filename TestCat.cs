using System;

/// <summary>
/// Произвольный мяукающий класс - тест-кот.
/// </summary>
internal class TestCat : IMeowable
{
    /// <summary>
    /// Модель тест-кота.
    /// </summary>
    public string Model { get; }

    /// <summary>
    /// Создаёт тест-кота указанной модели.
    /// </summary>
    /// <param name="model">Название модели.</param>
    public TestCat(string model)
    {
        Model = string.IsNullOrWhiteSpace(model)
            ? "Unknown"
            : model;
    }

    /// <summary>
    /// Издаёт одно механическое мяуканье.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine(
            $"Тест {Model}: тест-мяу!");
    }

    /// <summary>
    /// Издаёт механическое мяуканье указанное
    /// количество раз.
    /// </summary>
    /// <param name="times">
    /// Количество повторений (должно быть больше
    /// нуля).
    /// </param>
    /// <exception cref="Exception">
    /// Если <paramref name="times"/> меньше 1.
    /// </exception>
    public void Meow(int times)
    {
        if (times < 1)
        {
            throw new Exception(
                "Количество мяуканий должно быть " +
                "больше 0.");
        }

        string sequence = "";
        for (int i = 0; i < times; i++)
        {
            sequence += i == 0
                ? "тест-мяу"
                : "-тест-мяу";
        }
        Console.WriteLine(
            $"Тест {Model}: {sequence}!");
    }
}