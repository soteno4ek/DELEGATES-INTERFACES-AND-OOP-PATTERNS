/// <summary>
/// Интерфейс объекта, умеющего мяукать.
/// </summary>
internal interface IMeowable
{
    /// <summary>
    /// Издаёт одно мяуканье.
    /// </summary>
    void Meow();

    /// <summary>
    /// Издаёт мяуканье указанное количество раз.
    /// </summary>
    /// <param name="times">
    /// Количество повторений (должно быть больше
    /// нуля).
    /// </param>
    void Meow(int times);
}