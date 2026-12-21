using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace NotificationCenter
{

    public class NotificationCenter
    { 
        public delegate void NotifyAction(string message);

        private NotifyAction _action;

        public NotificationCenter(NotifyAction notify) {
            _action = notify;
        }

        public void Send(string message)
        {
            this._action(message);
        }

    }

   
    internal class Program
    {

        public static void SendBySMS(string message)
        {
            Console.WriteLine("SMS: " + message);
        }

        public static void SendByPush(string message)
        {
            Console.WriteLine("Push: " + message);
        }
        static void Main(string[] args)
        {


            NotificationCenter smsNotifier = new NotificationCenter(SendBySMS);
            NotificationCenter pushNotifier = new NotificationCenter(SendByPush);

            smsNotifier.Send("Votre commande a été expédiée.");
            pushNotifier.Send("Votre commande a été expédiée.");
        }
    }
}
