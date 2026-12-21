using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Tasks.Run
{
    internal class Program
    {

        static void HeavyWork(string name)
        {
            Console.WriteLine($"{name} : début");
            Thread.Sleep(2000);
            Console.WriteLine($"{name} : fin");
        }

        static async Task Main()
        {
            Stopwatch sw = Stopwatch.StartNew();

            Task t1 = Task.Run(() => HeavyWork("T1"));
            Task t2 = Task.Run(() => HeavyWork("T2"));

            Console.WriteLine("Main continue");

            await Task.WhenAll(t1, t2);
            Console.WriteLine($"Total : {sw.ElapsedMilliseconds} ms");
        }
    }
}
