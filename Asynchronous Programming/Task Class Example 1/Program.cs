using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_Class_Example_1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Task<int> resultTask = PerformAsyncOperation();


            Console.WriteLine("Doing some other work ....");

            int result = await resultTask;

            Console.WriteLine($"Result: {result}");

        }

        static async Task<int> PerformAsyncOperation()
        {
            await Task.Delay(5000);

            return 42;
        }
    }
}
