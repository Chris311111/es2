using espressioneregolare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace espressioneregolare
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci un input");
            string input = Console.ReadLine();
            Console.WriteLine("inserisci l'espressione regolare dell'input");
            string esprReg = Console.ReadLine();
            EsprReg e = new EsprReg(input, esprReg);

            if (e.TestEspr())
            {
                Console.WriteLine("corretto");
            }
            else
            {
                Console.WriteLine("ERRORE");
            }

            Console.ReadKey();
        }
    }
}
