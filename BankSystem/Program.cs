using BankSystem.Data;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BankContext();

            context.Database.EnsureCreated();

            Console.WriteLine("Database Ready");
        }
    }
}