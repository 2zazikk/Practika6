using System;

// Пользовательское исключение
public class AccessDeniedException : Exception
{
    public AccessDeniedException()
        : base("Доступ запрещён: вне разрешённого времени (9:00–18:00).") { }

    public AccessDeniedException(string message)
        : base(message) { }
}

// Класс контроля доступа
public class AccessControl
{
    public void CheckAccessTime(int hour)
    {
        // Проверка диапазона допустимых значений часа
        if (hour < 0 || hour > 23)
        {
            throw new ArgumentOutOfRangeException(nameof(hour), "Час должен быть от 0 до 23.");
        }

        // Разрешённое время: с 9 до 18 включительно
        if (hour < 9 || hour > 18)
        {
            throw new AccessDeniedException(
                $"Доступ запрещён в {hour}:00. Разрешено с 9:00 до 18:00."
            );
        }
    }
}

// Точка входа
class Program
{
    static void Main()
    {
        var access = new AccessControl();

        try
        {
            access.CheckAccessTime(20); // пример
            Console.WriteLine("Доступ разрешён");
        }
        catch (AccessDeniedException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}