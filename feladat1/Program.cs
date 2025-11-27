using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PappValentin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = new int[10];
            int nulla = 0;
            int pozitiv = 0;
            int negativ = 0;
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(-50,50);
            }
            foreach (var elem in szamok)
            {
                Console.Write($"{elem}, ");
            }
            foreach (var elem in szamok)
            {
                if (elem == 0)
                {
                    nulla++;
                }
                else if (elem > 0)
                {
                    pozitiv++;
                }
                else if (elem < 0)
                {
                    negativ++;
                }
            }
            Console.WriteLine($"\nNullák: {nulla}");
            Console.WriteLine($"Pozitív Számok: {pozitiv}");
            Console.WriteLine($"Negatív Számok: {negativ}");

            Console.ReadKey();
        }
    }
}
