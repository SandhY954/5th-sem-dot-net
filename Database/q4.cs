using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace Database
{
    internal class q4
   
    {
        static string connStr = "Server=127.0.0.1;Database=dotnet;Uid=root;Pwd=;";

        static void Main()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // UPDATE
                string updateSql = "UPDATE employee SET Salary=@salary WHERE name=@name";
                using (MySqlCommand cmd = new MySqlCommand(updateSql, conn))
                {
                    cmd.Parameters.AddWithValue("@salary", 70000);
                    cmd.Parameters.AddWithValue("@name", "Ram");
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"Updated {rows} row(s).");
                }

                // DELETE
                string deleteSql = "DELETE FROM employee WHERE name=@name";
                using (MySqlCommand cmd = new MySqlCommand(deleteSql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", "Bikash");
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"Deleted {rows} row(s).");
                }

                // Verify
                string selectSql = "SELECT * FROM employee";
                using (MySqlCommand cmd = new MySqlCommand(selectSql, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n--- Employee Table After Edit/Delete ---");
                    while (reader.Read())
                        Console.WriteLine($"ID:{reader["id"]}  Name:{reader["name"]}  Salary:{reader["Salary"]}  Address:{reader["Address"]}");
                }
            }
        }
    }
}*/

