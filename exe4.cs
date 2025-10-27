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
            double[,] numero = new double[5, 5];

            for (int x = 0; x < 5; x++)
            {
                for (int y = 0; y < 5; y++)
                {
                    Console.Write($"Digite o valor da posição [{x + 1}, {y + 1}]: ");
                    numero[x, y] = Double.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine($"Os números correspondentes a diagonal são: ");
            for (int x = 0; x < 5; x++)
            {
                for (int y = 0; y < 5; y++)
                {
                    if (x == y || ((x + y == 4)))
                    {
                        Console.Write($"[{numero[x, y]}]");
                    }
                }
            }
        }
    }
}