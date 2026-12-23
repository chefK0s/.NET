using System;

namespace SquareRoot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("a = ");
            int a = Convert.ToInt16(Console.ReadLine());
            int area = a * a;
            Console.WriteLine("Area = {0}", area);
        }
    }
}
