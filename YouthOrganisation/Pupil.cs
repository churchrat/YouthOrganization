using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YouthOrganisation
{
    public class Pupil : Youth
    {
        private string schoolName;
        public Pupil(string name, string address, DateTime dateOfBirth, string schoolName) : base(name, address, dateOfBirth)
        {
            this.SchoolName = schoolName;
        }
        public string SchoolName
        {
            get { return schoolName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("SchoolName cannot be null.");
                schoolName = value;
            }
        }
        public override void Info()
        {
            Console.WriteLine($"Pupil Name: {Name}\n" +
                $"Address: {Address}\n" +
                $"Date of Birth: {DateOfBirth.ToShortDateString()}\n" +
                $"School Name: {SchoolName}");
        }
    }
}
