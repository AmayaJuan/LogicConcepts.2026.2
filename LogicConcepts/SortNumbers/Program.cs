using Shared;

var answer = String.Empty;
var options = new List<String> { "s", "n" };

do
{
    Console.WriteLine("Ingrese 3 números diferentes...");
    var a = ConsoleExtension.GetInt("Ingrese primer número : ");
    var b = ConsoleExtension.GetInt("Ingrese segundo número : ");
    if (a == b)
    {
        Console.WriteLine("Deben ser diferentes, vuelve a empezar...");
        continue;
    }

    var c = ConsoleExtension.GetInt("Ingrese tercer número : ");
    if (a == c || b == c)
    {
        Console.WriteLine("Deben ser diferentes, vuelve a empezar...");
        continue;
    }

    if(a > b && a > c)
    {
        if(b > c)
        {
            Console.WriteLine($"El número mayor es: {a}, el medio es: {b}, el menor es: {c}");
        }
        else
        {
            Console.WriteLine($"El número mayor es: {a}, el medio es: {c}, el menor es: {b}");
        }
    }
    else if(b > a && b > c)
    {
        if (a > c)
        {
            Console.WriteLine($"El número mayor es: {b}, el medio es: {a}, el menor es: {c}");
        }
        else
        {
            Console.WriteLine($"El número mayor es: {b}, el medio es: {c}, el menor es: {a}");
        }
    }
    else
    {
        if (a > b)
        {
            Console.WriteLine($"El número mayor es: {c}, el medio es: {a}, el menor es: {b}");
        }
        else
        {
            Console.WriteLine($"El número mayor es: {c}, el medio es: {b}, el menor es: {a}");
        }
    }

    do
    {
        answer = ConsoleExtension.GetValidOption("¿Desea continuar? (S/N)?: ", options);
    } while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));

} while (answer!.Equals("s", StringComparison.CurrentCultureIgnoreCase));

Console.WriteLine("Game Over");
