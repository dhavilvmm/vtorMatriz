using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[10];
        double[] precos = new double[10];

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Digite o nome do produto: ");
            nomes[i] = Console.ReadLine();

            Console.Write("Digite o preço: ");
            precos[i] = double.Parse(Console.ReadLine());
        }

        Console.Write("\nDigite um valor para pesquisa: ");
        double valor = double.Parse(Console.ReadLine());

        Console.WriteLine("\nProdutos com preço até o valor informado:");

        for (int i = 0; i < 10; i++)
        {
            if (precos[i] <= valor)
            {
                Console.WriteLine(nomes[i] + " - R$ " + precos[i]);
            }
        }
    }
}