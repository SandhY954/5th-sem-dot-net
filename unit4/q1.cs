using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace unit4
{
    internal class q1
    {

delegate void MathOperation(int a, int b);

    class Program
    {
        static void Add(int a, int b) => Console.WriteLine($"Add:      {a} + {b} = {a + b}");
        static void Subtract(int a, int b) => Console.WriteLine($"Subtract: {a} - {b} = {a - b}");
        static void Multiply(int a, int b) => Console.WriteLine($"Multiply: {a} x {b} = {a * b}");

        static void Main()
        {
            Console.WriteLine("=== Multicast Delegate Demo ===\n");

            // Combine multiple methods into one delegate
            MathOperation operations = Add;
            operations += Subtract;
            operations += Multiply;

            operations(10, 5);

            Console.WriteLine("\n-- Removing Subtract --\n");
            operations -= Subtract;
            operations(10, 5);
        }
    }
}
}*/

