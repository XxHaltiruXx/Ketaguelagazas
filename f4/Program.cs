using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace f4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adj meg egy évszámot > ");
            int evszam = Convert.ToInt32(Console.ReadLine());
            if (evszam % 4 == 0 && (evszam % 100 != 0 || evszam % 400 == 0))
            {
                Console.WriteLine("Szökőév");
            }
            else
            {
                Console.WriteLine("Nem szökőév");
            }
        }
    }
}
