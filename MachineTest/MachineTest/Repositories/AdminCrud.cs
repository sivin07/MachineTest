using System;
using System.Collections.Generic;
using MachineTest.Model;
using MachineTest.Utilities;

namespace MachineTest.Repositories
{
    public class AdminCrud : Iadmin
    {
        private Dictionary<int, Customer> customers;

        public AdminCrud()
        {
            customers = new Dictionary<int, Customer>();
        }

        public void AddNewCustomer(string name, AccountStatus accountType, string mobileNumber, string emailId)
        {
            int accountNumber = IdGenerator.GenerateAccountNumber();
            int atmPin = IdGenerator.GenerateAtmPin();

            Customer customer = new Customer(
                accountNumber,
                name,
                0,
                0,
                emailId,
                mobileNumber,
                emailId,
                atmPin
            );

            customer.AccountStatus = accountType;
            customers.Add(accountNumber, customer);

            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"ATM PIN: {atmPin}");
        }

        public void DisplayCustomers()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (var cust in customers.Values)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Account No: " + cust.AccountNumber);
                Console.WriteLine("Name: " + cust.CustName);
                Console.WriteLine("Account Type: " + cust.AccountStatus);
                Console.WriteLine("Balance: " + cust.Balance);
            }
        }

        public void DeleteCustomer(int accountNumber)
        {
            if (customers.Remove(accountNumber))
                Console.WriteLine("Customer deleted successfully.");
            else
                Console.WriteLine("Account not found.");
        }

        public void SearchCustomer(int accountNumber)
        {
            if (customers.ContainsKey(accountNumber))
            {
                Customer c = customers[accountNumber];
                Console.WriteLine("Name: " + c.CustName);
                Console.WriteLine("Mobile: " + c.MobileNumber);
                Console.WriteLine("Email: " + c.EmailId);
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }

        public void UpdateCustomer(int accountNumber, string name, string mobileNumber, string emailId)
        {
            if (customers.ContainsKey(accountNumber))
            {
                customers[accountNumber].CustName = name;
                customers[accountNumber].MobileNumber = mobileNumber;
                customers[accountNumber].EmailId = emailId;
                Console.WriteLine("Customer updated successfully.");
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }
    }
}
