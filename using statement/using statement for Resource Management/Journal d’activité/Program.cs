using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Journal_d_activité
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Partie 1:
            //using (StreamWriter sw = new StreamWriter("journal.txt"))
            //{
            //    sw.WriteLine("Le résultat du tirage est totalement aléatoire.");
            //    sw.WriteLine("La mutation génétique est un phénomène aléatoire.");
            //    sw.WriteLine("L’aléatoire domine lorsque l'échantillon est trop petit.");


            //}

            //using (StreamReader sr = new StreamReader("journal.txt"))
            //{
            //    string line;
            //    while ((line = sr.ReadLine()) != null)
            //    {
            //        Console.WriteLine(line);
            //    }
            //}

            ////Partie 2:
            //ActivityLog log = new ActivityLog("activity.txt");
            //log.Write("Démarrage");

            //log.Dispose();   // affiche "ActivityLog libéré"
            //log.Dispose();   // ne fait rien (idempotent)

            //log.Write("Test");   // doit lever ObjectDisposedException


            //using (ActivityLog log1 = new ActivityLog("activity.txt"))
            //{
            //    log1.Write("Démarrage");
            //    log1.Write("Traitement en cours");
            //}   // ← "ActivityLog libéré" doit s'afficher ici


            //Console.WriteLine("Après le bloc");

            //try
            //{
            //    using (ActivityLog log = new ActivityLog("activity.txt"))
            //    {
            //        log.Write("Avant l'erreur");
            //        throw new Exception("Erreur simulée");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Erreur attrapée : " + ex.Message);
            //}

            //using (Resource a = new Resource("A"))
            //{
            //    using (Resource b = new Resource("B"))
            //    {
            //        Console.WriteLine("Travail en cours...");
            //    }
            //}

         
        }
    }
}
