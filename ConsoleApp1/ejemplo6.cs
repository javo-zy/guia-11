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
            Console.Title = "Guia11 Ejemplo6 Secuencia de ADN";
            // --- Secuencia de ADN de ejemplo (podría ser ingresada por el usuario) ---
            String secuenciaADN = "ATCGATCGATGGCTAGCTAGCATG";
            Console.WriteLine("=== LABORATORIO DE ANÁLISIS DE ADN ===");
            Console.WriteLine($"Secuencia original: {secuenciaADN}");
            Console.WriteLine($"Longitud de la secuencia: {secuenciaADN.Length} bases\n");
            // --- VARIABLES PARA EL ANÁLISIS ---
            int contadorA = 0, contadorT = 0, contadorC = 0, contadorG = 0;
            int contadorGenATG = 0;
            // --- PRIMER CICLO: Análisis de bases y búsqueda de patrones ---
            Console.WriteLine("--- FASE 1: ANALIZANDO BASES ---");
            for (int i = 0; i < secuenciaADN.Length; i++)
            {
                char baseActual = secuenciaADN[i];
                // Contar bases individuales
                switch (baseActual)
                {
                    case 'A':
                    case 'a':
                        contadorA++;
                        break;
                    case 'T':
                    case 't':
                        contadorT++;
                        break;
                    case 'C':
                    case 'c':
                        contadorC++;
                        break;
                    case 'G':
                    case 'g':
                        contadorG++;
                        break;
                    default:
                        Console.WriteLine($"¡Base desconocida encontrada en posición {i}: {baseActual}");
                        break;
                }
                // Buscar patrón "ATG" (necesitamos asegurar que no nos salimos del rango)
                if (i <= secuenciaADN.Length - 3)
                {
                    String triplete = secuenciaADN.Substring(i, 3);
                    if (triplete.Equals("ATG", StringComparison.OrdinalIgnoreCase))
                    {
                        contadorGenATG++;
                        Console.WriteLine($" Encontrado gen ATG comenzando en posición {i}");
                    }
                }
            }
            // Mostrar resultados del análisis
            Console.WriteLine("\n--- RESULTADOS DEL ANÁLISIS ---");
            Console.WriteLine($"Bases A: {contadorA} | T: {contadorT} | C: {contadorC} | G:{contadorG}");
            Console.WriteLine($"Total de genes ATG encontrados: {contadorGenATG}");
            // --- SEGUNDO CICLO: Generación de proteína con mutaciones ---
            Console.WriteLine("\n--- FASE 2: GENERANDO CADENA DE PROTEÍNA CON MUTACIONES ---");
            String proteina = ""; // Cadena vacía que iremos construyendo
            Random random = new Random(); // Para simular mutaciones aleatorias
            for (int i = 0; i < secuenciaADN.Length; i++)
            {
                char baseOriginal = secuenciaADN[i];
                char baseComplementaria;
                // Reglas de complementariedad
                switch (char.ToUpper(baseOriginal))
                {
                    case 'A':
                        baseComplementaria = 'U';
                        break;
                    case 'T':
                        baseComplementaria = 'A';
                        break;
                    case 'C':
                        baseComplementaria = 'G';
                        break;
                    case 'G':
                        baseComplementaria = 'C';
                        break;
                    default:
                        baseComplementaria = '?'; // Para bases desconocidas
                        break;
                }
                // --- REGLA DE MUTACIÓN ---
                // Cada 3 posiciones (i+1 porque i empieza en 0), si es 'U' y hay suerte (50%), muta a 'X'
                if ((i + 1) % 3 == 0 && baseComplementaria == 'U')
                {
                    // Simular mutación con probabilidad del 50%
                    if (random.Next(2) == 0) // 0 o 1, 50% de probabilidad
                    {
                        Console.WriteLine($" Mutación en posición {i}: {baseComplementaria} → X");
                        baseComplementaria = 'X';
                    }
                }
                // Construir la nueva cadena
                proteina += baseComplementaria;

                // Mostrar progreso cada 5 bases para no saturar la consola
                if ((i + 1) % 5 == 0 || i == secuenciaADN.Length - 1)
                {
                    Console.WriteLine($" Procesando base {i + 1}/{secuenciaADN.Length}: {proteina}");
                }
            }
            // --- Mostrar resultados finales ---
            Console.WriteLine("\n=== REPORTE FINAL ===");
            Console.WriteLine($"ADN Original : {secuenciaADN}");
            Console.WriteLine($"Proteína Final: {proteina}");
            // Análisis adicional de la proteína generada
            Console.WriteLine("\n--- ANÁLISIS DE LA PROTEÍNA ---");
            Console.WriteLine($"Longitud: {proteina.Length} bases");
            // Contar mutaciones (X) en la proteína
            int mutaciones = 0;
            for (int i = 0; i < proteina.Length; i++)
            {
                if (proteina[i] == 'X')
                    mutaciones++;
            }
            Console.WriteLine($"Mutaciones detectadas (X): {mutaciones}");
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }

}