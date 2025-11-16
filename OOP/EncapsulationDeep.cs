// Encapsulation — Very Deep
// Explains access modifiers, properties, validation, and information hiding.
using System;

namespace CSharpVeryDeep.OOP
{
    public class EncapsulationDeep
    {
        public void Run()
        {
            Console.WriteLine("-- Encapsulation Demo --");

            var account = new BankAccount(1000);
            account.Deposit(500);
            try
            {
                account.Withdraw(2000); // will throw
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
            Console.WriteLine($"Balance: {account.Balance}");
        }
    }

    public class BankAccount
    {
        // private field - hidden from outside
        private decimal _balance;

        // public read-only property
        public decimal Balance => _balance;

        public BankAccount(decimal initial)
        {
            if (initial < 0) throw new ArgumentException("Initial balance cannot be negative");
            _balance = initial;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive");
            _balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > _balance) throw new InvalidOperationException("Insufficient balance");
            _balance -= amount;
        }
    }
}
