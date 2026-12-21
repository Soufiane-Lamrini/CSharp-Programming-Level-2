using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Task_Class_Example_2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            Console.WriteLine("Started tasks ...");
            Task task1 = DownloadAndPrintAsync("https://httpbin.org/html");
            Console.WriteLine("Task 1 started ...");

            Task task2 = DownloadAndPrintAsync("https://jsonplaceholder.typicode.com/posts");
            Console.WriteLine("Task 2 started ...");

            Task task3 = DownloadAndPrintAsync("https://httpbingo.org/html");
            Console.WriteLine("Task 3 started ...");

            await Task.WhenAll(task1, task2, task3);

            Console.WriteLine("All tasks are finished");
            Console.ReadKey();

        }

        static async Task DownloadAndPrintAsync(string url)
        {
            string content;

            using(WebClient client = new WebClient())
            {
                await Task.Delay(100);

                content = await  client.DownloadStringTaskAsync(url);
            }

            Console.WriteLine($"{url} {content.Length} charactere downloaded");
        }
    }
}
