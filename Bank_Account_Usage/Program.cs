using Bank_Account_Useage;

namespace Bank_Account_Usage
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Account myAccount = new Account("Holiday Savings", 500, "27836539119289128187273210"); // Create an account with a custom name
            Console.WriteLine("Account Overview");
            Console.WriteLine(myAccount.ToString()); // Display initial account details

            myAccount.Debit(150.75m); // Debit money
            Console.WriteLine($"\nAfter debiting $150.75: {myAccount.AccountBalance}");

            myAccount.Debit(510.18m); // Debit money
            Console.WriteLine($"\nAfter debiting $510.18: {myAccount.AccountBalance}");

            myAccount.Debit(-510.18m); // Debit money
            Console.WriteLine($"\nAfter debiting $510.18: {myAccount.AccountBalance}");
            // Invalid debit, balance should remain unchanged - I need to change that.

            myAccount.Credit(-1000.00m); // Debit money
            Console.WriteLine($"\nAfter debiting $510.18: {myAccount.AccountBalance}");
        }
    }
}
