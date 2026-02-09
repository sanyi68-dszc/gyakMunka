using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace masodik
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Első szám: ");
            int.TryParse(Console.ReadLine(), out int szam1);
            Console.Write("Második szám: ");
            int.TryParse(Console.ReadLine(), out int szam2);
            Console.WriteLine();
            if (szam1 >= szam2)
            {
                Console.WriteLine($"{szam1}:{szam2}={Math.Floor((double)szam1/szam2)}, maradék {szam1- (Math.Floor((double)szam1 / szam2)*szam2)}");
            }
            else if (szam2 > szam1)
            {
                Console.WriteLine($"{szam2}:{szam1}={Math.Floor((double)szam2 / szam1)}, maradék {szam2 - (Math.Floor((double)szam2 / szam1) * szam1)}");
            }
            Console.Write("A kilépéshez nyomj meg egy gombot!");
            Console.ReadKey();
        }
    }
}
