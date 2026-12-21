using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ParallelInvoke
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Method 1 using lambda function");
            Parallel.Invoke(
                () => Console.WriteLine($"Action 1 on thread {Task.CurrentId}"),
                () => Console.WriteLine($"Action 2 on thread {Task.CurrentId}"),
                () => Console.WriteLine($"Action 3 on thread {Task.CurrentId}")
                );

            Console.ReadKey();

            Console.WriteLine("Method 2 using lambda function");
            Parallel.Invoke(Function1, Function2, Function3);
            
            Console.ReadKey();
        }

        static void Function1()
        {
            Console.WriteLine("Function 1 is starting.");
            Task.Delay(1000).Wait(); // Simulating work
            Console.WriteLine("Function 1 is completed.");
        }


        static void Function2()
        {
            Console.WriteLine("Function 2 is starting.");
            Task.Delay(1000).Wait(); // Simulating work
            Console.WriteLine("Function 2 is completed.");
        }


        static void Function3()
        {
            Console.WriteLine("Function 3 is starting.");
            Task.Delay(1000).Wait(); // Simulating work
            Console.WriteLine("Function 3 is completed.");
        }
    }
}
