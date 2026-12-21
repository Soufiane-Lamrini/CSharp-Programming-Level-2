using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mini_ORM
{

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ColumnAttribute: Attribute
    { 
        public string Name { get; }

        public ColumnAttribute(string name) { Name = name; }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class IgnoreAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class CommandAttribute : Attribute
    {
        public string Name { get;}

        public string Description { get; set; }

        public CommandAttribute(string name) { Name = name; }
    }

    public class clsProduct
    {
        [Column("product_id")]
        public int ID { get; set; }
        [Column("product_name")]
        public string Name { get; set; }
        [Column("price")]
        public decimal Price {  get; set; }
        [Ignore]
        public string InternalNote { get; set; }

        public string Barcode {  get; set; }
    }

    public class clsProductService 
    {
        [Command("add", Description = "Add a product")]
        public string Add(string name, decimal price)
        {
            return $"Product {name} added";
        }
        [Command("discount", Description = "Computes a discount")]
        public decimal Discount(decimal percent)
        {
            return 100 - percent;
        }

        public void Helper()
        {

        }
    }
    internal class Program
    {
        static Dictionary<string, object> ToDictionary(object obj)
        {
            var dict = new Dictionary<string, object>();

            foreach (var property in obj.GetType().GetProperties())
            {
                // 1. si [Ignore] est présent : passer à la propriété suivante (continue)
                var ignored = property.GetCustomAttribute<IgnoreAttribute>();

                if(ignored == null)
                {
                    var column = property.GetCustomAttribute<ColumnAttribute>();
                    if(column != null)
                    {
                        dict.Add(column.Name, property.GetValue(obj));
                    }
                    else
                    {
                        dict.Add(property.Name, property.GetValue(obj));
                    }
                }
                
            }

            return dict;
        }

        static object FromDictionary(Type type, Dictionary<string, object> row)
        {
            object obj = Activator.CreateInstance(type);

            foreach (var property in type.GetProperties())
            {
                if (property.GetCustomAttribute<IgnoreAttribute>() != null)
                    continue;

                string key = property.GetCustomAttribute<ColumnAttribute>()?.Name ?? property.Name;

                if (!row.ContainsKey(key))
                    continue;

                object value = row[key];

                if (value == null || value == DBNull.Value)
                    continue;

                object converted = Convert.ChangeType(value, property.PropertyType);
                property.SetValue(obj, converted);
            }

            return obj;
        }

        static void ListCommands(Type type)
        {
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                var command = method.GetCustomAttribute<CommandAttribute>();

                if (command == null)
                    continue;                       // pas de [Command] : on saute (Helper)

                // paramètres : "String name, Decimal price"
                string parameters = string.Join(", ",
                    method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));

                Console.WriteLine($"{command.Name} - {command.Description} ({parameters})");
            }

        }

        static object Run(object target, string commandName, object[] args)
        {
            foreach (var method in target.GetType().GetMethods())
            {
                var command = method.GetCustomAttribute<CommandAttribute>();

                if (command != null && command.Name == commandName)
                    return method.Invoke(target, args);   // trouvée : on exécute et on sort
            }

            Console.WriteLine("Unknown command");
            return null;
        }

        static void Main(string[] args)
        {
            var p = new clsProduct { ID = 1, Name = "Pen", Price = 2.5m, InternalNote = "secret", Barcode = null };
            var dict = ToDictionary(p);
            foreach (var item in dict)
                Console.WriteLine($"{item.Key} = {item.Value}");
        }
    }
}
