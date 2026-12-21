using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExString_Builder
{
    internal class Program
    {
        static public string CuncatunationString()
        {
            string result = "";
            for(int i =0; i<99999; i++)
            {
                result = result + i.ToString() + ",";
            }
            return result;
        }

        static public string CuncatunationStringBuilder()
        {
            string result = "";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 99999; i++)
            {
               sb.Append(i.ToString() + ",");
            }

            return result = sb.ToString();
        }

        static string Repeat(string text, int times)
        {
            string result = "";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < times; i++)
            {
                sb.Append(text);
            }

            result = sb.ToString();
            return result;
        }
        static void Main(string[] args)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            string result1 = CuncatunationString();
            stopwatch.Stop();
            Console.WriteLine("Duree with string: " + stopwatch.ElapsedMilliseconds);
            Console.WriteLine("result 1 length: " + result1.Length.ToString());

            Stopwatch stopwatch1 = Stopwatch.StartNew();
            string result2 = CuncatunationStringBuilder();
            stopwatch1.Stop();
            Console.WriteLine("Duree with string builder: " + stopwatch1.ElapsedMilliseconds);
            Console.WriteLine("result 2 length: " + result2.Length.ToString());

            Console.ReadKey();

            StringBuilder sb = new StringBuilder("Pen, Book, Bag");

            sb.Append(", Cup");
            Console.WriteLine(sb.ToString());
            sb.Insert(0, "Items: ");
            Console.WriteLine(sb.ToString());
            sb.Replace("Book", "Notebook");
            Console.WriteLine(sb.ToString());
            sb.Remove(20, 5);
            Console.WriteLine(sb.ToString());

            string s1 = Repeat("ab", 3);
            Console.WriteLine(s1);
            string s2 = Repeat("-", 20);
            Console.WriteLine(s2);
        }
    }
}
