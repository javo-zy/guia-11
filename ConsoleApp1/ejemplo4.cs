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
            // Console.WindowHeight = 35; // alto de la ventana
            // Console.WindowWidth = 70; //ancho de la ventana
            Console.Title = "Guia11 Ejemplo4 Convierte una oración";
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            String cad1, cad2, cad3;
            int largo;
            Console.WriteLine("\n");
            Console.WriteLine("Digitar una frase que tenga letras mayúsculas y minúsculas: ");
            cad1 = Console.ReadLine();
            Console.WriteLine("\n");
            // la siguiente función calcula el número de caracteres
            largo = cad1.Length;
            Console.WriteLine("\tLa frase [" + cad1 + "] tiene [" + largo + "] caracteres.");
            // la siguiente función convierte la frase a letras minúsculas
            cad2 = cad1.ToLower();
            Console.WriteLine("\tLa frase en letras minúsculas es : ");
            Console.WriteLine("\t" + cad2);
            // la siguiente función convierte la frase a letras mayusculas
            cad3 = cad1.ToUpper();
            Console.WriteLine("\tLa frase en letras mayúsculas es : ");
            Console.WriteLine("\t" + cad3);
            Console.WriteLine("\n\tPresione ENTER para terminar...");
            Console.ReadKey();
        }
    }

}