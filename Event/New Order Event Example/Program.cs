using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace New_Order_Event_Example
{

    public class OrderEventArgs { 

        public int OrderID { get; }
        public int OrderTotalPrice { get; }
        public string ClientEmail { get; }

        public OrderEventArgs(int orderID, int orderTotalPrice, string clientEmail)
        {
            OrderID = orderID;
            OrderTotalPrice = orderTotalPrice;
            ClientEmail = clientEmail;
        }
    }

    public class Order { 
        
        public event EventHandler<OrderEventArgs> OnOrderCreated;

        public void Create(int orderID, int orderTotalPrice, string clientEmail)
        {
            Console.WriteLine(("New Order Created; now will notify everyone by raising the event.\n"));

            if(OnOrderCreated != null) 
                OnOrderCreated(this, new OrderEventArgs(orderID, orderTotalPrice, clientEmail));
        }

    }

    public class EmailService
    {

        public void Subscribe(Order order)
        {
            order.OnOrderCreated += HandleNewOrder;
        }

        public void Unsubscribe(Order order)
        {
            order.OnOrderCreated -= HandleNewOrder;
        }
        public void HandleNewOrder(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"----------------Email Service------------------");
            Console.WriteLine($"Email Service Object Recieved a new order event");
            Console.WriteLine($"Order ID: {e.OrderID}");
            Console.WriteLine($"Order Price: {e.OrderTotalPrice}");
            Console.WriteLine($"Email: {e.ClientEmail}");
            Console.WriteLine($"\nSend an Email");
            Console.WriteLine($"-----------------------------------------------");
            // write the code to send email
            Console.WriteLine();
        }
    }

    public class SMSService
    {

        public void Subscribe(Order order)
        {
            order.OnOrderCreated += HandleNewOrder;
        }

        public void Unsubscribe(Order order)
        {
            order.OnOrderCreated -= HandleNewOrder;
        }
        public void HandleNewOrder(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"----------------SMS Service------------------");
            Console.WriteLine($"SMS Service Object Recieved a new order event");
            Console.WriteLine($"Order ID: {e.OrderID}");
            Console.WriteLine($"Order Price: {e.OrderTotalPrice}");
            Console.WriteLine($"Email: {e.ClientEmail}");
            Console.WriteLine($"\nSend an Email");
            Console.WriteLine($"-----------------------------------------------");
            // write the code to send email
            Console.WriteLine();
        }

    }

    public class ShippingService
    {

        public void Subscribe(Order order)
        {
            order.OnOrderCreated += HandleNewOrder;
        }

        public void Unsubscribe(Order order)
        {
            order.OnOrderCreated -= HandleNewOrder;
        }
        public void HandleNewOrder(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"----------------Shipping Service------------------");
            Console.WriteLine($"Shipping Service Object Recieved a new order event");
            Console.WriteLine($"Order ID: {e.OrderID}");
            Console.WriteLine($"Order Price: {e.OrderTotalPrice}");
            Console.WriteLine($"Email: {e.ClientEmail}");
            Console.WriteLine($"\nSend an Email");
            Console.WriteLine($"-----------------------------------------------");
            // write the code to send email
            Console.WriteLine();
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Order newOrder = new Order();

            EmailService emailService = new EmailService();
            SMSService smsService = new SMSService();
            ShippingService shippingService = new ShippingService();

            smsService.Subscribe(newOrder);
            emailService.Subscribe(newOrder);
            shippingService.Subscribe(newOrder);

            newOrder.Create(10, 200400, "soufianelamrini55@gmail.com");

            emailService.Unsubscribe(newOrder);

            newOrder.Create(30, 1000, "soufianelamrini55@gmail.com");



        }
    }
}
