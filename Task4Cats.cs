using System;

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
    /// <param name="times">Количество повторений (должно быть больше нуля).</param>
    void Meow(int times);
}

/// <summary>
/// Кот — сущность, умеющая мяукать.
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
    /// <exception cref="Exception">Если имя пустое.</exception>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exception("Имя кота не может быть пустым.");
        }
        Name = name;
    }

    /// <summary>
    /// Возвращает текстовое представление кота вида «кот: Имя».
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
    /// Заставляет кота мяукнуть указанное количество раз.
    /// </summary>
    /// <param name="times">Количество мяуканий (должно быть больше нуля).</param>
    /// <exception cref="Exception">Если <paramref name="times"/> меньше 1.</exception>
    public void Meow(int times)
    {
        if (times < 1)
        {
            throw new Exception("Количество мяуканий должно быть больше 0.");
        }

        string sequence = "";
        for (int i = 0; i < times; i++)
        {
            sequence += i == 0 ? "мяу" : "-мяу";
        }
        Console.WriteLine($"{Name}: {sequence}!");
    }
}

/// <summary>
/// Произвольный мяукающий класс — робот-кот.
/// </summary>
internal class RobotCat : IMeowable
{
    /// <summary>
    /// Модель робота-кота.
    /// </summary>
    public string Model { get; }

    /// <summary>
    /// Создаёт робота-кота указанной модели.
    /// </summary>
    /// <param name="model">Название модели.</param>
    public RobotCat(string model)
    {
        Model = string.IsNullOrWhiteSpace(model) ? "Unknown" : model;
    }

    /// <summary>
    /// Издаёт одно механическое мяуканье.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"Робот {Model}: бип-мяу!");
    }

    /// <summary>
    /// Издаёт механическое мяуканье указанное количество раз.
    /// </summary>
    /// <param name="times">Количество повторений (должно быть больше нуля).</param>
    /// <exception cref="Exception">Если <paramref name="times"/> меньше 1.</exception>
    public void Meow(int times)
    {
        if (times < 1)
        {
            throw new Exception("Количество мяуканий должно быть больше 0.");
        }

        string sequence = "";
        for (int i = 0; i < times; i++)
        {
            sequence += i == 0 ? "бип-мяу" : "-бип-мяу";
        }
        Console.WriteLine($"Робот {Model}: {sequence}!");
    }
}

/// <summary>
/// Декоратор, подсчитывающий суммарное количество мяуканий обёрнутого объекта.
/// </summary>
internal class MeowCounterDecorator : IMeowable
{
    private readonly IMeowable _inner;

    /// <summary>
    /// Общее количество мяуканий, произведённых через декоратор.
    /// </summary>
    public int MeowCount { get; private set; }

    /// <summary>
    /// Создаёт декоратор вокруг другого мяукающего объекта.
    /// </summary>
    /// <param name="inner">Обёртываемый мяукающий объект.</param>
    /// <exception cref="Exception">Если <paramref name="inner"/> равен null.</exception>
    public MeowCounterDecorator(IMeowable inner)
    {
        if (inner == null)
        {
            throw new Exception("Объект не задан.");
        }
        _inner = inner;
    }

    /// <summary>
    /// Передаёт одно мяуканье внутреннему объекту и увеличивает счётчик.
    /// </summary>
    public void Meow()
    {
        MeowCount++;
        _inner.Meow();
    }

    /// <summary>
    /// Передаёт указанное количество мяуканий внутреннему объекту и увеличивает счётчик.
    /// </summary>
    /// <param name="times">Количество мяуканий.</param>
    public void Meow(int times)
    {
        MeowCount += times;
        _inner.Meow(times);
    }
}

/// <summary>
/// Вспомогательные методы для работы с мяукающими объектами.
/// </summary>
internal static class Funs
{
    /// <summary>
    /// Заставляет каждый переданный объект мяукнуть 5 раз.
    /// </summary>
    /// <param name="meowables">Набор мяукающих объектов.</param>
    /// <exception cref="Exception">Если массив равен null.</exception>
    public static void MeowsCare(params IMeowable[] meowables)
    {
        if (meowables == null)
        {
            throw new Exception("Набор объектов не задан.");
        }

        foreach (IMeowable meowable in meowables)
        {
            if (meowable != null)
            {
                meowable.Meow(5);
            }
        }
    }
}

/// <summary>
/// Задание 4. Кот.
/// </summary>
internal static class Task4Cats
{
    /// <summary>
    /// Демонстрирует работу класса <see cref="Cat"/>,
    /// интерфейса <see cref="IMeowable"/> и декоратора <see cref="MeowCounterDecorator"/>.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    public static void Run(Validator v)
    {
        Console.WriteLine("\n=== Задание 4. Кот ===");
        bool auto = v.ReadAutoMode();
        Execute(v, auto);
    }

    /// <summary>
    /// Демонстрирует работу с котами в заданном режиме.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true — авто-режим, false — ручной ввод.</param>
    public static void Run(Validator v, bool auto)
    {
        Console.WriteLine("\n=== Задание 4. Кот ===");
        Execute(v, auto);
    }

    /// <summary>
    /// Основная логика задания 4.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    /// <param name="auto">true — авто-режим, false — ручной ввод.</param>
    private static void Execute(Validator v, bool auto)
    {
        string firstName = auto
            ? "Барсик"
            : v.ReadNonEmptyString("Имя первого кота: ");
        string secondName = auto
            ? "Мурзик"
            : v.ReadNonEmptyString("Имя второго кота: ");
        string robotModel = auto
            ? "RX-77"
            : v.ReadNonEmptyString("Модель робота-кота: ");
        string counterName = auto
            ? "Барсик-счётчик"
            : v.ReadNonEmptyString("Имя кота-счётчика: ");

        if (auto)
        {
            Console.WriteLine("Авто-значения:");
            Console.WriteLine($"  Первый кот: {firstName}");
            Console.WriteLine($"  Второй кот: {secondName}");
            Console.WriteLine($"  Робот: {robotModel}");
            Console.WriteLine($"  Кот-счётчик: {counterName}");
        }

        Cat barsik = new Cat(firstName);

        Console.WriteLine(barsik.ToString());
        barsik.Meow();
        barsik.Meow(3);

        Console.WriteLine("\nПроверка IMeowable и MeowsCare:");

        Cat secondCat = new Cat(secondName);
        RobotCat robotCat = new RobotCat(robotModel);

        Funs.MeowsCare(barsik, secondCat, robotCat);

        Console.WriteLine("\nПодсчёт мяуканий через декоратор:");

        Cat countedCat = new Cat(counterName);
        MeowCounterDecorator counter = new MeowCounterDecorator(countedCat);

        Funs.MeowsCare(counter);

        Console.WriteLine($"Кот мяукал {counter.MeowCount} раз.");
    }
}