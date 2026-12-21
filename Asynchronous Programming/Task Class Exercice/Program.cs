using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Task_Class_Exercice
{
    internal class Program
    {
        // ------------------------------------------------------------
        // Simule un travail qui ATTEND (réseau, base de données...)
        // async  : autorise l'utilisation de await dans la méthode
        // Task   : la méthode ne retourne pas de valeur (comme void)
        // Async  : suffixe conseillé pour les méthodes asynchrones
        // ------------------------------------------------------------
        static async Task DownloadSimulatedAsync(string name, int seconds)
        {
            Console.WriteLine($"{name}: debut");

            // await : la méthode se met en PAUSE ici et libère le thread
            // (Thread.Sleep, lui, bloquerait le thread)
            await Task.Delay(seconds * 1000);

            Console.WriteLine($"{name}: terminees");
        }

        // ------------------------------------------------------------
        // VERSION 1 : on démarre TOUTES les tâches, puis on attend
        // Les attentes se chevauchent => durée = la plus longue (≈ 3 s)
        // ------------------------------------------------------------
        static async Task Version1Async()
        {
            Console.WriteLine("=== Version 1 : tout démarrer, puis tout attendre ===");
            Stopwatch sw = Stopwatch.StartNew();

            // Appeler la méthode démarre déjà la tâche (pas de Start() comme avec Thread)
            Task taskA = DownloadSimulatedAsync("A", 3);
            Task taskB = DownloadSimulatedAsync("B", 1);
            Task taskC = DownloadSimulatedAsync("C", 2);

            // Équivalent asynchrone de t1.Join(); t2.Join(); t3.Join()
            // mais SANS bloquer le thread
            await Task.WhenAll(taskA, taskB, taskC);

            sw.Stop();
            Console.WriteLine($"Durée version 1 : {sw.ElapsedMilliseconds} ms (≈ 3000)");
        }

        // ------------------------------------------------------------
        // VERSION 2 : on attend chaque tâche TOUT DE SUITE
        // Chaque tâche attend la fin de la précédente => durée = somme (≈ 6 s)
        // C'est le même piège que Start() suivi de Join() dans une boucle
        // ------------------------------------------------------------
        static async Task Version2Async()
        {
            Console.WriteLine("=== Version 2 : await tout de suite après chaque appel ===");
            Stopwatch sw = Stopwatch.StartNew();

            // WhenAll est inutile pour UNE seule tâche : on écrit simplement await
            await DownloadSimulatedAsync("A", 3);
            await DownloadSimulatedAsync("B", 1);
            await DownloadSimulatedAsync("C", 2);

            sw.Stop();
            Console.WriteLine($"Durée version 2 : {sw.ElapsedMilliseconds} ms (≈ 6000)");
        }

        // Main doit être "async Task" pour pouvoir utiliser await
        static async Task Main()
        {
            await Version1Async();
            Console.WriteLine();
            await Version2Async();

            Console.ReadKey();
        }
    }
}