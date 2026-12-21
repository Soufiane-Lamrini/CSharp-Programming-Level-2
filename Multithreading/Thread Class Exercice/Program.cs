using System;
using System.Collections.Generic;
using System.Threading;

namespace Thread_Class_Exercice
{
    internal class Program
    {

        static void PrintLetters()
        {
            for (int i = 65; i <= 69; i++)
            {
                Console.WriteLine("Thread: " + (char)i);
                Thread.Sleep(500);
            }
        }

        static void Greet(string name, int times)
        {
            for (int i = 1; i <= times; i++)
            {
                Console.WriteLine($"Bonjour: {name}: {i}");
                Thread.Sleep(300);
            }
        }
        
        static void Main(string[] args)
        {

            Thread t = new Thread(PrintLetters);
            t.Start();                             

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Main: " + i);
                Thread.Sleep(500);
            }

            // Join : le main attend ici la fin de t, sinon "Terminé" pourrait
            // s'afficher alors que le thread travaille encore
            t.Join();

            Console.WriteLine("Terminé");
            //Partie2:

            string[] names = { "Ali", "Sara", "Omar" };
            List<Thread> threads = new List<Thread>();

            // 1) Créer ET démarrer tous les threads, SANS attendre
            foreach (string name in names)
            {
                Thread t1 = new Thread(() => Greet(name, 3));
                threads.Add(t);          // on garde le thread pour le Join plus tard
                t1.Start();
            }

            // 2) Seulement APRÈS : attendre chacun d'eux
            foreach (Thread t1 in threads)
            {
                t1.Join();
            }

            Console.WriteLine("Tous les threads ont terminé");
        }
    }
}
