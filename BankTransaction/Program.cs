using BankTransaction.Model;
using BankTransaction.Repository;

namespace BankTransaction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBankSystem bank = new CustomerCrud();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("---- Bank Management System ----\n");
                Console.WriteLine("1. Add New Customer");
                Console.WriteLine("2. Update Customer Details");
                Console.WriteLine("3. Deactivate Customer");  
                Console.WriteLine("4. Activate Customer");
                Console.WriteLine("5. Display All Customers");
                Console.WriteLine("6. Display Customer Details");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        bank.AddCustomer();
                        break;

                    case "2":
                        Console.Write("Enter Account Number: ");
                        bank.EditCustomer(Console.ReadLine());
                        break;

                    case "3":
                        Console.Write("Enter Account Number: ");
                        bank.DeleteCustomer(Console.ReadLine());
                        break;

                    case "4":
                        Console.Write("Enter Account Number: ");
                        bank.ActivateCustomer(Console.ReadLine());
                        break;

                    case "5":
                        bank.ListAllCustomers();
                        break;

                    case "6":
                        Console.Write("Enter Account Number: ");
                        bank.SearchCustomerByAccountNumber(Console.ReadLine());
                        break;

                    case "7":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.\n");
                        break;
                }
            }

            Console.WriteLine("Thank You!!!");
            Console.WriteLine("Press any key to exut...");
            Console.ReadKey();
        }
    }
}
