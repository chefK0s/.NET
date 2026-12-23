namespace BiggerNum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = Convert.ToInt16(Console.ReadLine()), b = Convert.ToInt16(Console.ReadLine());
            if (a > b) Console.WriteLine(a); 
            else Console.WriteLine(b);
        }
    }
}