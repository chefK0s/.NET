using System.Globalization; 

namespace _1000days
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter date(dd-MM-yyyy): ");
            string dates = Console.ReadLine()!; 
            DateTime date = DateTime.ParseExact(dates, "dd-MM-yyyy", CultureInfo.InvariantCulture); 
            string result = date.AddDays(1000).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture); 
            Console.WriteLine(result);
            
        }
    }
}