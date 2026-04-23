using System;

class Program
{
    static void Main()
    {
        // Pedir números
        Console.Write("Ingresa el primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingresa el segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        // Pedir operación
        Console.Write("Ingresa la operación (suma, resta, multiplicacion, division, +, -, *, /, x): ");
        string operacion = Console.ReadLine().ToLower();

        double resultado = 0;
        bool operacionValida = true;

        // Evaluar operación
        switch (operacion)
        {
            case "suma":
            case "+":
                resultado = num1 + num2;
                break;

            case "resta":
            case "-":
                resultado = num1 - num2;
                break;

            case "multiplicacion":
            case "*":
            case "x":
                resultado = num1 * num2;
                break;

            case "division":
            case "/":
                if (num2 != 0)
                {
                    resultado = (double)num1 / num2;
                }
                else
                {
                    Console.WriteLine("Error: no se puede dividir entre cero.");
                    operacionValida = false;
                }
                break;

            default:
                Console.WriteLine("Operación no válida.");
                operacionValida = false;
                break;
        }

        // Mostrar resultado
        if (operacionValida)
        {
            Console.WriteLine("Resultado: " + resultado);
        }
    }
}