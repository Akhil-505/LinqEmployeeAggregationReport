using LinqEmployeeAggregationReport.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ_EmployeeAggregration_Report

{

    internal class Program

    {

        static void Main(string[] args)

        {

            List<Employee> employees = new List<Employee>();

            employees.Add(new Employee() { Id = 101, Name = "Sreenesh", Department = "IT", Salary = 21700, Age = 21 });

            employees.Add(new Employee() { Id = 102, Name = "Mercy", Department = "HR", Salary = 21700, Age = 24 });

            employees.Add(new Employee() { Id = 103, Name = "Dhanunjay", Department = "Finance", Salary = 21700, Age = 27 });

            employees.Add(new Employee() { Id = 104, Name = "Suraj", Department = "HR", Salary = 21700, Age = 22 });

            employees.Add(new Employee() { Id = 105, Name = "Manitej", Department = "Admin", Salary = 21700, Age = 20 });

            employees.Add(new Employee() { Id = 106, Name = "Akhil", Department = "Finance", Salary = 17400, Age = 25 });

            employees.Add(new Employee() { Id = 107, Name = "Jayanth", Department = "IT", Salary = 25700, Age = 23 });


            int countOfEmployees = employees.Count();

            double sumSalary = (double)employees.Sum(x => x.Salary);

            double averageSalary = sumSalary / countOfEmployees;

            int minAge = employees.Min(x => x.Age);

            int maxAge = employees.Max(x => x.Age);

            Console.WriteLine("Count of employees:" + countOfEmployees);

            Console.WriteLine("Sum of all employees salaries:" + sumSalary);

            Console.WriteLine("Average of all employ salaries:" + averageSalary);

            Console.WriteLine("Minimum Age(youngest):" + minAge);

            Console.WriteLine("Maxmium Age(oldest):" + maxAge);



            var DeptSummary = employees.GroupBy(emp => emp.Department).Select(g => new

            {

                Category = g.Key,

                Count = g.Count(),

                AvgSal = g.Sum(x => x.Salary) / g.Count(),

                MinSal = g.Min(x => x.Salary),

                MaxSal = g.Max(x => x.Salary)

            });

            Console.WriteLine("Department Wise Summary");

            Console.WriteLine("-----------------------");

            foreach (var row in DeptSummary)

            {

                Console.WriteLine(row.Category + "\t->" + "Count: " + row.Count + " Avg Salary: Rs" + row.AvgSal + " Min Salary: Rs" + row.MinSal + " Max Salary: Rs" + row.MaxSal);

            }


        }

    }

}

