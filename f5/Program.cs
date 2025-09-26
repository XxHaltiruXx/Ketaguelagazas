using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace f5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adj megy egy sakktábla mezőt  betűt> ");
            string betu = Console.ReadLine().ToLower();
            Console.WriteLine("Adj megy egy sakktábla mezőt számot> ");
            int szam = Convert.ToInt32(Console.ReadLine());
            if ((szam % 2 == 0 && betu == "a" || betu == "c" || betu == "e" || betu == "g") && (szam % 2 != 0 || betu == "b" || betu == "d" || betu == "f" || betu == "h"))
            {
                Console.WriteLine($"A {betu.ToUpper()}{szam} fekete");
            }
            else
            {
                Console.WriteLine($"A {betu.ToUpper()}{szam} fehér");
            }
            if (szam % 2 == 1 && ("aceg".Contains(betu)) || szam % 2 == 0 && ("bdfh".Contains(betu)))
            {
                Console.WriteLine($"A {betu.ToUpper()}{szam} fekete");
            }
            else
            {
                Console.WriteLine($"A {betu.ToUpper()}{szam} fehér");
            }
        }
    }
}
