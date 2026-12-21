using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Builder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int iteration = 200000;

            Stopwatch stopwatch2 = Stopwatch.StartNew();
            ConcatenateStringsBuilder(iteration);
            stopwatch2.Stop();
            Console.WriteLine("Duree using string builder: " + stopwatch2.ElapsedMilliseconds);

            Stopwatch stopwatch = Stopwatch.StartNew();
            ConcatenateStrings(iteration);
            stopwatch.Stop();
            Console.WriteLine("Duree using string: " + stopwatch.ElapsedMilliseconds);

          
        }

        static void ConcatenateStrings(int iteration)
        {
            string result = "";

            for (int i=0; i<iteration;i++)
            {
                result += "a";
            }
        }

        static void ConcatenateStringsBuilder(int iteration)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < iteration; i++)
            {
                sb.Append("a");
            }

            string result = sb.ToString();
        }
    }


}
