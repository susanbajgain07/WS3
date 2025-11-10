using System;

namespace LoopOperationsApp
{
    public class LoopOperations
    {
        public void SumUsingForLoop()
        {
            Console.Write("Enter a number (N): ");
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine("Sum from 1 to " + N + " = " + sum);
        }

        public void WhileLoopDemo()
        {
            int i = 1;
            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue;
                }
                if (i == 15)
                    break;
                Console.WriteLine(i);
                i++;
            }
        }

        public void SumArrayUsingForEach()
        {
            int[] numbers = { 5, 10, 15, 20, 25 };
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            Console.WriteLine("Sum of array elements = " + sum);
        }
    }
}
