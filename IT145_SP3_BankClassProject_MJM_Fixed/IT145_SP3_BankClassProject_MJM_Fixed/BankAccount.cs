/*
Program: BankAccount
Purpose: Store bank account informatiob in an object
Author: Thomas Shampney
Date: 1/25/26
*/

using IT145_SP3_BankClassProject;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace IT145_SP3_BankClassProject
{
    internal class BankAccount
    {
        private string accountName;
        private Person owner;
        private decimal balance; // Use decimal for money values to avoid rounding issues. MJM

        public BankAccount(string accountName, Person owner)
        {
            if (string.IsNullOrWhiteSpace(accountName))
                throw new ArgumentException("Account name required.");

            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            this.accountName = accountName.Trim(); // Trim account name so duplicates are checked consistently. MJM
            this.owner = owner;
            this.balance = 0.0m; 
        }

        public string AccountName
        {
            get { return accountName; }
        }

        public Person Owner
        {
            get { return owner; }
        }

        public decimal Balance 
        {
            get { return balance; }
        }

        public bool Deposit(decimal amount) 
        {
            if (amount <= 0)
                return false;

            balance += amount;
            return true;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > balance)
                return false;

            balance -= amount;
            return true;
        }

        public override string ToString()
        {
            return accountName;
        }
    }
}
