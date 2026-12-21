using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Task_Class_With_Call_back_Event_Example
{
    internal class Program
    {

        // ------------------------------------------------------------
        // 1) La "valise" de données : elle transporte les informations
        //    envoyées à ceux qui reçoivent l'event.
        //    Elle hérite de EventArgs (convention des events en .NET).
        // ------------------------------------------------------------
        public class CustomEventsArgs : EventArgs
        {
            // { get; } = lecture seule : on remplit les valeurs dans le constructeur
            public int parameter1 { get; }
            public string parameter2 { get; }

            public CustomEventsArgs(int parameter1, string parameter2)
            {
                this.parameter1 = parameter1;
                this.parameter2 = parameter2;
            }
        }

        // ------------------------------------------------------------
        // 2) Le delegate : il fixe la FORME des méthodes qui peuvent
        //    s'abonner (void, avec un sender et un CustomEventsArgs).
        // ------------------------------------------------------------
        public delegate void CallBackEventHandler(object sender, CustomEventsArgs args);

        // ------------------------------------------------------------
        // 3) L'event : le "canal d'information". Les méthodes qui
        //    s'abonnent avec += seront appelées quand on le déclenche.
        // ------------------------------------------------------------
        public static event CallBackEventHandler CallBackEvent;

        // Main est "async Task" pour pouvoir utiliser await
        static async Task Main()
        {
            // Étape 1 : s'ABONNER (+=) AVANT de lancer la tâche.
            // Piège : si on s'abonne après l'appel de PerformAsyncOperation,
            // la tâche reçoit une liste d'abonnés vide et ne notifie personne.
            CallBackEvent += OnCallBackReceived;

            // Étape 2 : lancer la tâche en lui passant l'event (le callback).
            // La tâche démarre immédiatement, sans Start().
            // Elle s'arrête au premier await et rend la main à Main.
            Task performTask = PerformAsyncOperation(CallBackEvent);

            // Étape 3 : Main n'est pas bloqué, il continue pendant que la tâche attend
            Console.WriteLine("Doing some other work ...");

            // Étape 4 : attendre la fin de la tâche SANS bloquer le thread
            await performTask;

            // Étape 5 : on arrive ici seulement quand la tâche est terminée
            Console.WriteLine("Done!");

            Console.ReadKey();
        }

        // ------------------------------------------------------------
        // 4) La tâche asynchrone : elle reçoit le callback en paramètre
        //    et l'appelle quand elle a fini son travail.
        // ------------------------------------------------------------
        static async Task PerformAsyncOperation(CallBackEventHandler callBackEvent)
        {
            // Simule un travail long (1 seconde) sans bloquer le thread
            // (Thread.Sleep, lui, bloquerait le thread)
            await Task.Delay(1000);

            // On prépare les données à envoyer avec la notification
            CustomEventsArgs eventsArgs = new CustomEventsArgs(42, "Hello from event");

            // On DÉCLENCHE l'event (raise / fire).
            // "?." : n'appelle que si au moins une méthode est abonnée.
            // Sans abonné, callBackEvent vaut null et Invoke lèverait
            // une NullReferenceException.
            // null = sender (personne en particulier envoie l'event ici)
            callBackEvent?.Invoke(null, eventsArgs);
        }

        // ------------------------------------------------------------
        // 5) Le handler : la méthode qui REÇOIT la notification.
        //    Sa signature doit correspondre à celle du delegate.
        // ------------------------------------------------------------
        static void OnCallBackReceived(object sender, CustomEventsArgs e)
        {
            Console.WriteLine($"Event Received: Parameter 1: {e.parameter1} Parameter 2: {e.parameter2}");
        }

    }
}