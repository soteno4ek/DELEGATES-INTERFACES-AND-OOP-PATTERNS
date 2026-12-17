using System;

/// <summary>
/// Задание 4. Кот.
/// </summary>
internal static class Task4Cats
{
    /// <summary>
    /// Демонстрирует работу класса
    /// <see cref="Cat"/>,
    /// интерфейса <see cref="IMeowable"/> и
    /// декоратора <see cref="MeowCounterDecorator"/>.
    /// </summary>
    /// <param name="v">
    /// Валидатор для чтения ввода.
    /// </param>
    public static void Run(Validator v)
    {
        Console.WriteLine(
            "\n=== Задание 4. Кот ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует работу с котами в заданном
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
            "\n=== Задание 4. Кот ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 4.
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
        string firstName = auto
            ? "Барсик"
            : v.ReadNonEmptyString(
                "Имя первого кота: ");
        string secondName = auto
            ? "Мурзик"
            : v.ReadNonEmptyString(
                "Имя второго кота: ");
        string testModel = auto
            ? "Test"
            : v.ReadNonEmptyString(
                "Модель тест-кота: ");
        string counterName = auto
            ? "Барсик-счётчик"
            : v.ReadNonEmptyString(
                "Имя кота-счётчика: ");

        if (auto)
        {
            Console.WriteLine("Авто-значения:");
            Console.WriteLine(
                $"  Первый кот: {firstName}");
            Console.WriteLine(
                $"  Второй кот: {secondName}");
            Console.WriteLine(
                $"  Тест: {testModel}");
            Console.WriteLine(
                $"  Кот-счётчик: {counterName}");
        }

        Cat barsik = new Cat(firstName);

        Console.WriteLine(barsik.ToString());
        barsik.Meow();
        barsik.Meow(3);

        Console.WriteLine(
            "\nПроверка IMeowable и MeowsCare:");

        Cat secondCat = new Cat(secondName);
        TestCat testCat = new TestCat(testModel);

        Funs.MeowsCare(barsik, secondCat, testCat);

        Console.WriteLine(
            "\nПодсчёт мяуканий через декоратор:");

        Cat countedCat = new Cat(counterName);
        MeowCounterDecorator counter =
            new MeowCounterDecorator(countedCat);

        Funs.MeowsCare(counter);

        Console.WriteLine(
            $"Кот мяукал {counter.MeowCount} раз.");
    }
}