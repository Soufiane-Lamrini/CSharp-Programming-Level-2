using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Task_Factory_Class_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            TaskFactory taskFactory = new TaskFactory(token, 
                TaskCreationOptions.AttachedToParent,
                TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);

            Task task1 = taskFactory.StartNew(() =>
            {
                Console.WriteLine("Task 1 is running");
                // Simulate some work
                Thread.Sleep(2000);
                Console.WriteLine("Task 1 completed");
            });

            Task task2 = taskFactory.StartNew(() =>
            {
                Console.WriteLine("Task 2 is running");
                // Simulate some work
                Thread.Sleep(1000);
                Console.WriteLine("Task 2 completed");
            });


            try
            {
                // Wait for both tasks to complete
                Task.WaitAll(task1, task2);
                Console.WriteLine("All tasks completed.");
            }
            catch (AggregateException ae)
            {
                // Handle exceptions if any task throws
                foreach (var e in ae.InnerExceptions)
                    Console.WriteLine($"Exception: {e.Message}");
            }


            // Dispose of the CancellationTokenSource
            cts.Dispose();
        }
    }
}
