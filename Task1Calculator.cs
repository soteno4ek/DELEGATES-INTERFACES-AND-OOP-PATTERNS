using System;

/// <summary>
/// Задание 1. Калькулятор на делегатах.
/// </summary>
internal static class Task1Calculator
{
    /// <summary>
    /// Складывает два целых числа.
    /// </summary>
    /// <param name="x">Первое слагаемое.</param>
    /// <param name="y">Второе слагаемое.</param>
    /// <returns>Сумма чисел.</returns>
    public static int Add(int x, int y)
    {
        return x + y;
    }

    /// <summary>
    /// Вычитает одно целое число из другого.
    /// </summary>
    /// <param name="x">Уменьшаемое.</param>
    /// <param name="y">Вычитаемое.</param>
    /// <returns>Разность чисел.</returns>
    public static int Subtract(int x, int y)
    {
        return x - y;
    }

    /// <summary>
    /// Умножает два целых числа.
    /// </summary>
    /// <param name="x">Первый множитель.</param>
    /// <param name="y">Второй множитель.</param>
    /// <returns>Произведение чисел.</returns>
    public static int Multiply(int x, int y)
    {
        return x * y;
    }

    /// <summary>
    /// Вычисляет результат, используя переданный
    /// делегат операции.
    /// </summary>
    /// <param name="a">Первый аргумент.</param>
    /// <param name="b">Второй аргумент.</param>
    /// <param name="op">
    /// Делегат математической операции.
    /// </param>
    /// <returns>Результат вызова делегата.</returns>
    /// <exception cref="Exception">
    /// Если <paramref name="op"/> равен null.
    /// </exception>
    public static int Calculate(
        int a, int b, MathOperation op)
    {
        if (op == null)
        {
            throw new Exception("Делегат не задан.");
        }
        return op(a, b);
    }

    /// <summary>
    /// Демонстрирует работу делегатов в рамках
    /// задания 1.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    public static void Run(Validator v)
    {
        Console.WriteLine(
            "\n=== Задание 1. Калькулятор ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует работу делегатов в заданном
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
            "\n=== Задание 1. Калькулятор ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 1.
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
        int a = auto
            ? 5
            : v.ReadInt(
                "Введите первое целое число (a): ");
        int b = auto
            ? 6
            : v.ReadInt(
                "Введите второе целое число (b): ");

        if (auto)
        {
            Console.WriteLine(
                $"Авто: a = {a}, b = {b}");
        }

        MathOperation addOp = Add;
        MathOperation subOp = Subtract;
        MathOperation mulOp = Multiply;

        Console.WriteLine(
            $"Прямой вызов: a + b = {addOp(a, b)}");
        Console.WriteLine(
            $"Прямой вызов: a - b = {subOp(a, b)}");
        Console.WriteLine(
            $"Прямой вызов: a * b = {mulOp(a, b)}");

        Console.WriteLine("Через Calculate:");
        Console.WriteLine(
            $"{a} + {b} = {Calculate(a, b, Add)}");
        Console.WriteLine(
            $"{a} - {b} = " +
            $"{Calculate(a, b, Subtract)}");
        Console.WriteLine(
            $"{a} * {b} = " +
            $"{Calculate(a, b, Multiply)}");
    }
}