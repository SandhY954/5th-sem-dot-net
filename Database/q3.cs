using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace Database
{
class q3

     {
         static string connectionString = "server=127.0.0.1;database=dotnet;uid=root;pwd=;";

         static void InsertEmployee(string name, double salary, string address)
         {
             using (MySqlConnection conn = new MySqlConnection(connectionString))
             {
                 conn.Open();

                 string query = "INSERT INTO employee (name, Salary, Address) VALUES (@name, @salary, @address)";

                 MySqlCommand cmd = new MySqlCommand(query, conn);
                 cmd.Parameters.AddWithValue("@name", name);
                 cmd.Parameters.AddWithValue("@salary", salary);
                 cmd.Parameters.AddWithValue("@address", address);

                 Console.WriteLine("Inserted: " + cmd.ExecuteNonQuery());
             }
         }

         static void SelectAllEmployees()
         {
             using (MySqlConnection conn = new MySqlConnection(connectionString))
             {
                 conn.Open();

                 string query = "SELECT * FROM employee";

                 MySqlCommand cmd = new MySqlCommand(query, conn);
                 MySqlDataReader reader = cmd.ExecuteReader();

                 while (reader.Read())
                 {
                     Console.WriteLine($"{reader["id"]} {reader["name"]} {reader["Salary"]} {reader["Address"]}");
                 }
             }
         }

         static void Main()
         {
             InsertEmployee("Ram", 60000, "Kathmandu");
             SelectAllEmployees();
         }
     }
 }*/


