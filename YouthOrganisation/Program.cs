using System;
using System.Collections.Generic;

namespace YouthOrganisation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Youth> youths = new List<Youth>();

            string name;
            string address;
            DateTime dob;
            while (true)
            {
                try
                {
                    Console.WriteLine("=======================================================");
                    Console.WriteLine("Add new (1) Pupil, (2) Student, (3) Worker, or (0) Exit:");
                    string choice = Console.ReadLine();
                    if (choice == "0")
                        break;
                    Console.WriteLine("=======================================================");
                    switch (choice)
                    {
                        case "1":

                            Console.Write("Name: ");
                            name = Console.ReadLine();
                            Console.Write("Address: ");
                            address = Console.ReadLine();
                            Console.Write("Date of Birth (yyyy-MM-dd): ");
                            dob = DateTime.Parse(Console.ReadLine());
                            Console.Write("School Name: ");
                            string schoolName = Console.ReadLine();
                            youths.Add(new Pupil(name, address, dob, schoolName));
                            break;
                        case "2":
                            Console.Write("Name: ");
                            name = Console.ReadLine();
                            Console.Write("Address: ");
                            address = Console.ReadLine();
                            Console.Write("Date of Birth (yyyy-MM-dd): ");
                            dob = DateTime.Parse(Console.ReadLine());
                            Console.Write("University: ");
                            string university = Console.ReadLine();
                            Console.Write("Faculty: ");
                            string faculty = Console.ReadLine();
                            Console.Write("Vocation: ");
                            string vocationStudent = Console.ReadLine();
                            youths.Add(new Student(name, address, dob, university, faculty, vocationStudent));
                            break;
                        case "3":
                            Console.Write("Name: ");
                            name = Console.ReadLine();
                            Console.Write("Address: ");
                            address = Console.ReadLine();
                            Console.Write("Date of Birth (yyyy-MM-dd): ");
                            dob = DateTime.Parse(Console.ReadLine());
                            Console.Write("Company: ");
                            string company = Console.ReadLine();
                            Console.Write("Vocation: ");
                            string vocationWorker = Console.ReadLine();
                            Console.Write("Position: ");
                            string position = Console.ReadLine();
                            youths.Add(new Worker(name, address, dob, company, vocationWorker, position));
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;

                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    continue;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Invalid date format.");
                    continue;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    continue;
                }
            }

            Console.WriteLine("=======================================================");
            Console.Write("How many youths do you want to print? ");
            int n = int.Parse(Console.ReadLine());
            youths.Take(n).ToList().ForEach(x => { x.Info(); });
            Console.WriteLine();
            Console.WriteLine("=======================================================");
            Console.Write("University: ");
            string uni = Console.ReadLine();
            youths.OfType<Student>().Where(x => x.University.Equals(uni)).ToList().ForEach(x => { x.Info(); });
            Console.WriteLine();
            Console.WriteLine("=======================================================");
            double avgAge = youths.Select(x => DateTime.Now.Year - x.DateOfBirth.Year).Average();
            Console.WriteLine($"Average age: {avgAge}");
            Console.WriteLine();
            Console.WriteLine("=======================================================");
            Console.WriteLine("Youngest member:");
            youths.First(x => x.DateOfBirth == youths.Max(x => x.DateOfBirth)).Info();
            Console.WriteLine();
            Console.WriteLine("=======================================================");
            Console.WriteLine("Sorted by name:");
            youths.OrderBy(x => x.Name).ToList().ForEach(x => { x.Info(); });
        }
    }
}
