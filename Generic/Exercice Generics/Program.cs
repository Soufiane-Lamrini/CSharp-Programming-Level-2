using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    public class clsUtility
    {
        static public void swap<T>(ref T a, ref T b)
        {
            T c;
            c= a;
            a= b; 
            b= c;
        }

        static public void PrintArray<T>(T[] table)
        {
            Console.WriteLine(string.Join(", ", table));
        }
    }

    public class clsBox<T>
    {
        private T _value;

        public clsBox(T value)
        {
            _value = value;
        }

        public T GetContent()
        {
            return _value;
        }
        public void SetContent(T value)
        {
            _value = value;
        }

        public void Reset()
        {
            _value = default(T);
        }
        public string Describe()
        {
            return $"Box<{typeof(T).Name}> contains: {_value}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 5, b = 10;
            clsUtility.swap(ref a, ref b);
            Console.WriteLine($"a = {a}, b = {b}");

            string x = "Hello", y = "World";
            clsUtility.swap<string>(ref x, ref y);     // ici, on précise le type
            Console.WriteLine($"x = {x}, y = {y}");

            clsUtility.PrintArray(new int[] { 1, 2, 3 });
            clsUtility.PrintArray(new string[] { "Ali", "Sara" });
            clsUtility.PrintArray(new double[] { 1.5, 2.5 });


            var intBox = new clsBox<int>(42);
            intBox.SetContent(100);
            Console.WriteLine(intBox.GetContent());
            Console.WriteLine(intBox.Describe());

            var strBox = new clsBox<string>("hello");
            Console.WriteLine(strBox.Describe());

            strBox.Reset();
            Console.WriteLine(strBox.GetContent() ?? "(null)");
            intBox.Reset();
            Console.WriteLine(intBox.GetContent());

           

        }
    }
}
