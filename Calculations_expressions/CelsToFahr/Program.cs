namespace CelsToFahr
{
    class Program
    {
        static void Main()
        {
            Console.Write("Celsius = ");
            double celsius = Convert.ToDouble(Console.ReadLine());
            double fahrenheit = (celsius * 9/5 ) + 32 ;
            Console.WriteLine("Fahrenheit = {0}", fahrenheit);

        }
    }
}