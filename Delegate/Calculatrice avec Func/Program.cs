using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculatrice_avec_Func
{

    public class OperationRunner
    {
        private Func<int, int, int> _Operation;

        public OperationRunner(Func<int, int, int> Operation)
            { _Operation = Operation; }

        public int Run(int a, int b)
        {
            return _Operation(a, b);
        }
    }


    internal class Program
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        public static int Max(int a, int b)
        {
            return a > b ? a : b;
        }

        static void Main(string[] args)
        {

            OperationRunner adder = new OperationRunner(Add);
            OperationRunner multiplier = new OperationRunner(Multiply);
            OperationRunner maxFinder = new OperationRunner(Max);

            Console.WriteLine(adder.Run(5, 3));        // doit afficher 8
            Console.WriteLine(multiplier.Run(5, 3));   // doit afficher 15
            Console.WriteLine(maxFinder.Run(5, 3));    // doit afficher 5
        }
    }
}
