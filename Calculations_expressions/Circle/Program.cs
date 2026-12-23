using System; 
namespace Circle
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("r = ");
            double r = Convert.ToDouble(Console.ReadLine());
            double area = Math.Round(Math.PI * r *r , 2);
            double perimter = Math.Round(2 * Math.PI * r, 2);
            Console.WriteLine("Area = {0}\nPerimeter = {1}", area, perimter);
            
        }
    }
}