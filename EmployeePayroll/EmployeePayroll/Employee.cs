using EmployeePayroll;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayroll
{
    public class Employee
    {
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public double BasicSalary { get; set; }
        public double HRA { get; set; }
        public double DA { get; set; }
        public double NetSalary { get; set; }

        static int empNumberCount = 5001;



        public Employee(string employeeName, string deaprtment, string designation, double basicSalary)
        {
            EmployeeName = employeeName;
            Department = deaprtment;
            Designation = designation;
            BasicSalary = basicSalary;
            
            HRA = BasicSalary * 0.2;
            DA = BasicSalary * 0.1;
            NetSalary = BasicSalary + HRA + DA;
            
            
        }

        public string GenerateEmployeeID()
        {
            string nameFirst = EmployeeName[0].ToString();
            string nameSecond = EmployeeName[1].ToString();

            string deptFirst = Department[0].ToString();
            string deptSecond = Department[1].ToString();


            string id = $"{nameFirst}{nameSecond.ToUpper()}{deptFirst}{deptSecond.ToUpper()}{empNumberCount}";
            empNumberCount++;

            return id;
        }

        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("Employee Details: ");

            Console.WriteLine("Employee Name: " + EmployeeName);

            Console.WriteLine("Employee ID: " + GenerateEmployeeID());

            Console.WriteLine("Department: " + Department);

            Console.WriteLine("Designation: " + Designation);

            Console.WriteLine("Basic Salary: " + BasicSalary);

            Console.WriteLine("HRA: " + HRA);
            Console.WriteLine("DA: " + DA);
            Console.WriteLine("Net Salary: " + NetSalary + "\n");


           
        }
    }
}

public class program
{

    public static void Main(string[] args)
    {
        Employee emp1 = new Employee("Mithun", "IT", "Software Engineer", 40000.00);
        Employee emp2 = new Employee("Vetri", "CSE", "Web Developer", 60000.00);
        Employee emp3 = new Employee("Arun", "ECE", "System Engineer", 50000.00);
        emp1.DisplayEmployeeDetails();
        emp2.DisplayEmployeeDetails();
        emp3.DisplayEmployeeDetails();

        int a = 101;
        char[] number = a.ToString().ToCharArray();
        Console.WriteLine(number);
        
    }
}

