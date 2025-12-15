using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doga12._15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int> { 12, -10, 38, 1, -6, 23, 9, -15 };
            List<int> paratlanszamok = new List<int>();
            List<int> negSzamok = new List<int>();
            szamok.Remove(-6);
            szamok.Add(20, 30);
            szamok.Min();
            szamok.Max();
            
            foreach (int elem in szamok)
            {
                Console.WriteLine($"{elem}");
            }
            
           
            




            Console.ReadKey();

            


        }
    }
}
