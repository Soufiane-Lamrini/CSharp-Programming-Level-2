
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;


namespace Mini_validateur
{

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class RangeAttribute : Attribute
    {
        public int Min { get; }
        public int Max { get; }

        public string ErrorMessage { get; set; }

        public RangeAttribute(int min, int max)
        {
            Min = min; Max = max;
        }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class RequiredAttribute : Attribute
    {
        public string ErrorMessage { get; set; }
    }
    //Question partie 1: 1=> Parce que si nous voulons le modifier on peut
    //Question partie 1 : 2=> Il oblige l'initialisation de champs lors la creation de l'objet
    public class clsStudent
    {
        //Q3: car custum attribut est applique sauf sur les property pas tous la classe,
        //en plus on est pas ecrire attribut au dessus de la property email
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Range(18, 99, ErrorMessage = "Age must be between 18 and 99.")]
        public int Age { get; set; }

        [Range(0, 20, ErrorMessage = "Grade must be between 0 and 20.")]
        public int Grade { get; set; }

        public string Email { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Name :    {Name}");
            Console.WriteLine($"Age  :    {Age}");
            Console.WriteLine($"Grade:    {Grade}");
            Console.WriteLine($"Email:    {Email}");
        }

    }
    internal class Program
    {
        static List<string> Validate(object obj)
        {
            Type type = obj.GetType();

            List<string> errors = new List<string>();
            foreach (var property in type.GetProperties())
            {

                var range = property.GetCustomAttribute<RangeAttribute>();

                if (range != null && property.PropertyType == typeof(int))
                {
                    int intValue = (int)property.GetValue(obj);

                    if (intValue < range.Min || intValue > range.Max)
                    {
                        errors.Add(range.ErrorMessage                       // 7 : message par défaut
                            ?? $"{property.Name} must be between {range.Min} and {range.Max}.");
                    }
                }

                var requiredProperty = property.GetCustomAttribute<RequiredAttribute>();

                if (requiredProperty != null)
                {
                    object rawValue = property.GetValue(obj);
                    if (rawValue == null || (rawValue is string s && string.IsNullOrWhiteSpace(s)))
                    {
                        errors.Add(requiredProperty.ErrorMessage ?? $"{property.Name} is required.");
                    }

                }
            }
            return errors;
        }

        static void Main(string[] args)
        {

            Type type = typeof(clsStudent);

            Console.WriteLine("type name:" + type.Name);
            Console.WriteLine("type full name:" + type.FullName);
            Console.WriteLine("type is class:" + type.IsClass);

            Console.WriteLine("Properties of the class");
            foreach (var property in type.GetProperties())
            {
                Console.WriteLine($"Property Name: {property.Name}, Type: {property.PropertyType}");

                bool hasAttribute = false;

                if (property.GetCustomAttribute<RequiredAttribute>() != null)
                {
                    Console.WriteLine("\tThis property is required.");
                    hasAttribute = true;
                }
                if (property.GetCustomAttribute<RangeAttribute>() != null)
                {
                    Console.WriteLine("\tThis property is ranged.");
                    hasAttribute = true;
                }
                if (!hasAttribute)
                {
                    Console.WriteLine("\tNo custom attribute.");
                }
            }

            Console.WriteLine("Methods of the Class:\n");

            var methodInfos = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(method => !method.IsSpecialName).OrderBy(
                method => method.Name);

            foreach (var method in methodInfos)
            {
                Console.WriteLine($"\t{method.ReturnType} " +
                    $"{method.Name}({GetParameterList(method.GetParameters())})");
            }

            object valid = new clsStudent { Name = "Soufiane Lamrini", Age = 20, Grade = 10 };
            object invalid = new clsStudent { Name = null, Age = 15, Grade = 25 };

            foreach (var student in new[] { valid, invalid })
            {
                var errors1 = Validate(student);

                if (errors1.Count == 0)
                    Console.WriteLine("Valid");
                else
                    errors1.ForEach(e => Console.WriteLine(e));
            }

            object objInstance = Activator.CreateInstance(type);

            type.GetProperty("Name").SetValue(objInstance, "Sara");
            type.GetProperty("Age").SetValue(objInstance, 22);
            type.GetProperty("Grade").SetValue(objInstance, 17);
            type.GetProperty("Email").SetValue(objInstance, "sara@gmail.com");

            Console.WriteLine("Age: " + type.GetProperty("Age").GetValue(objInstance));

            var errors = Validate(objInstance);

            type.GetMethod("PrintInfo").Invoke(objInstance, null);
            if (errors.Count == 0)
                Console.WriteLine("Valid");
            else
                errors.ForEach(e => Console.WriteLine(e));


            type.GetProperty("Age").SetValue(objInstance, 120);

            errors = Validate(objInstance);

            if (errors.Count == 0)
                Console.WriteLine("Valid");
            else
                errors.ForEach(e => Console.WriteLine(e));

        }

        static string GetParameterList(ParameterInfo[] parameter)
        {
            return string.Join(", ", parameter.Select(parameters => $"{parameters.ParameterType} {parameters.Name}"));
        }

        //Q4: vraiment je ne sais pas
        //Q5: on utilise typeof(clsStudent) lorsque on sait la classe qu'on veut faire a la reflection,
        //par contre on utilise student.GetType() lorsque on ne sait pas la classe de l'objet


       
    }
}

