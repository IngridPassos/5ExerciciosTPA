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
            string[] nome = new string[10];
            double[,] notas = new double[10, 3];
            double[] medias = new double[10];

            for (int x = 0; x < 10; x++)
            {
                Console.Write($"Digite o nome do {x + 1}º aluno: ");
                nome[x] = Console.ReadLine();

                for (int y = 0; y < 3; y++)
                {
                    Console.Write($"Digite a {y + 1}° nota: ");
                    notas[x, y] = double.Parse(Console.ReadLine());
                    medias[x] += notas[x, y];
                }
                medias[x] = medias[x] / 3;
                Console.WriteLine();
            }
            Console.WriteLine("Nome \t\t Notas \t\t Médias");
            for (int x = 0; x < 10; x++)
            {
                if (medias[x] >= 7)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"{nome[x]}\t 1º nota: {notas[x, 0]} 2º nota: {notas[x, 1]} 3º nota: {notas[x, 2]} \t | {medias[x]}");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{nome[x]} \t 1º nota: {notas[x, 0]} 2º nota: {notas[x, 1]} 3º nota: {notas[x, 2]} \t {medias[x]}");
                }
            }
            Console.ResetColor();
        }
    }
}