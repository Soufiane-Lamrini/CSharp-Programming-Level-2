using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Grouped_exercise
{
    internal class Program
    {

        public class  CustomEventsArgs : EventArgs
        { 
            public int ID { get; }
            public int result {  get; }

            public CustomEventsArgs(int ID, int result)
            {
                this.ID = ID;
                this.result = result;
            }
        }

        public delegate void CallBackEventHandler(object sender, CustomEventsArgs e);

        public static event CallBackEventHandler CallBackEvent;


        public static int Total;
        public static Object obj = new Object();
        static async Task Main(string[] args)
        {
            CallBackEvent += OnCalculeComplet;
            Stopwatch timer = Stopwatch.StartNew();

            Task t1 = RunAndNotifyAsync(1, CallBackEvent);
            Task t2 = RunAndNotifyAsync(2, CallBackEvent);
            Task t3 = RunAndNotifyAsync(3, CallBackEvent);


            Console.WriteLine("Main continue");

            await Task.WhenAll(t1, t2, t3);
            timer.Stop();
            Console.WriteLine($"Total: {Total}, Dure: {timer.ElapsedMilliseconds} ms");
        }

        static async Task RunAndNotifyAsync(int id, CallBackEventHandler callBack)
        {
            int result;
            Task<int> task = Task.Run(() => HeavyCompute(id));

            result = await task;

            CustomEventsArgs eventArgs = new CustomEventsArgs(id, result);

            callBack?.Invoke(null, eventArgs);
        }

        static void OnCalculeComplet(object sender, CustomEventsArgs eventArgs)
        {
            Console.WriteLine($"Tâche {eventArgs.ID} terminée, résultat = {eventArgs.result}");

            lock(obj)
            {
                Total += eventArgs.result;
            }
        }
        static int HeavyCompute(int id)
        {
            Console.WriteLine($"Calcul {id} : début");
            Thread.Sleep(1000 * id);
            Console.WriteLine($"Calcul {id} : fin");

            return id * 10;
        }
    }
}
