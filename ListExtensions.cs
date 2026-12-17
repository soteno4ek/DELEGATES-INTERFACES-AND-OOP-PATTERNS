using System;
using System.Collections.Generic;

/// <summary>
/// Расширяющие методы для коллекции
/// <see cref="List{T}"/> целых чисел.
/// </summary>
internal static class ListExtensions
{
    /// <summary>
    /// Возвращает сумму только чётных чисел
    /// коллекции.
    /// </summary>
    /// <param name="numbers">
    /// Список целых чисел.
    /// </param>
    /// <returns>Сумма чётных элементов.</returns>
    /// <exception cref="Exception">
    /// Если список равен null.
    /// </exception>
    public static int SumEven(this List<int> numbers)
    {
        if (numbers == null)
        {
            throw new Exception(
                "Список не может быть null.");
        }

        int sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }
        return sum;
    }
}