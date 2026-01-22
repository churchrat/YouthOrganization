using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace YouthOrganisation
{
    public class Worker : Youth
    {
        private string company;
        private string vocation;
        private string position;

        public Worker(string name, string address, DateTime dateOfBirth,string company, string vocation, string position) : base(name, address, dateOfBirth)
        {
            this.Company = company;
            this.Vocation = vocation;
            this.Position = position;
        }

        public string Company
        {
            get { return company; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Company cannot be null.");
                company = value;
            }
        }

        public string Vocation
        {
            get { return vocation; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Vocation cannot be null.");
                vocation = value;
            }
        }

        public string Position
        {
            get { return position; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Position cannot be null.");
                position = value;
            }
        }

        public override void Info()
        {
            Console.WriteLine($"Worker Name: {Name}\n" +
                $"Address: {Address}\n" +
                $"Date of Birth: {DateOfBirth.ToShortDateString()}\n" +
                $"Company: {Company}\n" +
                $"Vocation: {Vocation}\n" +
                $"Position: {Position}");
        }
    }
}
