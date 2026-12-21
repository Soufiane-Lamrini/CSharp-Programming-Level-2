using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Download_3_Web_Pages_using_Multi_Threading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting Threads ...");

            Thread t1 = new Thread(() => DownloadAndPrint("https://www.cnn.com"));
            t1.Start();
            Console.WriteLine("thread 1 started ...");

            Thread t2 = new Thread(() => DownloadAndPrint("https://www.kingsleague.com"));
            t2.Start();
            Console.WriteLine("thread 2 started ...");

            Thread t3 = new Thread(() => DownloadAndPrint("https://www.programmingadvices.com"));
            t3.Start();
            Console.WriteLine("thread 3 started ...");


            t1.Join();
            t2.Join();
            t3.Join();

            Console.WriteLine("\nDonne all threads finished execution");
            Console.ReadKey();
        }

        static void DownloadAndPrint(string url)
        {
            string content;

            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "Mozilla/5.0");

                    Thread.Sleep(100);

                    content = client.DownloadString(url);
                }

                Console.WriteLine($"{url}: {content.Length} characters downloaded");
            }
            catch (WebException ex)
            {
                Console.WriteLine($"Error downloading {url}: {ex.Message}");
            }
        }

    }
}
