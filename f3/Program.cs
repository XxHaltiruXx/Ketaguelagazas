using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace f3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adj meg egy ketjegyű számot > ");
            int szam = Convert.ToInt32(Console.ReadLine());
            if (szam > 50 && szam % 2 == 0)
            {
                Console.WriteLine("A szám nagyobb mint 50 és páros");
            }
            else
            {
                Console.WriteLine("A szám nem nagyobb mint 50 vagy nem páros");
            }
        }
    }
}
