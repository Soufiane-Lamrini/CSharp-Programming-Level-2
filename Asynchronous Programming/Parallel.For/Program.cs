using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelFor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numberOfIteration = 10;

            Parallel.For(0, numberOfIteration, i =>
            {
                Console.WriteLine($"Executing iteration {i} on thread {Task.CurrentId}");
                Task.Delay(2000).Wait();
            });

            Console.WriteLine("All iterations from example 1 completed");


            Parallel.For(0, numberOfIteration, ProcessIteration);

            Console.WriteLine("All iterations from example 2 completed");

        }

        static void ProcessIteration(int i)
        {
            Console.WriteLine($"Executing iteration {i} on thread {Task.CurrentId}");
            // Simulate some work
            Task.Delay(2000).Wait();
        }
    }
}
