using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Special_Comments
{
    /// <summary>
    /// Represents a simple bank account.
    /// </summary>
    public class clsBankAccount
    {
        /// <summary>
        /// Gets the current balance. It can only be changed through
        /// <see cref="Deposit"/> and <see cref="Withdraw"/>.
        /// </summary>
        public decimal Balance { get; private set; }

        /// <summary>
        /// Adds the specified amount to the balance. Does nothing if the amount is not positive.
        /// </summary>
        /// <param name="amount">The amount to deposit. Must be greater than 0.</param>
        public void Deposit(decimal amount)
        {
            if (amount > 0) Balance += amount;
        }

        /// <summary>
        /// Subtracts the specified amount from the balance.
        /// </summary>
        /// <param name="amount">The amount to withdraw. Must be greater than 0 and not exceed the balance.</param>
        /// <returns>
        /// <c>true</c> if the withdrawal was done; <c>false</c> if the amount is not positive
        /// or is greater than the balance (the balance is then unchanged).
        /// </returns>
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance) return false;
            Balance -= amount;
            return true;
        }

        /// <summary>
        /// Calculates the simple interest on the current balance (not compounded).
        /// </summary>
        /// <param name="rate">The yearly rate as a fraction, for example 0.05 for 5%.</param>
        /// <param name="years">The number of years.</param>
        /// <returns>The interest amount: Balance × rate × years.</returns>
        public decimal GetInterest(decimal rate, int years)
        {
            return Balance * rate * years;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            clsBankAccount account = new clsBankAccount();
            account.Deposit(500);

            
        }
    }
}
