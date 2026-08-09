namespace Shared;

public static class ConsoleExtension
{
    public static int GetInt(String message)
    {
        Console.Write(message);
        var numberString = Console.ReadLine();
        if (int.TryParse(numberString, out int numberInt)) 
        {
            return numberInt; 
        }

        return 0;
    }

    public static float GetFloat(String message)
    {
        Console.Write(message);
        var numberString = Console.ReadLine();
        if (float.TryParse(numberString, out float numberFloat))
        {
            return numberFloat;
        }

        return 0;
    }

    public static decimal GetDecimal(String message)
    {
        Console.Write(message);
        var numberString = Console.ReadLine();
        if (decimal.TryParse(numberString, out decimal numberDecimal))
        {
            return numberDecimal;
        }

        return 0;
    }

    public static string? GetString(String message)
    {
        Console.Write(message);
        var text = Console.ReadLine();
        return text;
    }

    public static string? GetValidOption(String message, List<String> options)
    {
        Console.Write(message);
        var answer = Console.ReadLine();
        if (options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)))
        {
            return answer;
        }

        return null;
    }
}
