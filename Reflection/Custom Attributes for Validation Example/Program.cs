using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Custom_Attributes_for_Validation_Example
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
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

    public class Person {

        [Range(18, 99, ErrorMessage ="Age must be beteween 18 and 99")]
        public int Age { get; set; }
        [Range(10, 20, ErrorMessage = "Expirience must be beteween 10 and 20")]
        public int Expirience { get; set; }
        
        public string Name {  get; set; }

    }

    internal class Program
    {
        static bool ValidatePerson(Person person)
        {
            Type type = typeof(Person);

            foreach (var property in type.GetProperties())
            {
                if (Attribute.IsDefined(property, typeof(RangeAttribute)))
                {
                    var rangeproperty = (RangeAttribute)Attribute.GetCustomAttribute(property, typeof(RangeAttribute));
                    int value = (int)property.GetValue(person);
                        
                    if(value > rangeproperty.Max || value < rangeproperty.Min)
                    {
                        Console.WriteLine($"Validation field for property '{property.Name}' " +
                            $": {rangeproperty.ErrorMessage}");
                        return false;
                    }
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            Person person = new Person { Age = 20, Name = "Soufiane Lamrini", Expirience = 14};

            if (ValidatePerson(person))
            {
                Console.WriteLine("Peson is validate");
            } else
            {
                Console.WriteLine("validation failed");
            }
        }
    }
}
