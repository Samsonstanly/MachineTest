using BankTransaction.Model;
using BankTransaction.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTransaction.Repository
{
    public class CustomerCrud : IBankSystem
    {
        // Dictionary to store customers
        private Dictionary<string , Customer> customers = new();

        // Random to generate random Accountnumbers and ATMPIN
        private Random random = new Random();
        private string GenerateAccountNo()
        {
            string acc;
            do
            {
                acc =  random.Next(100000000,900000000).ToString();
            }while (customers.ContainsKey(acc));
            return acc;
        }

        private string GenerateAtmPin()
        {
            return random.Next(1000,9000).ToString();
        }

        // Add customer
        public void AddCustomer()
        {
            Customer customer = new Customer();

            customer.AccountNumber = GenerateAccountNo();
            customer.AtmPin = GenerateAtmPin();
            customer.Name = CustomerValidation.GetValidCustomerName();
            customer.AccountType = CustomerValidation.GetValidAccountType();
            customer.Balance = CustomerValidation.GetValidAmount("Enter Initial Balance: ");
            customer.MinimumBalance = CustomerValidation.GetValidAmount("Enter Minimum Balance: ");


            // Mobile validation
            while (true)
            {
                Console.Write("Enter Mobile Number (10 digits): ");
                string mobile = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(mobile) && CustomerValidation.validateMobile(mobile))
                {
                    customer.MobileNumber = mobile;
                    break;
                }
                Console.WriteLine("Invalid Mobile Number! Must be 10 digits.");
            }

            // Email validation
            while (true)
            {
                Console.Write("Enter Email Id: ");
                string email = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(email) && CustomerValidation.validateEmail(email))
                {
                    customer.EmailId = email;
                    break;
                }
                Console.WriteLine("Invalid Email format!");
            }

            customers.Add(customer.AccountNumber, customer);

            Console.WriteLine($"\nCustomer added successfully!\nAccount Number: {customer.AccountNumber}\nATM PIN: {customer.AtmPin}\n");
        }
        
        // Edit customer details
        public void EditCustomer(string accountNumber)
        {
            if (customers.ContainsKey(accountNumber))
            {
                Customer customer = customers[accountNumber];
                if (!customer.IsActive)
                {
                    Console.WriteLine("Customer is inactive.\n");
                    return;
                }

                // Update mobile
                while (true)
                {
                    Console.Write("Enter new Mobile Number (10 digits): ");
                    string mobile = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(mobile) && CustomerValidation.validateMobile(mobile))
                    {
                        customer.MobileNumber = mobile;
                        break;
                    }
                    Console.WriteLine("Invalid Mobile Number! Must be 10 digits.");
                }

                // Update email
                while (true)
                {
                    Console.Write("Enter new Email Id: ");
                    string email = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(email) && CustomerValidation.validateEmail(email))
                    {
                        customer.EmailId = email;
                        break;
                    }
                    Console.WriteLine("Invalid Email format!");
                }

                Console.WriteLine("Customer details updated successfully!\n");
            }
            else
            {
                Console.WriteLine("Account not found!\n");
            }
        }

        // Delete Customer or Deactivate customer account
        public void DeleteCustomer(string accountNumber)
        {
            if (customers.ContainsKey(accountNumber))
            {
                Customer customer = customers[accountNumber];

                if (!customer.IsActive)
                {
                    Console.WriteLine("Customer is already deactivated.\n");
                    return;
                }

                customer.IsActive = false;  
                Console.WriteLine("Customer account deactivated successfully.\n");
            }
            else
            {
                Console.WriteLine("Account number not found!\n");
            }
        }

        // Activate the deactivated customer accounts
        public void ActivateCustomer(string accountNumber)
        {
            if (customers.ContainsKey(accountNumber))
            {
                Customer customer = customers[accountNumber];

                if (customer.IsActive)
                {
                    Console.WriteLine("Customer account is already active.\n");
                    return;
                }

                customer.IsActive = true;   
                Console.WriteLine("Customer account activated successfully.\n");
            }
            else
            {
                Console.WriteLine("Account number not found!\n");
            }
        }


        // List all customers
        public void ListAllCustomers()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.\n");
                return;
            }

            Console.WriteLine("All Customers:\n");
            foreach (var customer in customers.Values)
            {
                Console.WriteLine(customer);
            }
            Console.WriteLine();
        }

        // Search customer by account number
        public void SearchCustomerByAccountNumber(string accountNumber)
        {
            if (customers.ContainsKey(accountNumber))
            {
                Console.WriteLine("\nCustomer Details:");
                Console.WriteLine(customers[accountNumber] + "\n");
            }
            else
            {
                Console.WriteLine("Account number not found!\n");
            }
        }
    }
}
