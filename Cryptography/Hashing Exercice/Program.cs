using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hashing_Exercice
{
    internal class Program
    {
        static Dictionary<string, string> logInfo = new Dictionary<string, string>();

        static public string ComputeHash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        static void Register(string username, string password)
        {
            logInfo.Add(username, ComputeHash(password));
        }

        static bool Login(string username, string password)
        {
            string hashPassword = ComputeHash(password);

            foreach (var key in logInfo.Keys)
            {
                if (key == username)
                {
                    if (logInfo[key] ==  hashPassword)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        static void Main(string[] args)
        {
            string data = "Mohammed";
            string hashData = ComputeHash(data);

            Console.WriteLine($"Original: {data}");
            Console.WriteLine($"hashed: {hashData}");
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.WriteLine("_____________________________");
            data = "Mohammed";
            hashData = ComputeHash(data);

            Console.WriteLine($"Original: {data}");
            Console.WriteLine($"hashed: {hashData}");
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.WriteLine("_____________________________");

            data = "mohammed";
            hashData = ComputeHash(data);

            Console.WriteLine($"Original: {data}");
            Console.WriteLine($"hashed: {hashData}");
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.WriteLine("_____________________________");

            StringBuilder sb = new StringBuilder(1000);
            for (int i = 0; i < 1000; i++)
            {
                sb.Append("a");
            }
            data = sb.ToString();

            hashData = ComputeHash(data);

            Console.WriteLine($"Original: {data}");
            Console.WriteLine($"hashed: {hashData}");
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.WriteLine("_____________________________");

            data = "";

            hashData = ComputeHash(data);          
            Console.WriteLine($"Original: {data}");
            Console.WriteLine($"hashed: {hashData}");
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.WriteLine("_____________________________");

            Register("ali", "1234");
            Console.WriteLine(Login("ali", "1234"));    // ?
            Console.WriteLine(Login("ali", "12345"));   // ?
            Console.WriteLine(Login("sara", "1234"));   // ?

            data = "Transfer 100 to Ali";
            hashData = ComputeHash(data);
            Console.WriteLine($"Original: {data}");
            Console.WriteLine($"hashed: {hashData}");
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.WriteLine("_____________________________");

            data = "Transfer 900 to Ali";
            hashData = ComputeHash(data);
            Console.WriteLine($"Original: {data}");
            Console.WriteLine($"hashed: {hashData}");
            Console.WriteLine($"Hashed Data LENGTH: {hashData.Length}");
            Console.WriteLine("_____________________________");


        }
    }
}
