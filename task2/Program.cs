using System;
using NullExample; // 👈 Import the namespace that contains Operator.cs

namespace NullExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 6: Create object of Operator class
            Operator obj = new Operator();

            // Call the PerformNullChecks() method
            obj.PerformNullChecks();

            // Optional: Keep the console window open
            Console.ReadKey();
        }
    }
}
