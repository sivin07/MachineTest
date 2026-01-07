using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace MachineTest.Model
{
    //class Customer
    public class Customer
    {
        public int AccountNumber { get; set; }
        public string CustName { get; set; }
        public float  Balance { get; set; }
        public float MinBalance { get; set; }
        public string EmailId { get; set; }
        public string PhoneNumber { get; set; }

    
        public string Email { get; set; }
        public float  AtmPin { get; set; }

        //using enum for account status(savings or current)
        public AccountStatus AccountStatus { get; set; }



        //paramerterized constructor

        public Customer(int _accountNumber, string _custName, float _balance, 
            float _minBalance, string _emailId, string _phoneNumber, string _email,
            float _atmPin)
        {
            AccountNumber = _accountNumber;
            CustName = _custName;
            Balance = _balance;
            MinBalance = _minBalance;
            EmailId = _emailId;
            PhoneNumber = _phoneNumber;
            Email =_email;
            AtmPin = _atmPin;
        }
       



    }
}
