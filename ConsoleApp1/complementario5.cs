using System;

class Program
{
    static void Main()
    {
        // --- Concatenar cuatro cadenas ---
        Console.WriteLine("\nAhora ingresa cuatro cadenas para concatenar:");

        Console.Write("Cadena 1: ");
        string c1 = Console.ReadLine();

        Console.Write("Cadena 2: ");
        string c2 = Console.ReadLine();

        Console.Write("Cadena 3: ");
        string c3 = Console.ReadLine();

        Console.Write("Cadena 4: ");
        string c4 = Console.ReadLine();

        string resultadoConcat = string.Concat(c1, c2, c3, c4);

        Console.WriteLine("Resultado de la concatenación:");
        Console.WriteLine(resultadoConcat);
    }
}