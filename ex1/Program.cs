using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[15];

        for (int i = 0; i < 15; i++)
        {
            Console.Write("Digite um número para a posição " + i + ": ");
            vetor[i] = int.Parse(Console.ReadLine()!);
        }

        Console.WriteLine("\nNúmeros nas posições pares:");

        for (int i = 0; i < 15; i += 2)
        {
            Console.WriteLine("Posição " + i + ": " + vetor[i]);
        }
    }
}