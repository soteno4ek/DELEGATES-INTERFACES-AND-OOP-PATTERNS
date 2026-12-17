using System;

/// <summary>
/// Обыкновенная дробь.
/// </summary>
internal class Fraction : ICloneable, IFractionMutable
{
    private int _numerator;
    private int _denominator;

    /// <summary>
    /// Числитель дроби.
    /// </summary>
    public int Numerator => _numerator;

    /// <summary>
    /// Знаменатель дроби (всегда положительный).
    /// </summary>
    public int Denominator => _denominator;

    /// <summary>
    /// Создаёт дробь с указанным числителем и
    /// знаменателем.
    /// </summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">
    /// Знаменатель, не равный нулю.
    /// </param>
    /// <exception cref="Exception">
    /// Если знаменатель равен нулю.
    /// </exception>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new Exception(
                "Знаменатель не может быть " +
                "равен нулю.");
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        _numerator = numerator;
        _denominator = denominator;
    }

    /// <summary>
    /// Возвращает строковое представление дроби
    /// вида «числитель/знаменатель».
    /// </summary>
    /// <returns>Строка вида «a/b».</returns>
    public override string ToString()
    {
        return $"{_numerator}/{_denominator}";
    }

    /// <summary>
    /// Складывает две дроби.
    /// </summary>
    /// <param name="left">Левая дробь.</param>
    /// <param name="right">Правая дробь.</param>
    /// <returns>
    /// Новая дробь - результат сложения.
    /// </returns>
    /// <exception cref="Exception">
    /// Если хотя бы одна дробь равна null.
    /// </exception>
    public static Fraction operator +(
        Fraction left, Fraction right)
    {
        if (left == null || right == null)
        {
            throw new Exception("Дробь не задана.");
        }

        int num = left._numerator * right._denominator
                + right._numerator * left._denominator;
        int den = left._denominator * right._denominator;
        return new Fraction(num, den);
    }

    /// <summary>
    /// Складывает дробь с целым числом.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">
    /// Если <paramref name="left"/> равен null.
    /// </exception>
    public static Fraction operator +(
        Fraction left, int right)
    {
        if (left == null)
        {
            throw new Exception("Дробь не задана.");
        }
        return new Fraction(
            left._numerator + right * left._denominator,
            left._denominator);
    }

    /// <summary>
    /// Складывает целое число с дробью.
    /// </summary>
    /// <param name="left">Целое число.</param>
    /// <param name="right">Дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator +(
        int left, Fraction right)
    {
        return right + left;
    }

    /// <summary>
    /// Вычитает одну дробь из другой.
    /// </summary>
    /// <param name="left">Уменьшаемая дробь.</param>
    /// <param name="right">Вычитаемая дробь.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">
    /// Если хотя бы одна дробь равна null.
    /// </exception>
    public static Fraction operator -(
        Fraction left, Fraction right)
    {
        if (left == null || right == null)
        {
            throw new Exception("Дробь не задана.");
        }

        int num = left._numerator * right._denominator
                - right._numerator * left._denominator;
        int den = left._denominator * right._denominator;
        return new Fraction(num, den);
    }

    /// <summary>
    /// Вычитает целое число из дроби.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">
    /// Если <paramref name="left"/> равен null.
    /// </exception>
    public static Fraction operator -(
        Fraction left, int right)
    {
        if (left == null)
        {
            throw new Exception("Дробь не задана.");
        }
        return new Fraction(
            left._numerator - right * left._denominator,
            left._denominator);
    }

    /// <summary>
    /// Умножает две дроби.
    /// </summary>
    /// <param name="left">Первая дробь.</param>
    /// <param name="right">Вторая дробь.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">
    /// Если хотя бы одна дробь равна null.
    /// </exception>
    public static Fraction operator *(
        Fraction left, Fraction right)
    {
        if (left == null || right == null)
        {
            throw new Exception("Дробь не задана.");
        }

        return new Fraction(
            left._numerator * right._numerator,
            left._denominator * right._denominator);
    }

    /// <summary>
    /// Умножает дробь на целое число.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">
    /// Если <paramref name="left"/> равен null.
    /// </exception>
    public static Fraction operator *(
        Fraction left, int right)
    {
        if (left == null)
        {
            throw new Exception("Дробь не задана.");
        }
        return new Fraction(
            left._numerator * right,
            left._denominator);
    }

    /// <summary>
    /// Делит одну дробь на другую.
    /// </summary>
    /// <param name="left">Делимое.</param>
    /// <param name="right">Делитель.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">
    /// Если дробь равна null либо числитель
    /// делителя равен нулю.
    /// </exception>
    public static Fraction operator /(
        Fraction left, Fraction right)
    {
        if (left == null || right == null)
        {
            throw new Exception("Дробь не задана.");
        }

        if (right._numerator == 0)
        {
            throw new Exception("Деление на ноль.");
        }

        return new Fraction(
            left._numerator * right._denominator,
            left._denominator * right._numerator);
    }

    /// <summary>
    /// Делит дробь на целое число.
    /// </summary>
    /// <param name="left">Дробь.</param>
    /// <param name="right">Целое число.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">
    /// Если <paramref name="left"/> равен null
    /// либо <paramref name="right"/> равен нулю.
    /// </exception>
    public static Fraction operator /(
        Fraction left, int right)
    {
        if (left == null)
        {
            throw new Exception("Дробь не задана.");
        }

        if (right == 0)
        {
            throw new Exception("Деление на ноль.");
        }

        return new Fraction(
            left._numerator,
            left._denominator * right);
    }

    /// <summary>
    /// Сравнивает две дроби по числителю и
    /// знаменателю.
    /// </summary>
    /// <param name="obj">
    /// Объект для сравнения.
    /// </param>
    /// <returns>
    /// <c>true</c>, если числитель и знаменатель
    /// совпадают.
    /// </returns>
    public override bool Equals(object? obj)
    {
        Fraction? other = obj as Fraction;
        if (other == null)
        {
            return false;
        }

        return _numerator == other._numerator
            && _denominator == other._denominator;
    }

    /// <summary>
    /// Возвращает хеш-код дроби.
    /// </summary>
    /// <returns>Хеш-код.</returns>
    public override int GetHashCode()
    {
        return _numerator.GetHashCode()
            ^ _denominator.GetHashCode();
    }

    /// <summary>
    /// Создаёт копию дроби (новый объект с теми
    /// же полями).
    /// </summary>
    /// <returns>Копия дроби.</returns>
    public object Clone()
    {
        return new Fraction(
            _numerator, _denominator);
    }

    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Значение типа double.</returns>
    public virtual double GetRealValue()
    {
        return (double)_numerator / _denominator;
    }

    /// <summary>
    /// Устанавливает новый числитель.
    /// </summary>
    /// <param name="numerator">
    /// Новый числитель.
    /// </param>
    public virtual void SetNumerator(int numerator)
    {
        _numerator = numerator;
    }

    /// <summary>
    /// Устанавливает новый знаменатель (с
    /// нормализацией знака).
    /// </summary>
    /// <param name="denominator">
    /// Новый знаменатель.
    /// </param>
    /// <exception cref="Exception">
    /// Если знаменатель равен нулю.
    /// </exception>
    public virtual void SetDenominator(int denominator)
    {
        if (denominator == 0)
        {
            throw new Exception(
                "Знаменатель не может быть " +
                "равен нулю.");
        }

        if (denominator < 0)
        {
            _numerator = -_numerator;
            _denominator = -denominator;
        }
        else
        {
            _denominator = denominator;
        }
    }
}