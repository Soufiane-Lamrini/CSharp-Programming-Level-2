using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Synchronization_Exercice
{
    internal class Program
    {

        static int counter = 0;
        static int correctRuns = 0;
        static object lockObject = new object();
        static void Main(string[] args)
        {

            for (int i = 0; i < 5; i++) 
            {
                counter = 0;
                Thread t1 = new Thread(Increment);
                Thread t2 = new Thread(Increment);

                Stopwatch sw = Stopwatch.StartNew();      

                t1.Start();
                t2.Start();

                t1.Join();
                t2.Join();

                sw.Stop();


                Console.WriteLine($"Essaie : {i + 1} counter = {counter}  ({sw.ElapsedMilliseconds} ms");

                if (counter == 200000)
                    correctRuns++;
            }

            Console.WriteLine($"{correctRuns} essais sur 5 ont donné exactement 200000");
        }

        static void Increment()
        {
            for (int i = 0; i<100000;i++)
            {
                lock (lockObject)
                {
                    counter++;
                }
            }
        }
    }
}
