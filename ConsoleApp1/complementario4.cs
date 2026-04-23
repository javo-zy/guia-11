using System;

class Program
{
    static void Main()
    {
        // --- Comparar dos cadenas ---
        Console.Write("Ingresa la primera cadena: ");
        string cadena1 = Console.ReadLine();

        Console.Write("Ingresa la segunda cadena: ");
        string cadena2 = Console.ReadLine();

        int resultadoComparacion = string.Compare(cadena1, cadena2);

        if (resultadoComparacion == 0)
        {
            Console.WriteLine("Las cadenas son iguales.");
        }
        else if (resultadoComparacion < 0)
        {
            Console.WriteLine("La primera cadena es menor que la segunda.");
        }
        else
        {
            Console.WriteLine("La primera cadena es mayor que la segunda.");
        }
    }
}