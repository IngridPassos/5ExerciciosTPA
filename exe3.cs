using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atvtpa
{
    class Program
    {
        public static void Main(string[] args)
        {
            int x;
            double[,] numero = new double[3, 5];
            double[] somaNumeros = new double[3];

            for (x = 0; x < 3; x++)
            {
                for (int y = 0; y < 5; y++)
                {
                    Console.Write($"Digite o {y + 1}º valor da {x + 1}º linha: ");
                    numero[x, y] = double.Parse(Console.ReadLine());
                    somaNumeros[x] += numero[x, y];
                }
                Console.WriteLine();
            }
            Console.WriteLine($"A soma total da 1º linha é {somaNumeros[0]}\n");
            Console.WriteLine($"A soma total da 2º linha é {somaNumeros[1]}\n");
            Console.WriteLine($"A soma total da 3º linha é {somaNumeros[2]}\n");
        }
    }
}