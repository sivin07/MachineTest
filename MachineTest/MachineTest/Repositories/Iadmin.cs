using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineTest.Repositories
{

    //using interface  for hiding the complex implementation
    public interface Iadmin
    {
        void AddNewCustomer(string name, AccountStatus accountType, string mobileNumber, string emailId);
        void UpdateCustomer(int accountNumber, string name, string mobileNumber, string emailId);
        void DeleteCustomer(int accountNumber);
        void SearchCustomer(int accountNumber);

        void DisplayCustomers();
    }

}
