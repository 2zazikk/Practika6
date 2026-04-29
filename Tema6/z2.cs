using System;

// Класс, работающий с защищённым файлом
public class FileSecurity
{
    public void OpenSecureFile(string path)
    {
        // Имитация запрета доступа
        bool accessAllowed = false;

        if (!accessAllowed)
        {
            throw new UnauthorizedAccessException(
                $"Доступ к файлу '{path}' запрещён."
            );
        }

        Console.WriteLine("Файл открыт успешно.");
    }
}

// Класс-менеджер, перехватывающий и логирующий ошибку
public class FileAccessManager
{
    private readonly FileSecurity fileSecurity = new FileSecurity();

    public void TryOpen(string path)
    {
        try
        {
            fileSecurity.OpenSecureFile(path);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Логирование (оборачивание в SecurityException)
            throw new SecurityException(
                "Ошибка безопасности при доступе к файлу.",
                ex
            );
        }
    }
}

// Точка входа
class Program
{
    static void Main()
    {
        var manager = new FileAccessManager();

        try
        {
            manager.TryOpen("secret.txt");
        }
        catch (SecurityException ex)
        {
            Console.WriteLine("Логировано:");
            Console.WriteLine(ex.Message);

            if (ex.InnerException != null)
            {
                Console.WriteLine("Исходная ошибка:");
                Console.WriteLine(ex.InnerException.Message);
            }
        }
    }
}