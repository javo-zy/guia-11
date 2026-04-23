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
            Console.Title = "Guia11 Ejemplo5 Saludo a un amigo";
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            // Declaracion de variables
            String saludo = "Hola";
            String segundoSaludo, nombre, despedida;
            char letra, caracter;
            int i;
            segundoSaludo = "Que tal?";
            // Entrada de datos
            Console.WriteLine("Dime tu nombre... ");
            nombre = Console.ReadLine();
            Console.Write("\n");
            Console.WriteLine("{0} {1}", saludo, nombre);
            Console.WriteLine(segundoSaludo);
            if (nombre == "Alberto")
            {
                Console.WriteLine("Dices que eres Alberto?");
            }
            else
            {
                Console.WriteLine("Así que no eres Alberto?");
            }
            despedida = "Adios " + nombre + "!";


            Console.WriteLine(despedida);
            Console.Write("\n");
            for (i = 0; i < nombre.Length; i++)
            {
                caracter = char.Parse(nombre.Substring(i, 1));
                if (i == 0)
                {
                    letra = caracter;
                    Console.WriteLine("La primer letra de tu nombre es: " + letra);
                }
                Console.Write(" " + caracter);
            }
            Console.ReadKey();
        }
    }
}