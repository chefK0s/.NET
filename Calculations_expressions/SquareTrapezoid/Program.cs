namespace SquareTrapezoid
{
    internal class Program
    {
        static void Main()
        {
            double b1 = Convert.ToDouble(Console.ReadLine());
            double b2 = Convert.ToDouble(Console.ReadLine());
            double h =  Convert.ToDouble(Console.ReadLine());
            double area = Math.Round((b1 + b2) * h / 2); 
            Console.WriteLine("Trapezoid area = " + area);
            
        }
    }
}