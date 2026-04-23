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
            Console.Title = "Guia11 Ejemplo2 Como reemplazar un caracter";
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            String cadena, cambio, opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("\n");
                Console.Write("\tEscribe una oracion: ");
                cadena = Console.ReadLine();
                cambio = cadena.Replace("a", "*").Replace("e", "*");
                Console.WriteLine("\t" + cambio);
                Console.WriteLine("\n");
                Console.WriteLine("\tDesea ingresar otra oración? (s/n)");
                opcion = Console.ReadLine();
            } while (opcion == "S" || opcion == "s");
            Console.ReadKey();

        }
    }
}



