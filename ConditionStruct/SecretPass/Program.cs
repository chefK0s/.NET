namespace SecretPass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string secret_password = "s3cr3t!P@ssw0rd"; 
            Console.Write("Enter password: ");
            string password = Console.ReadLine()!;
            if (password == secret_password) Console.WriteLine("Welcome");
            else Console.WriteLine("Wrong password!"); 
        }
    }
}