using MachineTest.Repositories;

namespace MachineTest
{
    public enum AccountStatus
    {
        Savings,
        Current
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            AdminCrud admin = new AdminCrud();

            while (true)
            {
                Console.WriteLine("\n------------- Welcome to Bank Management System -----------");
                Console.WriteLine("1. Add New Customer");
                Console.WriteLine("2. Display Customers");
                Console.WriteLine("3. Update Customer");
                Console.WriteLine("4. Delete Customer");
                Console.WriteLine("5. Search Customer");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Customer Name: ");
                        string name = Console.ReadLine();

                        Console.WriteLine("Select Account Type:");
                        Console.WriteLine("1. Savings");
                        Console.WriteLine("2. Current");
                        int accChoice = int.Parse(Console.ReadLine());
                        AccountStatus accType = (AccountStatus)(accChoice - 1);

                        Console.Write("Enter Mobile Number: ");
                        string mobile = Console.ReadLine();

                        Console.Write("Enter Email ID: ");
                        string email = Console.ReadLine();

                        admin.AddNewCustomer(name, accType, mobile, email);
                        Console.WriteLine("Customer added successfully!");
                        break;

                    case "2":
                        admin.DisplayCustomers();
                        break;

                    case "3":
                        Console.Write("Enter Account Number: ");
                        int updAcc = int.Parse(Console.ReadLine());

                        Console.Write("Enter New Name: ");
                        string newName = Console.ReadLine();

                        Console.Write("Enter New Mobile: ");
                        string newMobile = Console.ReadLine();

                        Console.Write("Enter New Email: ");
                        string newEmail = Console.ReadLine();

                        admin.UpdateCustomer(updAcc, newName, newMobile, newEmail);
                        break;

                    case "4":
                        Console.Write("Enter Account Number: ");
                        int delAcc = int.Parse(Console.ReadLine());
                        admin.DeleteCustomer(delAcc);
                        break;

                    case "5":
                        Console.Write("Enter Account Number: ");
                        int searchAcc = int.Parse(Console.ReadLine());
                        admin.SearchCustomer(searchAcc);
                        break;

                    case "6":
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
