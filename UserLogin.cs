using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalprojectNEW
{
    public class UserLogin
    {
        //Fields
        private string firstName;
        private string lastName;
        private string memberId;

        // Properties
        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public string MemberId
        {
            get { return memberId; }
            set { memberId = value; }
        }

        // Constructor
        public UserLogin(string fstName, string lstName, string mmberId)
        {
            FirstName = fstName;
            LastName = lstName;
            MemberId = mmberId;
        }

        // Method
        public void DisplayUser()
        {
            Console.WriteLine($"User: {FirstName} {LastName} | ID: {MemberId}");

        }
    }
}
