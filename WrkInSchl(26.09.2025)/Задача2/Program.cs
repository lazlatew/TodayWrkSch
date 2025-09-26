namespace ExmpOfBankAcc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person FirstPerson = new Person();
            FirstPerson.Name = "Dimitar Zlatew";
            FirstPerson.Age = 16;
            FirstPerson.IntroduceYourself();

            BankAccount account1 = new BankAccount();
            BankAccount account2 = new BankAccount();
            BankAccount account3 = new BankAccount();

            account1.int = 380;
            account2 ID = 460;
            FirstPerson.AddBankAccount(account1);
            FirstPerson.AddBankAccount(account2);
            FirstPerson.AddBankAccount(account3);

            
        } 
    }
}
