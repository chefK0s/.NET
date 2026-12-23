namespace ExcelentOrNot 
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your grade: ");
            double grade = Convert.ToDouble(Console.ReadLine());
            if (grade >= 5.50) Console.WriteLine("Excelent");
            else Console.WriteLine("Not excelent.");
            
        }
    }
}