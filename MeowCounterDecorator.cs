using System;

/// <summary>
/// Декоратор, подсчитывающий суммарное
/// количество мяуканий обёрнутого объекта.
/// </summary>
internal class MeowCounterDecorator : IMeowable
{
    private readonly IMeowable _inner;

    /// <summary>
    /// Общее количество мяуканий, произведённых
    /// через декоратор.
    /// </summary>
    public int MeowCount { get; private set; }

    /// <summary>
    /// Создаёт декоратор вокруг другого
    /// мяукающего объекта.
    /// </summary>
    /// <param name="inner">
    /// Обёртываемый мяукающий объект.
    /// </param>
    /// <exception cref="Exception">
    /// Если <paramref name="inner"/> равен null.
    /// </exception>
    public MeowCounterDecorator(IMeowable inner)
    {
        if (inner == null)
        {
            throw new Exception("Объект не задан.");
        }
        _inner = inner;
    }

    /// <summary>
    /// Передаёт одно мяуканье внутреннему
    /// объекту и увеличивает счётчик.
    /// </summary>
    public void Meow()
    {
        MeowCount++;
        _inner.Meow();
    }

    /// <summary>
    /// Передаёт указанное количество мяуканий
    /// внутреннему объекту и увеличивает счётчик.
    /// </summary>
    /// <param name="times">
    /// Количество мяуканий.
    /// </param>
    public void Meow(int times)
    {
        MeowCount += times;
        _inner.Meow(times);
    }
}