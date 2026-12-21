using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Thread_Class_Example
{
    internal class Program
    {

        static void Method1(string threadName)
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{threadName} Method1 :{i}");
                Thread.Sleep(1000);
            }
        }

        static void Method2(string threadName)
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{threadName} Method2 :{i}");
                Thread.Sleep(1000);
            }
        }

        static void Main(string[] args)
        {

            Thread thread = new Thread(() => Method1("thread 1"));
            Thread thread1 = new Thread(() => Method2("thread 2"));

            thread.Start();

            thread1.Start();

            thread.Join();
            thread1.Join();


            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Main :{i}");
                Thread.Sleep(1000);
            }

            Console.ReadKey();
        }
    }
}
