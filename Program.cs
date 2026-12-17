using System;

/// <summary>
/// Точка входа в лабораторную работу №6.
/// </summary>
internal class Program
{
    /// <summary>
    /// Запускает главное меню лабораторной работы.
    /// </summary>
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Validator v = new Validator();
        bool running = true;

        do
        {
            PrintMenu();
            int choice = v.ReadRangeInt("Номер: ", 0, 6);

            try
            {
                switch (choice)
                {
                    case 1:
                        Task1Calculator.Run(v);
                        break;
                    case 2:
                        Task2Extensions.Run(v);
                        break;
                    case 3:
                        Task3AnonymousTypes.Run(v);
                        break;
                    case 4:
                        Task4Cats.Run(v);
                        break;
                    case 5:
                        Task5Fractions.Run(v);
                        break;
                    case 6:
                        RunAll(v);
                        break;
                    case 0:
                        running = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОШИБКА: {ex.Message}");
            }

        } while (running);
    }

    /// <summary>
    /// Выводит меню лабораторной работы.
    /// </summary>
    private static void PrintMenu()
    {
        Console.WriteLine("\n--- ЛАБОРАТОРНАЯ №6 ---");
        Console.WriteLine("1. Задание 1. Калькулятор");
        Console.WriteLine("2. Задание 2. Расширяющие методы");
        Console.WriteLine("3. Задание 3. Анонимные типы");
        Console.WriteLine("4. Задание 4. Кот");
        Console.WriteLine("5. Задание 5. Дроби");
        Console.WriteLine("6. Выполнить все задания");
        Console.WriteLine("0. Выход");
    }

    /// <summary>
    /// Последовательно выполняет все задания лабораторной работы.
    /// </summary>
    /// <param name="v">Валидатор для чтения ввода.</param>
    private static void RunAll(Validator v)
    {
        Console.WriteLine("\n=== ВЫПОЛНЕНИЕ ВСЕХ ЗАДАНИЙ ===");
        bool auto = v.ReadAutoMode();
        Task1Calculator.Run(v, auto);
        Task2Extensions.Run(v, auto);
        Task3AnonymousTypes.Run(v, auto);
        Task4Cats.Run(v, auto);
        Task5Fractions.Run(v, auto);
    }
}