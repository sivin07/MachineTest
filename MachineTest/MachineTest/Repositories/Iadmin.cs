namespace MachineTest.Repositories
{
    public interface Iadmin
    {
        void AddNewCustomer(string name, AccountStatus accountType, string mobileNumber, string emailId);
        void UpdateCustomer(int accountNumber, string name, string mobileNumber, string emailId);
        void DeleteCustomer(int accountNumber);
        void SearchCustomer(int accountNumber);
        void DisplayCustomers();
    }
}
