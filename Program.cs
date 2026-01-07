using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDatabaseFirstApproach
{
    public class Program
    {
        public static void Main(string[] args)
        {
            using(var context = new companydatabaseEntities1())
            {
                var employees = context.Employees.Select(e=>new
                {
                    e.EmpName,
                    e.Salary,
                    Department = e.Department.DeptName
                }).ToList();

                foreach(var emp in employees)
                {
                    Console.WriteLine($"{emp.EmpName} | {emp.Salary} | {emp.Department}");
                }
            }
            Console.ReadLine();
        }
    }
}
