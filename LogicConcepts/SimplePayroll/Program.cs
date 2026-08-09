using Shared;

var answer = string.Empty;
var options = new List<string> { "s", "n" };

do
{
    var name = ConsoleExtension.GetString("Ingrese nombre......................: ");
    var workHours = ConsoleExtension.GetFloat("Ingrese número de horas trabajadas..: ");
    var hourValue = ConsoleExtension.GetDecimal("Ingrese valor de la hora............: ");
    var salaryMininum = ConsoleExtension.GetDecimal("Ingrese valor salario mínimo mensual: ");

    var salary = (decimal)workHours * hourValue;

    if(salary < salaryMininum)
    {
        Console.WriteLine($"Nombre..............................: {name}");
        Console.WriteLine($"Salario.............................: {salaryMininum:C2}");
    }
    else
    {
        Console.WriteLine($"Nombre..............................: {name}");
        Console.WriteLine($"Salario.............................: {salary:C2}");
    }

    do
    {
        answer = ConsoleExtension.GetValidOption("¿Desea continuar? (S/N)?: ", options);
    } while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));

} while (answer!.Equals("s", StringComparison.CurrentCultureIgnoreCase));

Console.WriteLine("Game Over");