using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace Database
{
     class q10
    {
       
class TourismInfo
    {
        static string connStr = "Server=127.0.0.1;Database=dotnet;Uid=root;Pwd=;";

        static void SaveDestination(string title, string description, string duration)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"INSERT INTO TourDestination (title, description, duration, CreatedDate)
                           VALUES (@title, @desc, @dur, @date)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.Parameters.AddWithValue("@dur", duration);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);

                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"Saved! {rows} row(s) inserted.");
                }
            }
        }

        static void DisplayDestinations()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM TourDestination", conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n--- Tour Destinations ---");
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID          : {reader["Id"]}");
                        Console.WriteLine($"Title       : {reader["title"]}");
                        Console.WriteLine($"Description : {reader["description"]}");
                        Console.WriteLine($"Duration    : {reader["duration"]}");
                        Console.WriteLine($"Created     : {reader["CreatedDate"]}");
                        Console.WriteLine(new string('-', 40));
                    }
                }
            }
        }

        static void Main()
        {
            SaveDestination(
                "Everest Base Camp",
                "Trek to the base of the world's highest peak through Sherpa villages.",
                "14 Days"
            );

            SaveDestination(
                "Pokhara Lake City",
                "Scenic city beside Phewa Lake with stunning Annapurna views.",
                "3 Days"
            );

            DisplayDestinations();
        }
    }
}
}*/
