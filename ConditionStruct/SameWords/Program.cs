namespace SameWords
{
    internal class Program
    {
        internal static  void Main(string[] args)
        {
            string word1 = Console.ReadLine()!, word2 = Console.ReadLine()!; 
            word1 = word1.ToLower();
            word2 = word2.ToLower(); 

            if (word1 == word2) Console.WriteLine("yes");
            else Console.WriteLine("no");

        }
    }
}