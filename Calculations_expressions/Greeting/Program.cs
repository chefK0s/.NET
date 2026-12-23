using System; 
namespace Greeting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your first name: ");
            var first_name = Console.ReadLine();
            Console.Write("Enter your last name: ");
            var last_name = Console.ReadLine(); 
            Console.Write("Enter your age: ");
            int age = Convert.ToInt16(Console.ReadLine());
            Console.Write("Enter where you live: ");
            var town = Console.ReadLine();

            Console.WriteLine("You are {0} {1}, a {2}-years old person from {3}.", first_name, last_name, age, town);
            
        }
    }
}