namespace MachineTest.Model
{
    public class Customer
    {
        public int AccountNumber { get; set; }
        public string CustName { get; set; }
        public float Balance { get; set; }
        public float MinBalance { get; set; }
        public string EmailId { get; set; }
        public string MobileNumber { get; set; }
        public int AtmPin { get; set; }
        public AccountStatus AccountStatus { get; set; }

        public Customer(
            int accountNumber,
            string custName,
            float balance,
            float minBalance,
            string emailId,
            string mobileNumber,
            string userId,
            int atmPin)
        {
            AccountNumber = accountNumber;
            CustName = custName;
            Balance = balance;
            MinBalance = minBalance;
            EmailId = emailId;
            MobileNumber = mobileNumber;
            AtmPin = atmPin;
        }
    }
}
