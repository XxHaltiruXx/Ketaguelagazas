using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace f6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int szam = rnd.Next(1, 100001);
            int utolso = szam % 10;
            Console.WriteLine(szam);
            if (utolso == 0)
            {
                Console.WriteLine(szam);
            }
            else if (utolso == 1)
            {
                Console.WriteLine(szam - 1);
            }
            else if (utolso == 2)
            {
                Console.WriteLine(szam - 2);
            }
            else if (utolso == 3)
            {
                Console.WriteLine(szam + 2);
            }
            else if (utolso == 4)
            {
                Console.WriteLine(szam + 1);
            }
            else if (utolso == 5)
            {
                Console.WriteLine(szam);
            }
            else if (utolso == 6)
            {
                Console.WriteLine(szam - 1);
            }
            else if (utolso == 7)
            {
                Console.WriteLine(szam - 2);
            }
            else if (utolso == 8)
            {
                Console.WriteLine(szam + 2);
            }
            else if (utolso == 9)
            {
                Console.WriteLine(szam + 1);
            }
            }
        }
    }

