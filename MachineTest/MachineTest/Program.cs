
using MachineTest.Model;
using MachineTest.Repositories;

namespace MachineTest
{

    //declaring enum for account status 
    //savings and current account

    public enum AccountStatus
    {
        Savings,  //saving account
        Current, //current account

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            AdminCrud admin = new AdminCrud();
            while (true)
            {
            
                Console.WriteLine("-------------Welcome to Bank Management System-----------");
                Console.WriteLine("ADMIN MENU");
                Console.WriteLine("1.Add New Customer");
                Console.WriteLine("2.Display Customer");
                Console.WriteLine("3.Update Customer");
                Console.WriteLine("4.Delete Customer");
                Console.WriteLine("5.Search Customer");
                Console.WriteLine("6.Exit");
                Console.WriteLine("Enter your choice:");
                string choice = Console.ReadLine();

                switch(choice)
                {
                    #region 1.add new customer
                    case "1":

                        Console.WriteLine("Adding new customer...");
                        //taking input from user for customer name
                        Console.WriteLine("Enter Customer Name:");
                        string name = Console.ReadLine();


                        //taking input  from user for account number
                        Console.WriteLine("Select account type:");
                        Console.WriteLine("1. Savings");
                        Console.WriteLine("2. Current");
                        int accountChoice = int.Parse(Console.ReadLine());
                        AccountStatus accountType = (AccountStatus)(accountChoice - 1);

                        //taking input from user for mobile numberr 
                        Console.WriteLine("Enter valid Mobile Number");
                        string mobileNumber = Console.ReadLine();

                        //taking input from user for email id
                        Console.WriteLine("Enter valid Email Id");
                        string emailId = Console.ReadLine();


                        Console.WriteLine("Total customers = " + customers.Count);


                        //call add new customer method

                        break;
                    #endregion
                    case "2":
                        admin.DisplayCustomers();
                        break;


                        //call display customer method
                        break;
                    case "3":
                        //call update customer method
                        break;
                    case "4":
                        //call delete customer method
                        break;
                    case "5":
                        //call search customer method
                        break;
                    case "6":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

            }
              
        }
    }
}
