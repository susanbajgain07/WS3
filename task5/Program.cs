using System;

namespace LoopOperationsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            LoopOperations obj = new LoopOperations();
            obj.SumUsingForLoop();
            obj.WhileLoopDemo();
            obj.SumArrayUsingForEach();
            Console.ReadLine();
        }
    }
}