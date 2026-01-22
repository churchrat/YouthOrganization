using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YouthOrganisation
{
    public abstract class Youth
    {
        protected string name;
        protected string address;
        protected DateTime dateOfBirth;

        protected Youth(string name, string address, DateTime dateOfBirth)
        {
            this.Name = name;
            this.Address = address;
            this.DateOfBirth = dateOfBirth;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be null.");
                name = value;
            }
        }

        public string Address
        {
            get { return address; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Address cannot be null.");
                address = value;
            }
        }

        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Date of birth cannot be in the future.");
                dateOfBirth = value;
            }
        }

        public abstract void Info();
    }
}
