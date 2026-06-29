using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace unit4
{
    class q2
    {
     
class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }
        public string Address { get; set; }
    }

    class pract
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Ram Sharma",   Salary = 60000, Address = "Kathmandu" },
            new Employee { Id = 2, Name = "Sita Thapa",   Salary = 45000, Address = "Kathmandu" },
            new Employee { Id = 3, Name = "Hari Adhikari",Salary = 75000, Address = "Pokhara"   },
            new Employee { Id = 4, Name = "Gita Poudel",  Salary = 80000, Address = "Kathmandu" },
            new Employee { Id = 5, Name = "Bishnu KC",    Salary = 30000, Address = "Lalitpur"  },
            new Employee { Id = 6, Name = "Mina Rai",     Salary = 55000, Address = "Kathmandu" },
        };

            // LINQ Query
            var result = from emp in employees
                         where emp.Salary > 50000 && emp.Address == "Kathmandu"
                         select emp;

            Console.WriteLine("Employees with Salary > 50000 and Address = Kathmandu:\n");
            Console.WriteLine($"{"ID",-5} {"Name",-20} {"Salary",-12} {"Address"}");
            Console.WriteLine(new string('-', 50));

            foreach (var emp in result)
                Console.WriteLine($"{emp.Id,-5} {emp.Name,-20} {emp.Salary,-12} {emp.Address}");
        }
    }

}
}*/
