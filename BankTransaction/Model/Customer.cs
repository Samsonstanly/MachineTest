using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTransaction.Model
{
    public class Customer
    {
        //Declaring variables
        public string AccountNumber { get; set; }
        public string Name { get; set; }
        public string AccountType { get; set; }
        public double Balance { get; set; }
        public double MinimumBalance { get; set; }
        public string MobileNumber { get; set; }
        public string EmailId { get; set; }
        public string AtmPin { get; set; }
        public bool IsActive { get; set; } = true;


        //Constructor
        public Customer()
        {
            
        }


        //parameterized constructor
        public Customer(string accountNumber, string customerName, string accountType, double balance, double minimumBalance, string mobileNumber, string emailId, string atmPin)
        {
            AccountNumber = accountNumber;
            Name = customerName;
            AccountType = accountType;
            Balance = balance;
            MinimumBalance = minimumBalance;
            MobileNumber = mobileNumber;
            EmailId = emailId;
            AtmPin = atmPin;
        }
        
    }
}
