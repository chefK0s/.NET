namespace EvenOrOdd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter num: ");
            int n = Convert.ToInt16(Console.ReadLine());

            if (n % 2 == 0) Console.WriteLine("even");
            else Console.WriteLine("odd");
        }
    }
}