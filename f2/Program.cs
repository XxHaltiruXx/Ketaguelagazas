using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace f2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adj meg egy számot >");
            int szam = Convert.ToInt32(Console.ReadLine());
            if (szam > 100 && szam < 1000)
            {
                Console.WriteLine("A szám 100 és 1000 közötti");
            }
            else
            {
                Console.WriteLine("A szám nincs 100 és 1000 között");
            }
        }
    }
}
