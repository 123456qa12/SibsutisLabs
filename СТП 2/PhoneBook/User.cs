using System;
using System.Text.Json;

namespace MyApp.Models
{
    public class PhoneBookEntry
    {


        private string name;
        private string phoneNumber;

        public PhoneBookEntry(string name, string phoneNumber)
        {
            this.name = name;
            this.phoneNumber = phoneNumber;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        public string getEntry()
        {
            string result = $"{name}, {phoneNumber}";
            return result;
        }
    }
}
