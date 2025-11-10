using System;

namespace ExceptionHandlingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Operation op = new Operation();

            Console.WriteLine("Choose an option:");
            Console.WriteLine("1. Convert input to integer");
            Console.WriteLine("2. Password validation");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    op.ConvertToInteger();
                    break;

                case "2":
                    op.PasswordCheck();
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

            Console.WriteLine("\nProgram finished running.");
        }
    }
}
