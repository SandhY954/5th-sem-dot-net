using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace Database
{
    internal class q9
    {
       
class CrudDemo
    {
        static string connStr = "Server=127.0.0.1;Database=dotnet;Uid=root;Pwd=;";

        static void Create(string name, double salary, string address)
        {
            var conn = new MySqlConnection(connStr); conn.Open();
            var cmd = new MySqlCommand("INSERT INTO employee (name,Salary,Address) VALUES (@n,@s,@a)", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@s", salary);
            cmd.Parameters.AddWithValue("@a", address);
            Console.WriteLine($"CREATE: {cmd.ExecuteNonQuery()} row(s) inserted.");
        }

        static void Read()
        {
             var conn = new MySqlConnection(connStr); conn.Open();
           var reader = new MySqlCommand("SELECT * FROM employee", conn).ExecuteReader();
            Console.WriteLine($"\n{"ID",-4} {"Name",-10} {"Salary",-10} {"Address"}");
            while (reader.Read())
                Console.WriteLine($"{reader["id"],-4} {reader["name"],-10} {reader["Salary"],-10} {reader["Address"]}");
        }

        static void Update(int id, double newSalary)
        {
             var conn = new MySqlConnection(connStr); conn.Open();
            var cmd = new MySqlCommand("UPDATE employee SET Salary=@s WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@s", newSalary);
            cmd.Parameters.AddWithValue("@id", id);
            Console.WriteLine($"\nUPDATE: {cmd.ExecuteNonQuery()} row(s) updated.");
        }

        static void Delete(int id)
        {
             var conn = new MySqlConnection(connStr); conn.Open();
            var cmd = new MySqlCommand("DELETE FROM employee WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            Console.WriteLine($"DELETE: {cmd.ExecuteNonQuery()} row(s) deleted.");
        }

        static void Main()
        {
           Create("Anita", 62000, "Bhaktapur");
            Read();
              Update(1, 75000);
                Read();
        Delete(1);
            Read();
        }
    }
}
}*/
