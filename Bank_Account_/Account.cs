using System.ComponentModel.Design;

//Namespace Declaration
// Use a different namespace to avoid conflicts with the main program
namespace Bank_Account_Useage
{
    //Dataset Class - Account Representation 
    public class Account 
    {
        //Properties (Attributes) 
        private string accountName = "Default Account";
        private decimal accountBalance = 0.0000000000m;
        private string accountNumber = "0123456789";

        // Constructor 
        //    Default values provided for all parameters
        public Account(string accountName = "Default Account", decimal accountBalance = 0.0m, string accountNumber = "0123456789")
        {
            this.accountName = accountName;
            this.accountBalance = accountBalance;
            this.AccountNumber = accountNumber;
        }

        //Getters and Setters (Accessors and Mutators)

        // Account Name Property with restrictions
        //   Ensures account name is at least 10 characters long,
        public string AccountName // Restritions on AccountName property
        {
            set
            {
                while (value.Length < 10)
                {
                    value += "*";
                }
                this.accountName = value;
            }
        }

        // Account Balance Property with restrictions
        //    Ensures balance is read-only from outside the class
        public decimal AccountBalance 
        {
            get
            { 
                return this.accountBalance; 
            }
        }

        // Account Number Property with restrictions 
        //     Ensures account number is always 10 characters long,
        //     padding with leading zeros or trimming as necessary
        public string AccountNumber // Restritions on AccountNumber property
        {

            set
            {
                while (value.Length < 10)
                {
                    value = "0" + value;
                } 
                if (value.Length > 10)
                {
                    value = value.Substring(0, 10); //Function that trims the string to 10 characters
                }
               
                this.accountNumber = value;

            }
        }


        //ACTIONS (METHODS)

        // Credit Method - Deposits money into the account
        public void Credit(decimal amount)
        { //If the deposited amount is negative, do nothing
            if (amount < 0.0m)
            {
                return;
            }
            this.accountBalance += amount;
        }
        // Debit Method - Withdraws money from the account
        public void Debit(decimal amount)
        {
            if (amount < 0.0m || this.accountBalance - amount < 0.0m)
            {
                return;
            }

            this.accountBalance -= amount;
        }
        // ToString Override - Provides a string representation of the account
        public override string ToString()
        {
            return $"Account Name: {this.accountName}\nAccount Number: {this.accountNumber}\nAccount Balance: {this.accountBalance:C2}";
        }
    }
}