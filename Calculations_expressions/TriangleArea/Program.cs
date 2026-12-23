using System; 

namespace TriangleArea
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a  = Convert.ToDouble(Console.ReadLine());
            double h  = Convert.ToDouble(Console.ReadLine());
            double area = a * h / 2; 
            Console.WriteLine("Triangle area = {0}", Math.Round(area, 2));
            
        }
    }
}