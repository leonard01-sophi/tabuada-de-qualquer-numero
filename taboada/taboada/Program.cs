using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace taboada
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 0;
            Console.WriteLine("Tabuada Numérica");
            Console.Write("Informe um número: ");

            // Lendo o número informado pelo usuário
            n = Convert.ToInt32(Console.ReadLine());

            // Exibindo a tabuada de 1 a 10
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("{0} x {1} = {2}", n, i, n * i);
            }

            Console.ReadKey(); // Aguarda uma tecla antes de fecha
        }
    }
}
