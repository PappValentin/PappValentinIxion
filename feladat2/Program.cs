using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = new int[7];
            int legal = 0;
            int legmag = 0;
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(-15,15);
            }
            Console.WriteLine("A heti hőmérsékletek:");
            foreach (var elem in szamok)
            {
                Console.Write($"{elem}, ");
            }
            



            Console.ReadKey();
        }
    }
}
