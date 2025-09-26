using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ExmpOfBankAcc
{
    internal class Person
    {
        private string name;
        private int age;
        public String Name
        { 
            get { return name; }
            set { name = value; }
        }
        public int Age
        { 
            get { return age; }
            set { age = value; }
        }
        public void IntroduceYourself()
        {
            Console.WriteLine($"Hello! I am {name} and I am {age} years old.");
        }

        private List<BankAccount> accounts =
        new List<BankAccount>();
        public List<BankAccount> Accounts
        {
            get { return accounts; }
            set { accounts = value; }
        }

        public decimal GetBalance()
        {
            return accounts.Sum(a => a.Balance);
        }
        
        public void AddBankAccount(BankAccount account)
        {
            accounts.Add(account);
        }
    }
}
