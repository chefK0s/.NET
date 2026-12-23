namespace InchesToCentimeters
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Inches = ");
            double inches = Convert.ToDouble(Console.ReadLine());
            double centimeters = inches * 2.54; 
            Console.WriteLine("Centimeters = {0}", centimeters);
            Console.ReadKey(); 
            
        }
    }
}