using System;
using AgeCategoryExample; // 👈 imports the namespace from Operator.cs

namespace AgeCategoryExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create object of Operator class
            Operator obj = new Operator();

            // Call the method to determine age category
            obj.DetermineAgeCategory();

            // Pause console so user can see the output
            Console.ReadKey();
        }
    }
}
