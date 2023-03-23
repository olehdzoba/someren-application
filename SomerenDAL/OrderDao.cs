using SomerenModel;
using SomerenModel.CashRegister.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenDAL
{
    public class OrderDao : BaseDao
    {
        private readonly string connectionString;

        public OrderDao(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void CreateOrder(Order order)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand("INSERT INTO Orders (StudentNumber, DrinkId, VoucherId) VALUES (@StudentNumber, @DrinkId, @VoucherId)", connection))
                {
                    command.Parameters.AddWithValue("@StudentNumber", order.StudentNumber);
                    command.Parameters.AddWithValue("@DrinkId", order.DrinkId);
                    command.Parameters.AddWithValue("@VoucherId", order.VoucherId ?? (object)DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
