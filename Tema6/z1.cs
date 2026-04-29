using System;

// Пользовательское исключение
public class OverweightLuggageException : Exception
{
    public OverweightLuggageException()
        : base("Вес багажа превышает допустимые 23 кг.") { }

    public OverweightLuggageException(string message)
        : base(message) { }
}

// Класс багажа
public class Luggage
{
    private const int MaxWeight = 23;

    public void CheckWeight(int weight)
    {
        if (weight > MaxWeight)
        {
            throw new OverweightLuggageException(
                $"Вес {weight} кг превышает допустимые {MaxWeight} кг."
            );
        }
    }
}

// Точка входа
class Program
{
    static void Main()
    {
        var luggage = new Luggage();

        try
        {
            luggage.CheckWeight(25); // пример
            Console.WriteLine("Вес допустим");
        }
        catch (OverweightLuggageException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}