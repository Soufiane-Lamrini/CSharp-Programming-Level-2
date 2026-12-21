using System.Configuration;
using System;


namespace App.config_Examlpe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = ConfigurationManager.AppSettings["ConnectionString"];
            string logLevel = ConfigurationManager.AppSettings["LogLevel"];
            string koko = ConfigurationManager.AppSettings["koko"];

            string MyDbConnection = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
            string DBProvider = ConfigurationManager.ConnectionStrings["MyDbConnection"].ProviderName;
            Console.WriteLine("\nConnectionString = " + connectionString);
            Console.WriteLine("\nlogLevel = " + logLevel);
            Console.WriteLine("\nkoko = " + koko);

            Console.WriteLine("\nMyDbConnection = " + MyDbConnection);
            Console.WriteLine("\nMyDbProvider = " + DBProvider);

            Console.ReadKey();
        }
    }
}
