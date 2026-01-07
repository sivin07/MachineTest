using System;
using System.Collections.Generic;
using MachineTest.Model;
using MachineTest.Utilities;

namespace MachineTest.Repositories
{
    public class AdminCrud : Iadmin
    {
        // container for storing customers
        private Dictionary<int, Customer> customers;

        // constructor
        public AdminCrud()
        {
            customers = new Dictionary<int, Customer>();
        }

        // ADD NEW CUSTOMER
        public void AddNewCustomer(string name, AccountStatus accountType, string mobileNumber, string emailId)
        {
            // auto-generate values
            int accountNumber = IdGenerator.GenerateAccountNumber();
            int atmPin = IdGenerator.GenerateAtmPin();

            // default balances
            float balance = 0;
            float minBalance = 0;

            // create customer object
            Customer customer = new Customer(
                accountNumber,
                name,
                balance,
                minBalance,
                emailId,
                mobileNumber,
                emailId,
                atmPin
            );

            customer.AccountStatus = accountType;

            // store customer
            customers.Add(accountNumber, customer);

            //Console.WriteLine("Customer added successfully!");
            //Console.WriteLine("Account Number : " + accountNumber);
            //Console.WriteLine("ATM PIN  : " + atmPin);
        }

        // DISPLAY ALL CUSTOMERS
        public void DisplayCustomers()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers available.");
                return;
            }

            foreach (var item in customers)
            {
                Customer customer = item.Value;
                Console.WriteLine("Account Number : " + customer.AccountNumber);
                Console.WriteLine("Name : " + customer.CustName);
                Console.WriteLine("Account Type : " + customer.AccountStatus);
                Console.WriteLine("Balance: " + customer.Balance);
            }
        }

        


        // DISPLAY ALL CUSTOMERS
        //Delete customer
        public void DeleteCustomer(int accountNumber)
        {
            if (customers.ContainsKey(accountNumber))
            {
                customers.Remove(accountNumber);
                Console.WriteLine("Customer deleted successfully!");
            }
            else
            {
                Console.WriteLine("Account number not found..!!!");
            }
        }




        // SEARCH CUSTOMER
        public void SearchCustomer(int accountNumber)
        {
            throw new NotImplementedException();
        }

        // UPDATE CUSTOMER
        public void UpdateCustomer(int accountNumber, string name, string mobileNumber, string emailId)
        {
            throw new NotImplementedException();
        }
    }
}
