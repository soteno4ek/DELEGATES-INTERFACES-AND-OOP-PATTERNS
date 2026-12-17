using System;

/// <summary>
/// Вспомогательные методы для работы с
/// мяукающими объектами.
/// </summary>
internal static class Funs
{
    /// <summary>
    /// Заставляет каждый переданный объект
    /// мяукнуть 5 раз.
    /// </summary>
    /// <param name="meowables">
    /// Набор мяукающих объектов.
    /// </param>
    /// <exception cref="Exception">
    /// Если массив равен null.
    /// </exception>
    public static void MeowsCare(
        params IMeowable[] meowables)
    {
        if (meowables == null)
        {
            throw new Exception(
                "Набор объектов не задан.");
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