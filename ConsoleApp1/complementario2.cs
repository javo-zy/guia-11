using System;

class Program
{
    static void Main()
    {
        // Pedir datos al usuario
        Console.Write("Ingresa tu nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingresa tu día de nacimiento: ");
        string dia = Console.ReadLine();

        Console.Write("Ingresa tu mes de nacimiento: ");
        string mes = Console.ReadLine();

        // Construir la cadena final
        string resultado = nombre + ", nacido el " + dia + "/" + mes;

        // Mostrar resultado
        Console.WriteLine(resultado);
    }
}