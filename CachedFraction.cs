/// <summary>
/// Версия дроби, кэширующая вычисление
/// вещественного значения.
/// </summary>
internal class CachedFraction : Fraction
{
    private double _cachedValue;
    private bool _isCacheValid;

    /// <summary>
    /// Создаёт кэшируемую дробь.
    /// </summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель.</param>
    public CachedFraction(
        int numerator, int denominator)
        : base(numerator, denominator)
    {
        _isCacheValid = false;
    }

    /// <summary>
    /// Возвращает вещественное значение дроби с
    /// использованием кэша.
    /// </summary>
    /// <returns>
    /// Вещественное значение дроби.
    /// </returns>
    public override double GetRealValue()
    {
        if (!_isCacheValid)
        {
            _cachedValue =
                (double)Numerator / Denominator;
            _isCacheValid = true;
        }
        return _cachedValue;
    }

    /// <summary>
    /// Устанавливает числитель и сбрасывает кэш.
    /// </summary>
    /// <param name="numerator">
    /// Новый числитель.
    /// </param>
    public override void SetNumerator(int numerator)
    {
        base.SetNumerator(numerator);
        _isCacheValid = false;
    }

    /// <summary>
    /// Устанавливает знаменатель и сбрасывает кэш.
    /// </summary>
    /// <param name="denominator">
    /// Новый знаменатель.
    /// </param>
    public override void SetDenominator(int denominator)
    {
        base.SetDenominator(denominator);
        _isCacheValid = false;
    }
}