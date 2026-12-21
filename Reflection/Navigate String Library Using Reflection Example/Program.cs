using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Navigate_String_Library_Using_Reflection_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Assembly mscorlib = typeof(string).Assembly;

            Type stringType = mscorlib.GetType("System.String");

            if (stringType != null)
            {
                Console.WriteLine("Methods of the System.String Class:\n");

                var stringMethods = stringType.GetMethods(BindingFlags.Public | BindingFlags.Instance).OrderBy(
                    method => method.Name);

                foreach (var method in stringMethods)
                {
                    Console.WriteLine($"\t{method.ReturnType} " +
                        $"{method.Name}({GetParameterList(method.GetParameters())})");
                }
            }
            else
            {
                Console.WriteLine("System.String type not found.");
            }


            Console.ReadKey();

        }

        static string GetParameterList(ParameterInfo[] parameters)
        {
            return string.Join(", ", parameters.Select(parameter => $"{parameter.ParameterType} {parameter.Name}"));
        }
    }
}
