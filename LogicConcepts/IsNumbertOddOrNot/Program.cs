do 
{ 
    Console.Write("Ingrese un número entero o presione Ctrl+C para terminar: ");

    var numberString = Console.ReadLine();
    try
    {
        var numberInt = int.Parse(numberString!);
        if (numberInt % 2 == 0)
        {
            Console.WriteLine($"El número {numberInt} es par.");
        }
        else
        {
            Console.WriteLine($"El número {numberInt} es impar.");
        }

    }
    catch
    {
        Console.WriteLine($"El valor '{numberString}' no es válido. Solo utilice carácteres numéricos. ");
    }
} while (true);
