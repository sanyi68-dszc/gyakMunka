using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace harmadik
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Mi a neved? ");
            string nev = Console.ReadLine();
            Console.Write("Hány éves vagy? ");
            int.TryParse(Console.ReadLine(), out int kor);
            if (kor >= 18)
            {
                Console.WriteLine("Nagykorú vagy.");
            }
            else
            {
                Console.WriteLine("Kiskorú vagy.");
            }
            Console.Write("A kilépéshez nyomj meg egy gombot!");
            Console.ReadKey();
        }
    }
}
