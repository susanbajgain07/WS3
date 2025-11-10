using System;

namespace NullExample
{
    public class Operator
    {
        public void PerformNullChecks()
        {
            // Step 1: Declare a string variable and assign null
            string username = null;

            // Step 2: Use the Ternary Operator (? :) to check null
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Step 3: Perform the same null checking using the Null-Coalescing Operator (??)
            Console.WriteLine(username ?? "Username is not available");

            // Step 4: Use the Null-Coalescing Assignment Operator (??=)
            username ??= "DefaultUser";

            // Step 5: Print the updated value
            Console.WriteLine("Updated username: " + username);
        }
    }
}
