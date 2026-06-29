using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/* namespace Database
{
    internal class q6
    {
// Custom exception class
class NegativeSalaryException : Exception
    {
        public NegativeSalaryException(string message) : base(message) { }
    }

    class CustomExceptionDemo
    {
        static void SetSalary(double salary)
        {
            if (salary < 0)
                throw new NegativeSalaryException($"Salary cannot be negative. Provided: {salary}");

            Console.WriteLine($"Salary set to: {salary}");
        }

        static void Main()
        {
            try
            {
                SetSalary(50000);   // Valid
                SetSalary(-1000);   // Throws custom exception
            }
            catch (NegativeSalaryException ex)
            {
                Console.WriteLine($"Custom Exception caught: {ex.Message}");
            }
        }
    }
}
}*/
