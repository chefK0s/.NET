namespace ThreeSame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = Convert.ToInt16(Console.ReadLine()), b = Convert.ToInt16(Console.ReadLine()), c = Convert.ToInt16(Console.ReadLine());
            if (a == b && a == c ) Console.WriteLine("yes");
            else Console.WriteLine("no");
        }
    }
}