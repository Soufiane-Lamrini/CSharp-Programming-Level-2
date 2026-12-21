using System;
using System.Linq;
using System.Reflection;

namespace Reflection_Example_Dynamically_Create_Objects_and_Invoke_Methods
{
    public class MyClass
    {
        public int property1 { get; set; }
        public string property2 { get; set; }

        public void Method1()
        {
            Console.WriteLine("\tMethod1 is Executed");
        }

        public void Method2(int value1, string value2)
        {
            Console.WriteLine($"\tMethod2 is Executed with parameter: {value1}, {value2}");
        }
    }

    internal class Program
    {
        static string GetParameterList(ParameterInfo[] parameter)
        {
            return string.Join(", ", parameter.Select(parameters => $"{parameters.ParameterType} {parameters.Name}"));
        }
        static void Main(string[] args)
        {
            Type myClassType = typeof(MyClass);

            Console.WriteLine($"Type Name: {myClassType.Name}");
            Console.WriteLine($"Full Name: {myClassType.FullName}");

            Console.WriteLine("\nProperties");
            foreach (var property in myClassType.GetProperties())
            {
                Console.WriteLine($"Property Name: {property.Name}, Type: {property.PropertyType}");
            }

            Console.WriteLine("\nMethods:\n");

            foreach(var method in myClassType.GetMethods())
            {
                Console.WriteLine($"\t{method.ReturnType} {method.Name} {GetParameterList(method.GetParameters())}");
            }

            object myClassInstance = Activator.CreateInstance(myClassType);

            myClassType.GetProperty("property1").SetValue(myClassInstance, 20);
            myClassType.GetProperty("property2").SetValue(myClassInstance, "Soufiane");

            Console.WriteLine("Set value 20 and Soufiane to property1 and property2:");
            int Property1Value = (int)myClassType.GetProperty("property1").GetValue(myClassInstance);
            string Property2Value = (string)myClassType.GetProperty("property2").GetValue(myClassInstance);

            Console.WriteLine("The property1 value:" + Property1Value.ToString());
            Console.WriteLine("The property2 value:" + Property2Value);


            Console.WriteLine("\nExecuting Methods using Reflection: \n");
            myClassType.GetMethod("Method1").Invoke(myClassInstance, null);

            object[] parameters = { 100, "Soufiane Lamrini" };
            myClassType.GetMethod("Method2").Invoke(myClassInstance, parameters);

            Console.ReadKey();
        }
    }
}
