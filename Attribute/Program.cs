#define TRACE_MODE


using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;


namespace Attribute
{
    [Serializable]
    class clsAccount
    {
        public string AccountNumber;
        public string OwnerName;
        [NonSerialized]
        public string Password;


        [Obsolete("Utilise PrintInfo()"/*, true*/)]
        public void ShowInfo()
        {
            PrintInfo();
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Account: {AccountNumber} | Owner: {OwnerName} | Password: {Password ?? "(null)"}");
        }

    }
    internal class Program
    {
        [Conditional("TRACE_MODE")]
        public static void Log(string message)
        {
            Console.WriteLine("[Trace]: " + message);
        }
        static void Main(string[] args)
        {
            Log("Création du compte");
            var acc = new clsAccount { AccountNumber = "A100", OwnerName = "Ali", Password = "secret" };

            acc.ShowInfo();


            Log("Serialization");

            var bf = new BinaryFormatter();
            using (var fs = new FileStream("account.bin", FileMode.Create))
                bf.Serialize(fs, acc);

            clsAccount copy;
            using (var fs = new FileStream("account.bin", FileMode.Open))
                copy = (clsAccount)bf.Deserialize(fs);

            copy.PrintInfo();
        }

    }

}
