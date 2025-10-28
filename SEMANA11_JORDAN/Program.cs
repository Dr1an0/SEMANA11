using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA11_JORDAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[5];

            for ( int i = 0; i < num.Length; i++) 
            {
                Console.Write($"Ingrese número {i+1}: ");
                num[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nLista de números ingresados: ");
            foreach (int i in num)
            {
                Console.Write(i+" ");
                Console.ReadKey();
            }
        }
    }
}
