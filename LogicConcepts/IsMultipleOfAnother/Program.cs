using Shared;

var answer = String.Empty;
var options = new List<String> { "s", "n" };

do
{
    var a = ConsoleExtension.GetInt("Ingrese primer número : ");
    var b = ConsoleExtension.GetInt("Ingrese segundo número : ");

    if (b % a == 0)
    {
        Console.WriteLine($"{a} es múltiplo de {b}");

    }
    else
    {
        Console.WriteLine($"{a} no es múltiplo de {b}");
    }

    do
    {
        answer = ConsoleExtension.GetValidOption("¿Desea continuar? (S/N)?: ", options);
    } while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));

} while (answer!.Equals("s", StringComparison.CurrentCultureIgnoreCase));

Console.WriteLine("Game Over");