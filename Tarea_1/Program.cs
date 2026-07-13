using System;

class Program
{
   
    static double AreaCirculo(double radio)
    {
        return Math.PI * radio * radio;
    }

    
    static double PerimetroRectangulo(double baseR, double altura)
    {
        return 2 * (baseR + altura);
    }

    
    static int ContarDigitosImpares(int numero)
    {
        int contador = 0;
        numero = Math.Abs(numero);

        while (numero > 0)
        {
            int digito = numero % 10;
            if (digito % 2 != 0)
                contador++;

            numero /= 10;
        }

        return contador;
    }

    
    static bool EsPrimo(int numero)
    {
        if (numero < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(numero); i++)
        {
            if (numero % i == 0)
                return false;
        }

        return true;
    }

    
    static long Factorial(int n)
    {
        if (n < 0)
            throw new ArgumentException("El número no puede ser negativo");

        long resultado = 1;
        for (int i = 2; i <= n; i++)
        {
            resultado *= i;
        }

        return resultado;
    }

    static void Main(string[] args)
    {
       
        Console.Write("Ingrese el radio del círculo: ");
        double radio = double.Parse(Console.ReadLine());
        Console.WriteLine($"Área del círculo: {AreaCirculo(radio):F2}");
        Console.WriteLine();

        
        Console.Write("Ingrese la base del rectángulo: ");
        double baseR = double.Parse(Console.ReadLine());
        Console.Write("Ingrese la altura del rectángulo: ");
        double altura = double.Parse(Console.ReadLine());
        Console.WriteLine($"Perímetro del rectángulo: {PerimetroRectangulo(baseR, altura):F2}");
        Console.WriteLine();

        
        Console.Write("Ingrese un número entero: ");
        int numeroImpares = int.Parse(Console.ReadLine());
        Console.WriteLine($"Cantidad de dígitos impares: {ContarDigitosImpares(numeroImpares)}");
        Console.WriteLine();

        
        Console.Write("Ingrese un número para verificar si es primo: ");
        int numeroPrimo = int.Parse(Console.ReadLine());
        Console.WriteLine(EsPrimo(numeroPrimo)
            ? $"{numeroPrimo} es primo"
            : $"{numeroPrimo} no es primo");
        Console.WriteLine();


        Console.Write("Ingrese un número para calcular su factorial: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine($"Factorial de {n}: {Factorial(n)}");
    }
}