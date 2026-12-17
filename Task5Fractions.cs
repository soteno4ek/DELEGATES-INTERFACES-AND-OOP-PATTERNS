using System;

/// <summary>
/// Задание 5. Дроби.
/// </summary>
internal static class Task5Fractions
{
    /// <summary>
    /// Демонстрирует работу с классом
    /// <see cref="Fraction"/>
    /// и его наследником <see cref="CachedFraction"/>.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    public static void Run(Validator v)
    {
        Console.WriteLine(
            "\n=== Задание 5. Дроби ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует работу с дробями в заданном
    /// режиме.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    /// <param name="auto">
    /// true - авто-режим, false - ручной ввод.
    /// </param>
    public static void Run(Validator v, bool auto)
    {
        Console.WriteLine(
            "\n=== Задание 5. Дроби ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 5.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    /// <param name="auto">
    /// true - авто-режим, false - ручной ввод.
    /// </param>
    private static void Execute(
        Validator v, bool auto)
    {
        Fraction f1 = auto
            ? new Fraction(1, 3)
            : ReadFraction(v, "f1");
        Fraction f2 = auto
            ? new Fraction(2, 5)
            : ReadFraction(v, "f2");
        Fraction f3 = auto
            ? new Fraction(3, 4)
            : ReadFraction(v, "f3");

        if (auto)
        {
            Console.WriteLine(
                $"Авто: f1 = {f1}, " +
                $"f2 = {f2}, f3 = {f3}");
        }

        Console.WriteLine(
            $"f1 = {f1}, f2 = {f2}, f3 = {f3}");

        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

        Console.WriteLine($"{f1} * 5 = {f1 * 5}");

        Fraction complex = ((f1 + f2) / f3) - 5;
        Console.WriteLine(
            $"({f1} + {f2}) / {f3} - 5 = {complex}");

        bool equal = f1.Equals(
            new Fraction(
                f1.Numerator, f1.Denominator));
        Console.WriteLine(
            $"f1.Equals(копия): {equal}");

        Fraction clone = (Fraction)f1.Clone();
        Console.WriteLine($"Клон f1: {clone}");

        CachedFraction cached = new CachedFraction(
            f1.Numerator, f1.Denominator);

        double value1 = cached.GetRealValue();
        cached.SetNumerator(f1.Numerator + 1);
        double value2 = cached.GetRealValue();

        Console.WriteLine(
            $"Кэшированная дробь: {cached}, " +
            $"значение1 = {value1:F4}, " +
            $"значение2 = {value2:F4}");
    }

    /// <summary>
    /// Читает дробь с консоли с проверкой, что
    /// знаменатель не равен нулю.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    /// <param name="name">
    /// Имя дроби (для подсказок).
    /// </param>
    /// <returns>Созданная дробь.</returns>
    private static Fraction ReadFraction(
        Validator v, string name)
    {
        int numerator =
            v.ReadInt($"Числитель {name}: ");
        int denominator = 0;

        do
        {
            denominator = v.ReadInt(
                $"Знаменатель {name} (не 0): ");
            if (denominator == 0)
            {
                Console.WriteLine(
                    "Знаменатель не может быть 0.");
            }
        } while (denominator == 0);

        return new Fraction(numerator, denominator);
    }
}