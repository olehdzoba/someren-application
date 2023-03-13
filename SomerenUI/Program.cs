using System;
using System.Configuration;
using System.Data.SqlClient;
// using System.Windows.Forms;

namespace SomerenUI
{
    internal static class Program
    {
        // [STAThread]
        static void Main()
        {
            Console.WriteLine("Application is starting...");

            string connectionString = ConfigurationManager
                .ConnectionStrings["SomerenDatabase"]
                .ConnectionString;

            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            SqlCommand command = new SqlCommand("SELECT * FROM Students", connection);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"{reader["FirstName"]}");
            }

            reader.Close();
            connection.Close();

            Console.WriteLine("Application has finished its work!");
            
            // ApplicationConfiguration.Initialize();
            // Application.Run(new SomerenUI());
        }
    }
}