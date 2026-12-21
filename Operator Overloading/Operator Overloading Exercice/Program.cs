using System;

namespace Operator_Overloading_Exercice
{
    // Classe IMMUTABLE : une fois créé, un clsMoney ne change jamais.
    // Chaque opérateur retourne un NOUVEL objet.
    public class clsMoney
    {
        // Lecture seule + PUBLIC : le code extérieur peut lire, mais pas modifier
        public decimal Amount { get; }
        public string Currency { get; }

        public clsMoney(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }

        // ------------------------------------------------------------
        // Méthode utilitaire : évite de répéter le test de devise 4 fois
        // ------------------------------------------------------------
        private static void EnsureSameCurrency(clsMoney a, clsMoney b)
        {
            if (a.Currency != b.Currency)
                throw new InvalidOperationException("Currency must be identical!");
        }

        // ------------------------------------------------------------
        // Opérateurs arithmétiques : retournent un NOUVEL objet
        // ------------------------------------------------------------
        public static clsMoney operator +(clsMoney a, clsMoney b)
        {
            EnsureSameCurrency(a, b);
            return new clsMoney(a.Amount + b.Amount, a.Currency);
        }

        public static clsMoney operator -(clsMoney a, clsMoney b)
        {
            EnsureSameCurrency(a, b);
            return new clsMoney(a.Amount - b.Amount, a.Currency);
        }

        // Opérateur unaire : -a  (un seul paramètre)
        public static clsMoney operator -(clsMoney a)
        {
            return new clsMoney(-a.Amount, a.Currency);
        }

        // ------------------------------------------------------------
        // Comparaison d'égalité : == et != vont TOUJOURS ensemble
        // Devise différente => simplement "pas égaux" (pas d'exception)
        // ------------------------------------------------------------
        public static bool operator ==(clsMoney a, clsMoney b)
        {
            if (ReferenceEquals(a, b)) return true;     // même objet, ou les deux null
            if (a is null || b is null) return false;   // un seul est null
            // "is null" et pas "== null" : sinon on rappelle cet opérateur à l'infini
            return a.Currency == b.Currency && a.Amount == b.Amount;
        }

        public static bool operator !=(clsMoney a, clsMoney b)
        {
            return !(a == b);   // toujours le contraire de ==
        }

        // ------------------------------------------------------------
        // Comparaison d'ordre : < et > vont TOUJOURS ensemble
        // Ici la devise doit être la même, sinon exception
        // ------------------------------------------------------------
        public static bool operator <(clsMoney a, clsMoney b)
        {
            EnsureSameCurrency(a, b);
            return a.Amount < b.Amount;
        }

        public static bool operator >(clsMoney a, clsMoney b)
        {
            EnsureSameCurrency(a, b);
            return a.Amount > b.Amount;
        }

        // ------------------------------------------------------------
        // Conversions
        // ------------------------------------------------------------
        // implicit : automatique, aucune perte (on ajoute juste une devise par défaut)
        public static implicit operator clsMoney(decimal amount)
        {
            return new clsMoney(amount, "MAD");
        }

        // explicit : il faut écrire (decimal)a, car la devise est PERDUE
        public static explicit operator decimal(clsMoney money)
        {
            return money.Amount;
        }

        // ------------------------------------------------------------
        // Quand on surcharge ==, le compilateur demande aussi Equals et GetHashCode
        // ------------------------------------------------------------
        public override bool Equals(object obj)
        {
            return obj is clsMoney other && this == other;
        }

        public override string ToString()
        {
            return $"{Amount} {Currency}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            clsMoney a = new clsMoney(100, "MAD");
            clsMoney b = new clsMoney(50, "MAD");
            clsMoney usd = new clsMoney(10, "USD");

            Console.WriteLine(a + b);     // 150 MAD
            Console.WriteLine(a - b);     // 50 MAD
            Console.WriteLine(-a);        // -100 MAD

            Console.WriteLine(a == b);    // False
            Console.WriteLine(a != b);    // True
            Console.WriteLine(a > b);     // True
            Console.WriteLine(a < b);     // False

            // Devise différente : == donne false, SANS exception
            Console.WriteLine(a == usd);  // False
            Console.WriteLine(a == null); // False (pas de NullReferenceException)

            // a += b  est compilé en  a = a + b  (nouvel objet)
            a += b;
            Console.WriteLine(a);         // 150 MAD

            clsMoney c = 25m;             // conversion implicit decimal -> clsMoney
            Console.WriteLine(c);         // 25 MAD

            decimal d = (decimal)a;       // conversion explicit clsMoney -> decimal
            Console.WriteLine(d);         // 150

            try
            {
                Console.WriteLine(a + usd);   // devises différentes => exception
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message); // Currency must be identical!
            }

            Console.ReadKey();
        }
    }
}