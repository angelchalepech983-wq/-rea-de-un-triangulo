using System;

public class TriangleArea
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Calculadora de Área de Triángulo ---");

        // Solicitar al usuario que ingrese la base
        Console.Write("Ingrese la longitud de la base del triángulo: ");
        string baseInput = Console.ReadLine();
        double baseLength;

        // Validar la entrada de la base
        while (!double.TryParse(baseInput, out baseLength) || baseLength <= 0)
        {
            Console.WriteLine("Entrada inválida. Por favor, ingrese un número positivo para la base:");
            baseInput = Console.ReadLine();
        }

        // Solicitar al usuario que ingrese la altura
        Console.Write("Ingrese la altura del triángulo: ");
        string heightInput = Console.ReadLine();
        double height;

        // Validar la entrada de la altura
        while (!double.TryParse(heightInput, out height) || height <= 0)
        {
            Console.WriteLine("Entrada inválida. Por favor, ingrese un número positivo para la altura:");
            heightInput = Console.ReadLine();
        }

        // Calcular el área
        double area = (baseLength * height) / 2;

        // Mostrar el resultado
        Console.WriteLine($"\nLa base del triángulo es: {baseLength}");
        Console.WriteLine($"La altura del triángulo es: {height}");
        Console.WriteLine($"El área del triángulo es: {area}");

        Console.WriteLine("\nPresione cualquier tecla para salir.");
        Console.ReadKey();
    }
}