using System;

/// <summary>
/// Расширяющие методы для типа
/// <see cref="string"/>.
/// </summary>
internal static class StringExtensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом.
    /// Используется обход по индексам.
    /// </summary>
    /// <param name="str">Проверяемая строка.</param>
    /// <returns>
    /// <c>true</c>, если строка является
    /// палиндромом; иначе <c>false</c>.
    /// </returns>
    /// <exception cref="Exception">
    /// Если строка равна null.
    /// </exception>
    public static bool IsPalindrome(this string str)
    {
        if (str == null)
        {
            throw new Exception(
                "Строка не может быть null.");
        }

        int left = 0;
        int right = str.Length - 1;

        while (left < right)
        {
            char leftChar = str[left];
            char rightChar = str[right];

            if (leftChar == ' ')
            {
                left++;
                continue;
            }

            if (rightChar == ' ')
            {
                right--;
                continue;
            }

            if (leftChar >= 'А' && leftChar <= 'Я')
            {
                leftChar = (char)(leftChar + 32);
            }

            if (rightChar >= 'А' && rightChar <= 'Я')
            {
                rightChar = (char)(rightChar + 32);
            }

            if (leftChar >= 'A' && leftChar <= 'Z')
            {
                leftChar = (char)(leftChar + 32);
            }

            if (rightChar >= 'A' && rightChar <= 'Z')
            {
                rightChar = (char)(rightChar + 32);
            }

            if (leftChar != rightChar)
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}