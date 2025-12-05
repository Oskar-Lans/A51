using System;

namespace mening
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv en mening");
            string[] ord = Console.ReadLine().Split(' ');
            Console.WriteLine("Meningen Vertikalt:");
            foreach(string o in ord)
            {
                Console.WriteLine(o);
            }
        }
    }
}