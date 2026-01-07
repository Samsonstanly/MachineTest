using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BankTransaction.Utilities
{
    internal class CustomerValidation
    {

        public static string GetValidCustomerName()
        {
            while (true)
            {
                Console.Write("Enter Customer Name: ");
                string input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input) && Regex.IsMatch(input, @"^[A-Za-z][A-Za-z ]+$"))
                    return input;

                Console.WriteLine("Invalid name. Only letters, spaces, '-' and ''' are allowed, and it cannot be empty.");
            }
        }

        // Validation for AccountType
        public static string GetValidAccountType()
        {
            while (true)
            {
                Console.Write("Enter Account Type (Savings/Current): ");
                string input = Console.ReadLine()?.Trim();
                if (input != null && (input.Equals("Savings", StringComparison.OrdinalIgnoreCase) || input.Equals("Current", StringComparison.OrdinalIgnoreCase)))
                    return input;
                Console.WriteLine("Invalid Account Type. Please enter 'Savings' or 'Current'.");
            }
        }


        // Validation for the entering amount
        public static double GetValidAmount(string amount)
        {
            while(true)
            {
                Console.Write(amount);
                string input = Console.ReadLine();
                if(double.TryParse(input, out double value) && value >= 0)
                    return value;

                Console.WriteLine("Please enter a valid number!");
            }
        }
        
         // Validation for Mobile
        public static bool validateMobile(string mobile)
        {
            return Regex.IsMatch(mobile, @"^\d{10}$");
        }

        // Validation for Email
        public static bool validateEmail(string email)
        {
            return Regex.IsMatch(email, @"^[\w]+@[\w]+\.\w{2,}$");
        }
    }
}
