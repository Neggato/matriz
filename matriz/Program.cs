using System;

namespace matriz
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine()); /*instancia a variável n e lê o valor do teclado*/

            int[,] matriz = new int[n, n];

            for (int i = 0; i < n; i++)
            {

                string[] values = Console.ReadLine().Split(' '); /*cria um vetor de string e lê os valores do teclado*/

                for (int j = 0; j < n; j++)/*laço para percorrer as linhas e colunas da matriz*/
                {
                    matriz[i, j] = int.Parse(values[j]); /*converte o valor de string para inteiro e armazena na matriz*/
                }
            }

            Console.WriteLine("Main diagonal:");
            for (int i = 0; i < n; i++)
            {
                Console.Write(matriz[i, i] + " ");
            }
            Console.WriteLine();

            int count = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matriz[i,j] < 0)
                    {
                        count++;
                    }
                }
                Console.WriteLine("Negative numbers: " + count);
            }
        }
    }
}