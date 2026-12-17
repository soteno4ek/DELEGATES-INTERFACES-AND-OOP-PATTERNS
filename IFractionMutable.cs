/// <summary>
/// Интерфейс для работы с вещественным
/// значением и изменения состояния дроби.
/// </summary>
internal interface IFractionMutable
{
    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Значение типа double.</returns>
    double GetRealValue();

    /// <summary>
    /// Устанавливает новый числитель.
    /// </summary>
    /// <param name="numerator">
    /// Новый числитель.
    /// </param>
    void SetNumerator(int numerator);

    /// <summary>
    /// Устанавливает новый знаменатель.
    /// </summary>
    /// <param name="denominator">
    /// Новый знаменатель (не может быть равен
    /// нулю).
    /// </param>
    void SetDenominator(int denominator);
}