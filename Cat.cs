using System;

/// <summary>
/// Кот - сущность, умеющая мяукать.
/// </summary>
internal class Cat : IMeowable
{
    /// <summary>
    /// Имя кота.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Создаёт кота с указанным именем.
    /// </summary>
    /// <param name="name">Имя кота.</param>
    /// <exception cref="Exception">
    /// Если имя пустое.
    /// </exception>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exception(
                "Имя кота не может быть пустым.");
        }
        Name = name;
    }

    /// <summary>
    /// Возвращает текстовое представление кота
    /// вида «кот: Имя».
    /// </summary>
    /// <returns>Строка вида «кот: Имя».</returns>
    public override string ToString()
    {
        return $"кот: {Name}";
    }

    /// <summary>
    /// Заставляет кота мяукнуть один раз.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{Name}: мяу!");
    }

    /// <summary>
    /// Заставляет кота мяукнуть указанное
    /// количество раз.
    /// </summary>
    /// <param name="times">
    /// Количество мяуканий (должно быть больше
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
            sequence += i == 0 ? "мяу" : "-мяу";
        }
        Console.WriteLine($"{Name}: {sequence}!");
    }
}