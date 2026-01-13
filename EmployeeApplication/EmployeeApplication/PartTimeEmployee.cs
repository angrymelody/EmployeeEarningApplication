using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeInterface;

namespace EmployeeApplication
{
    public class PartTimeEmployee : IEmployee
    {
        private string First_Name;
        private string Last_Name;
        private string department;
        private string Job_Title;
        private double Basic_Salary;

        public PartTimeEmployee(string FName, string LName, string dept, string job)
        {
            First_Name = FName;
            Last_Name = LName;
            department = dept;
            Job_Title = job;
        }

        public PartTimeEmployee()
        {
        }
        public string FirstName
        {
            get { return First_Name; }
            set { First_Name = value; }
        }
        public string LastName
        {
            get { return Last_Name; }
            set { Last_Name = value; }
        }
        public string Department
        {
            get { return department; }
            set { department = value; }
        }
        public string JobTitle
        {
            get { return Job_Title; }
            set { Job_Title = value; }
        }
        public double BasicSalary
        {
            get { return Basic_Salary; }
            set { Basic_Salary = value; }
        }

        public void computeSalary(int hoursWorked, double ratePerHour)
        {
            BasicSalary = hoursWorked * ratePerHour;
        }

        public double getSalary()
        {
            return BasicSalary;
        }
    }
}

