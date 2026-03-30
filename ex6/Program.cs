using System;

class Program
{
    static void Main()
    {
        char[,] tabuleiro = new char[3, 3];
        int jogada = 0;
        bool ganhou = false;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                tabuleiro[i, j] = ' ';
            }
        }

        while (jogada < 9 && !ganhou)
        {
            Console.Clear();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(" {0} | {1} | {2} ", tabuleiro[i, 0], tabuleiro[i, 1], tabuleiro[i, 2]);
                if (i < 2) Console.WriteLine("---+---+---");
            }

            char jogador = (jogada % 2 == 0) ? 'X' : 'O';

            Console.Write("\nJogador " + jogador + " - Linha (0 a 2): ");
            int linha = int.Parse(Console.ReadLine());

            Console.Write("Coluna (0 a 2): ");
            int coluna = int.Parse(Console.ReadLine());

            if (tabuleiro[linha, coluna] == ' ')
            {
                tabuleiro[linha, coluna] = jogador;
                jogada++;

                for (int i = 0; i < 3; i++)
                {
                    if (tabuleiro[i, 0] == jogador && tabuleiro[i, 1] == jogador && tabuleiro[i, 2] == jogador)
                        ganhou = true;

                    if (tabuleiro[0, i] == jogador && tabuleiro[1, i] == jogador && tabuleiro[2, i] == jogador)
                        ganhou = true;
                }

                if (tabuleiro[0, 0] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 2] == jogador)
                    ganhou = true;

                if (tabuleiro[0, 2] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 0] == jogador)
                    ganhou = true;
            }
            else
            {
                Console.WriteLine("Posição ocupada! Pressione Enter...");
                Console.ReadLine();
            }
        }

        Console.Clear();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine(" {0} | {1} | {2} ", tabuleiro[i, 0], tabuleiro[i, 1], tabuleiro[i, 2]);
            if (i < 2) Console.WriteLine("---+---+---");
        }

        if (ganhou)
        {
            char vencedor = (jogada % 2 == 1) ? 'X' : 'O';
            Console.WriteLine("\nJogador " + vencedor + " venceu!");
        }
        else
        {
            Console.WriteLine("\nDeu velha (empate)!");
        }
    }
}