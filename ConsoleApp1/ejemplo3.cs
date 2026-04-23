using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Programa realizado por
            // Día:
            // Console.WindowHeight = 45; // alto de la ventana
            // Console.WindowWidth = 60; //ancho de la ventana
            Console.Title = "Guia11 Ejemplo3 Oracion palindroma";
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            String op;
            do
            {
                Console.Clear();
                Palindroma();
                Console.WriteLine("\n");
                Console.Write("\tDesea verificar otra frase? (s/n): ");
                op = Console.ReadLine();
            } while (op == "S" || op == "s");
            Console.ReadKey();
        }
        static void Palindroma()
        {
            String cadena1 = "", cadena2 = "";
            Console.WriteLine("\n");
            Console.Write("\tEscribe una palabra: ");
            cadena1 = Console.ReadLine();
            for (int i = cadena1.Length - 1; i >= 0; i--)
            {
                cadena2 = cadena2 + cadena1[i];
            }
            Console.WriteLine("\tLa cadena invertida es: " + cadena2);
            if (String.Equals(cadena1, cadena2))
            {
                Console.WriteLine("\tLa cadena " + cadena1 + " es palindroma...");
            }
            else
            {
                Console.WriteLine("\tLa cadena " + cadena1 + " no es palindroma...");
            }
        }
    }

}
