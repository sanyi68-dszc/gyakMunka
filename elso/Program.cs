using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elso
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Egy kiló alma ára: ");
            int.TryParse(Console.ReadLine(), out int almaAr);
            Console.Write("Hány kiló almát veszel: ");
            int.TryParse(Console.ReadLine(), out int almaDb);
            Console.WriteLine($"Ennyi alma ára {almaAr*almaDb} korona.");
            Console.Write("A kilépéshez nyomj meg egy gombot!");
            Console.ReadKey();
        }
    }
}
