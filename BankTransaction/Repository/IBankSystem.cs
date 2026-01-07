using BankTransaction.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTransaction.Repository
{
    public interface IBankSystem
    {

        void AddCustomer();
        void EditCustomer(string AccountNumber);
        void DeleteCustomer(string AccountNumber);
        void ActivateCustomer(string accountNumber);
        void SearchCustomerByAccountNumber(string AccountNumber);
        void ListAllCustomers();
    }
}
