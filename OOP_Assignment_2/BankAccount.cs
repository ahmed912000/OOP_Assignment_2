using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2
{
    public class BankAccount
    {
        public string AccountNumber { get; private set; }
        public double Balance { get; private set; }

        public double[] balances = new double[2];
        public double this[int i]
        {
            get => balances[i];
            set
            {
                if (value >= 0)
                {
                    balances[i] = value;
                }
                else
                {
                    Console.WriteLine("Balance cannot be negative.");
                }
            }
        }
        public void Deposit(double amount)
        {
            if(amount > 0)
            {
                Balance += amount;
            }
            else
            {
                Console.WriteLine("Deposit failed: invalid amount.");
            }
        }
        public void Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Withdraw failed: not enough balance.");
            }
        }
        public bool HasSufficientFunds(double amount) 
        {
            if(Balance>= amount)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void TransferTo(BankAccount target, double amount)
        {
            if (HasSufficientFunds(amount))
            {
                Withdraw(amount);
                target.Deposit(amount);
            }
            else
            {
                Console.WriteLine("Transfer failed: insufficient funds.");
            }
        }
        public void DisplayAccount()
        {
            Console.WriteLine($"the account number is: {AccountNumber} the available balance is: {Balance}");
        }
    }
}
