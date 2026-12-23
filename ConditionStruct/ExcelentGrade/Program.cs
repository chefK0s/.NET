using System; 

namespace ExcelentGrade 
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your grade: ");
            double grade = Convert.ToDouble(Console.ReadLine());
            if (grade >= 5.50) Console.WriteLine("Excellent!"); 
            
        }
    }
}