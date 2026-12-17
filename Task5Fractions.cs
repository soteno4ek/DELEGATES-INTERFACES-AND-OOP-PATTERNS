using System;

/// <summary>
/// Интерфейс для работы с вещественным значением и изменения состояния дроби.
/// </summary>
internal interface IFractionMutable
{
    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Значение типа <see cref="double"/>.</returns>
    double GetRealValue();

    /// <summary>
    /// Устанавливает новый числитель.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    void SetNumerator(int numerator);

    /// <summary>
    /// Устанавливает новый знаменатель.
    /// </summary>
    /// <param name="denominator">Новый знаменатель (не может быть равен нулю).</param>
    void SetDenominator(int denominator);
}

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
    /// Создаёт дробь с указанным числителем и знаменателем.
    /// </summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель, не равный нулю.</param>
    /// <exception cref="Exception">Если знаменатель равен нулю.</exception>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new Exception("Знаменатель не может быть равен нулю.");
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
    /// Возвращает строковое представление дроби вида «числитель/знаменатель».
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
    /// <returns>Новая дробь - результат сложения.</returns>
    /// <exception cref="Exception">Если хотя бы одна дробь равна null.</exception>
    public static Fraction operator +(Fraction left, Fraction right)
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
    /// <exception cref="Exception">Если <paramref name="left"/> равен null.</exception>
    public static Fraction operator +(Fraction left, int right)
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
    public static Fraction operator +(int left, Fraction right)
    {
        return right + left;
    }

    /// <summary>
    /// Вычитает одну дробь из другой.
    /// </summary>
    /// <param name="left">Уменьшаемая дробь.</param>
    /// <param name="right">Вычитаемая дробь.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="Exception">Если хотя бы одна дробь равна null.</exception>
    public static Fraction operator -(Fraction left, Fraction right)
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
    /// <exception cref="Exception">Если <paramref name="left"/> равен null.</exception>
    public static Fraction operator -(Fraction left, int right)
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
    /// <exception cref="Exception">Если хотя бы одна дробь равна null.</exception>
    public static Fraction operator *(Fraction left, Fraction right)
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
    /// <exception cref="Exception">Если <paramref name="left"/> равен null.</exception>
    public static Fraction operator *(Fraction left, int right)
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
    /// Если дробь равна null либо числитель делителя равен нулю.
    /// </exception>
    public static Fraction operator /(Fraction left, Fraction right)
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
    /// Если <paramref name="left"/> равен null либо <paramref name="right"/> равен нулю.
    /// </exception>
    public static Fraction operator /(Fraction left, int right)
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
    /// Сравнивает две дроби по числителю и знаменателю.
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns><c>true</c>, если числитель и знаменатель совпадают.</returns>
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
        return _numerator.GetHashCode() ^ _denominator.GetHashCode();
    }

    /// <summary>
    /// Создаёт копию дроби (новый объект с теми же полями).
    /// </summary>
    /// <returns>Копия дроби.</returns>
    public object Clone()
    {
        return new Fraction(_numerator, _denominator);
    }

    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Значение типа <see cref="double"/>.</returns>
    public virtual double GetRealValue()
    {
        return (double)_numerator / _denominator;
    }

    /// <summary>
    /// Устанавливает новый числитель.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public virtual void SetNumerator(int numerator)
    {
        _numerator = numerator;
    }

    /// <summary>
    /// Устанавливает новый знаменатель (с нормализацией знака).
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    /// <exception cref="Exception">Если знаменатель равен нулю.</exception>
    public virtual void SetDenominator(int denominator)
    {
        if (denominator == 0)
        {
            throw new Exception("Знаменатель не может быть равен нулю.");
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

/// <summary>
/// Версия дроби, кэширующая вычисление вещественного значения.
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
    public CachedFraction(int numerator, int denominator)
        : base(numerator, denominator)
    {
        _isCacheValid = false;
    }

    /// <summary>
    /// Возвращает вещественное значение дроби с использованием кэша.
    /// </summary>
    /// <returns>Вещественное значение дроби.</returns>
    public override double GetRealValue()
    {
        if (!_isCacheValid)
        {
            _cachedValue = (double)Numerator / Denominator;
            _isCacheValid = true;
        }
        return _cachedValue;
    }

    /// <summary>
    /// Устанавливает числитель и сбрасывает кэш.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public override void SetNumerator(int numerator)
    {
        base.SetNumerator(numerator);
        _isCacheValid = false;
    }

    /// <summary>
    /// Устанавливает знаменатель и сбрасывает кэш.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    public override void SetDenominator(int denominator)
    {
        base.SetDenominator(denominator);
        _isCacheValid = false;
    }
}

/// <summary>
/// Задание 5. Дроби.
/// </summary>
internal static class Task5Fractions
{
    /// <summary>
    /// Демонстрирует работу с классом <see cref="Fraction"/>
    /// и его наследником <see cref="CachedFraction"/>.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    public static void Run(Validator v)
    {
        Console.WriteLine("\n=== Задание 5. Дроби ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует работу с дробями в заданном режиме.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true - авто-режим, false - ручной ввод.</param>
    public static void Run(Validator v, bool auto)
    {
        Console.WriteLine("\n=== Задание 5. Дроби ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 5.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true - авто-режим, false - ручной ввод.</param>
    private static void Execute(Validator v, bool auto)
    {
        Fraction f1 = auto ? new Fraction(1, 3) : ReadFraction(v, "f1");
        Fraction f2 = auto ? new Fraction(2, 5) : ReadFraction(v, "f2");
        Fraction f3 = auto ? new Fraction(3, 4) : ReadFraction(v, "f3");

        if (auto)
        {
            Console.WriteLine($"Авто: f1 = {f1}, f2 = {f2}, f3 = {f3}");
        }

        Console.WriteLine($"f1 = {f1}, f2 = {f2}, f3 = {f3}");

        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

        Console.WriteLine($"{f1} * 5 = {f1 * 5}");

        Fraction complex = ((f1 + f2) / f3) - 5;
        Console.WriteLine($"({f1} + {f2}) / {f3} - 5 = {complex}");

        bool equal = f1.Equals(new Fraction(f1.Numerator, f1.Denominator));
        Console.WriteLine($"f1.Equals(копия): {equal}");

        Fraction clone = (Fraction)f1.Clone();
        Console.WriteLine($"Клон f1: {clone}");

        CachedFraction cached = new CachedFraction(f1.Numerator, f1.Denominator);

        double value1 = cached.GetRealValue();
        cached.SetNumerator(f1.Numerator + 1);
        double value2 = cached.GetRealValue();

        Console.WriteLine(
            $"Кэшированная дробь: {cached}, " +
            $"значение1 = {value1:F4}, значение2 = {value2:F4}");
    }

    /// <summary>
    /// Читает дробь с консоли с проверкой, что знаменатель не равен нулю.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="name">Имя дроби (для подсказок).</param>
    /// <returns>Созданная дробь.</returns>
    private static Fraction ReadFraction(Validator v, string name)
    {
        int numerator = v.ReadInt($"Числитель {name}: ");
        int denominator = 0;

        do
        {
            denominator = v.ReadInt($"Знаменатель {name} (не 0): ");
            if (denominator == 0)
            {
                Console.WriteLine("Знаменатель не может быть 0.");
            }
        } while (denominator == 0);

        return new Fraction(numerator, denominator);
    }
}
