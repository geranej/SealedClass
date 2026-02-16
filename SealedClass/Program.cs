using System;

namespace SealedClass
{
    interface IEmployee
    {
        //Properties
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //Methods
        public string Fullname();
        public double Pay();
    }
    class Employee : IEmployee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Employee()
        {
            Id = 0;
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public Employee(int id, string firstName, string lastName)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
        }
        public string Fullname()
        {
            return FirstName + " " + LastName;
        }
        public virtual double Pay()
        {
            double salary;
            Console.WriteLine($"What is {this.Fullname()}'s weekly salary?");
            salary = double.Parse(Console.ReadLine());
            return salary;
        }
        public sealed class Executive : Employee
        {
            public double Salary {  get; set; }
            public string? Title { get; set; }

            public Executive()
                :base()
            {
                Salary = 0;
                Title = string.Empty;
            }
            public Executive(int id, string firstname, string lastname, double salary, string? title)
                : base(id,firstname, lastname)
            {
                Id = id;
                FirstName = firstname;
                LastName = lastname;
                Salary = salary;
                Title = title;
            }
            public override double Pay()
            {
                double salary;
                Console.WriteLine($"How much does the {this.Title} make per week?");
                salary = double.Parse(Console.ReadLine());
                return salary;
            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee Larry = new Employee();
            Larry.Id = 1;
            Larry.FirstName = "Larry";
            Larry.LastName = "Smith";
            double larrypay = Larry.Pay();
            Employee.Executive Bill = new Employee.Executive();
            Bill.Id = 2;
            Bill.FirstName = "Bill";
            Bill.LastName = "Overbeck";
            Bill.Title = "Chief of Security";
            Bill.Salary = Bill.Pay();
            Console.WriteLine($"Name: {Larry.Fullname()} \nID: {Larry.Id} \nWeekly Pay: ${larrypay}");
            Console.WriteLine();
            Console.WriteLine($"Name: {Bill.Fullname()} \nID:{Bill.Id} \nTitle: {Bill.Title} \nWeekly Salary: ${Bill.Salary}");

        }
    }
}