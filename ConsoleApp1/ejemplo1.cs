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
            Console.Title = "Guia11 Ejemplo1 Como poner un Login";
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            Login();
            Console.ReadKey();
        }
        static void Login()
        {
            String Usuario = "user";
            String Password = "123456";
            // Con la siguiente funcion mostramos fecha y hora del sistema
            Console.WriteLine("\n");
            Console.WriteLine("Fecha y hora del sistema: [" + DateTime.Now.ToString() + "]");
            Console.WriteLine("Bienvenidos al Sistema Contable v3...");
            Console.ReadKey();
            for (int i = 0; i < 3; i++)
            {
                Console.Clear();
                Console.WriteLine("\n");
                Console.WriteLine("Intento: [" + (i + 1) + "]");
                Console.Write("Usuario: ");
                String User = Console.ReadLine();
                Console.Write("Contraseña: ");
                String Pass = Console.ReadLine();
                if ((User.Equals(Usuario)) && (Pass.Equals(Password)))
                {
                    Console.Clear();
                    Console.WriteLine("\n");
                    Console.WriteLine("BIENVENID@ AL SISTEMA.... ");
                    Console.WriteLine("Presiona ENTER para continuar.... ");
                    break;
                }
                else
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("Saliendo del programa...Intente más tarde...");




                }
            }
        }
    }
}
    
    

