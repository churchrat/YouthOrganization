using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YouthOrganisation
{
    public class Student : Youth
    {
        private string university;
        private string faculty;
        private string vocation;

        public Student(string name, string address, DateTime dateOfBirth,
                       string university, string faculty, string vocation)
            : base(name, address, dateOfBirth)
        {
            this.University = university;
            this.Faculty = faculty;
            this.Vocation = vocation;
        }

        public string University
        {
            get { return university; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("University cannot be null or whitespace.");
                university = value;
            }
        }

        public string Faculty
        {
            get { return faculty; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Faculty cannot be null.");
                faculty = value;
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

        public override void Info()
        {
            Console.WriteLine($"Student Name: {Name}\n" +
                $"Address: {Address}\n" +
                $"Date of Birth: {DateOfBirth.ToShortDateString()}\n" +
                $"University: {University}\n" +
                $"Faculty: {Faculty}\n" +
                $"Vocation: {Vocation}");
        }
    }
}
