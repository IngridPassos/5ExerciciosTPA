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
            int[] numero = new int[15];

            for (x = 0; x < 15; x++)
            {
                Console.Write($"Digite o {x + 1}º valor: ");
                numero[x] = int.Parse(Console.ReadLine());
                Console.WriteLine();
            }
            Console.WriteLine("Os números pares obtidos foram: ");

            for (x = 0; x < 15; x++)
            {
                if (numero[x] % 2 == 0)
                {
                    Console.WriteLine(numero[x]);
                }
            }
        }
    }
}