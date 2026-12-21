using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiche_étudiants
{
    internal class Program
    {
        static void DisplayStudent(string name, int? age, float? grade)
        {
            Console.WriteLine("Nom :" + name);

            if (age.HasValue)
                Console.WriteLine("Age : " + age.ToString());
            else
                Console.WriteLine("non renseigné.");

            if (grade.HasValue)
                Console.WriteLine("grade: "+ grade.ToString());
            else
                Console.WriteLine("pas encore saisie.");

            Console.WriteLine();
        }

        static void DisplayGrade(string name, float? grade)
        {
            Console.WriteLine("Nom :" + name);

            Console.WriteLine("Note : " + (grade ?? 0));

            Console.WriteLine();
        }

        static void DisplayAge(string name, int? age)
        {
            Console.WriteLine("Nom :" + name);
            Console.WriteLine($"Age : {age?.ToString() ?? "?"}");

            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("___________Partie 1:___________");

            DisplayStudent("Ahmed", 20, 15.5f);
            DisplayStudent("Sara", null, 12f);
            DisplayStudent("Youssef", 19, null);

            Console.WriteLine("___________Partie 2:___________");

            DisplayGrade("Ahmed", 15.5f);
            DisplayGrade("Sara", 12f);
            DisplayGrade("Youssef", null);

            Console.WriteLine("___________Partie 3:___________");

            DisplayAge("Ahmed", 20);
            DisplayAge("Sara", null);
            DisplayAge("Youssef", 19);

            Console.WriteLine("___________Partie 4:___________");

            int? age = null;
            if (age.HasValue)
            {
                Console.WriteLine(age.Value);
            }
            else
                Console.WriteLine("age est null");

            Console.WriteLine($"Age:  {age?.ToString() ?? "null"}");
            if(age.GetValueOrDefault() == 0)
            {
                Console.WriteLine("Age est null");
            }
            else
            {
                Console.WriteLine(age.Value);
            }
            
        }
    }
}
