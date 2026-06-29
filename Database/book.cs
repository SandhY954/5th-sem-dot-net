using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace Database
{
    internal class books
    {
        static void Main(string[] args)
        {



            string ConnectionString = "SERVER=localhost;DATABASE=dotnet;UID=root;PASSWORD=;";
            MySqlConnection connect = new MySqlConnection(ConnectionString);
            try
            {
                connect.Open();
                Console.WriteLine("Connection Success");
                Console.WriteLine("Enter book isbn?");
                int isbn = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter book title?");
                string title = Console.ReadLine();
                Console.WriteLine("Enter book page?");
                int page = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter book authors ?");
                string authors = Console.ReadLine();
                Console.WriteLine("Enter book price ?");
                string price = Console.ReadLine();
                MySqlCommand cmd = new MySqlCommand("Insert into books (isbn, title, page, authors, price) values(@isbn,@title,@page,@authors,@price)", connect);
                cmd.Parameters.AddWithValue("@isbn", isbn);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@authors", authors);
                cmd.Parameters.AddWithValue("@price", price);
                /*cmd.Parameters.AddWithValue("@name", "Kazol");                 
                cmd.Parameters.AddWithValue("@roll", 10);                
                cmd.Parameters.AddWithValue("@semester", 5);

                int num = cmd.ExecuteNonQuery();
                if (num == 1)
                {
                    Console.WriteLine("Books Added Successfully");
                }
                else
                {
                    Console.WriteLine("Books Addtion Failed");
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }

        }
    }
}*/


