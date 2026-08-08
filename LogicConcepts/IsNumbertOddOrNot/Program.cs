using Shared;

var answer = String.Empty;
var options = new List<String> { "s", "n" };

do
{
    var number = ConsoleExtension.GetInt("Ingrese un número entero diferente de cero: ");
    if (number == 0)
    {
        continue;
    }

    if (number % 2 == 0)
    {
        Console.WriteLine($"El número {number} es par.");
    }
    else
    {
        Console.WriteLine($"El número {number} es impar.");
    }
    do
    {
        answer = ConsoleExtension.GetValidOption("¿Desea continuar? (S/N): ", options);
    } while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));

} while (answer!.Equals("s", StringComparison.CurrentCultureIgnoreCase));

Console.WriteLine("Game Over");
