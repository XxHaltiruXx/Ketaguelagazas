using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace f1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Add meg az első valós számot > ");
            double pozitiv1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Add meg a második valós számot > ");
            double pozitiv2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Add meg a harmadik valós számot > ");
            double pozitiv3 = Convert.ToDouble(Console.ReadLine());
            bool szerkezthető = pozitiv1 + pozitiv2 > pozitiv3 && pozitiv2 + pozitiv3 > pozitiv1 && pozitiv1 + pozitiv3 > pozitiv2;
            if (pozitiv1 + pozitiv2 > pozitiv3 && pozitiv2 + pozitiv3 > pozitiv1 && pozitiv1 + pozitiv3 > pozitiv2)
            {
                Console.WriteLine("Szerkezthető háromszög");
            }
            else
            {
                Console.WriteLine("Nem szerkezthető háromszög");
            }
        }
    }
}
