using System;
using DayNumberExample; // 👈 important — imports the namespace from Operator.cs

namespace DayNumberExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an object of the Operator class
            Operator obj = new Operator();

            // Call the method to check the day
            obj.CheckDay();

            // Pause the console
            Console.ReadKey();
        }
    }
}
