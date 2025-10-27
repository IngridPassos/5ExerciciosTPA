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
            int x = 0;
            double y = 0;
            string[] produto = new string[10];
            double[] preco = new double[10];

            for (x = 0; x < 10; x++)
            {
                Console.Write($"Digite o nome do {x + 1}º produto: ");
                produto[x] = Console.ReadLine();
                Console.Write("Digite o preço do produto: ");
                preco[x] = double.Parse(Console.ReadLine());
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.Write("Digite o valor da pesquisa: ");
            y = double.Parse(Console.ReadLine());
            Console.WriteLine($"Produtos com o valor da pesquisa: {y}");

            for (x = 0; x < 10; x++)
            {
                if (preco[x] <= y)
                {
                    Console.WriteLine("Produtos: " + produto[x]);
                    Console.WriteLine("Preço: " + preco[x]);
                }
            }
        }
    }
}