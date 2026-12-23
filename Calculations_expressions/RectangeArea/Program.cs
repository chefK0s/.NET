namespace RectangleArea
{
    internal class Program
    {
        static void Main()
        {
            double x1 = Convert.ToDouble(Console.ReadLine());
            double y1 = Convert.ToDouble(Console.ReadLine());
            double x2 = Convert.ToDouble(Console.ReadLine());
            double y2 = Convert.ToDouble(Console.ReadLine());

            double a = Math.Abs(x1 - x2);
            double b = Math.Abs(y1 - y2);

            double S = a * b;
            double perimeter = 2 * (a + b);

            Console.WriteLine(S);
            Console.WriteLine(perimeter);
        }
    }
}