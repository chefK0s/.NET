namespace Greetings
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("What is your name: ");
            string name = Console.ReadLine(); 
            Console.WriteLine("Your name is {0}", name);
        }
    }
}