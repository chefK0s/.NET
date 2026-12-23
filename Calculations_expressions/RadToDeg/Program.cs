namespace RadToDeg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Radian = ");
            double radian = Convert.ToDouble(Console.ReadLine());
            double degree = radian * 180 / Math.PI; 
            Console.WriteLine("Degree = {0}", Convert.ToInt16(degree));

        }
    }
}