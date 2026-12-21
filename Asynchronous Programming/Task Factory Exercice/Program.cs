using System;
using System.Threading;
using System.Threading.Tasks;

namespace Task_Factory_Exercice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaskFactory taskFactory = new TaskFactory();

            Task task1 = taskFactory.StartNew(() =>
            {
                Console.WriteLine("Download Started");

                Thread.Sleep(1000);
            });

            Task task2 = task1.ContinueWith(task =>
            {
                Console.WriteLine("Download completed successfully");

            }, TaskContinuationOptions.OnlyOnRanToCompletion);

            task2.Wait();

            Console.WriteLine("All tasks completed");
        }
    }
}