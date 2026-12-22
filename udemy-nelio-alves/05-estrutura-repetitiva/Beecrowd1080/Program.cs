/*
Beecrowd | 1080

Leia 100 valores inteiros. Apresente então o maior valor lido e a posição dentre os 100 valores lidos.

Entrada
O arquivo de entrada contém 100 números inteiros, positivos e distintos.

Saída
Apresente o maior valor lido e a posição de entrada, conforme exemplo abaixo.
*/

using System;

namespace Beecrowd1080
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valoresInteiros = 100;
            int maior = 0;
            int posicao = 0;

            for (int i = 1; i <= valoresInteiros; i++)
            {
                int n = int.Parse(Console.ReadLine());

                if (n > maior)
                {
                    maior = n;
                    posicao = i;
                }
            }

            Console.WriteLine(maior);
            Console.WriteLine(posicao);
        }
    }
}
