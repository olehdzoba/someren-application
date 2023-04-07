using SomerenModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SomerenDAL
{
    public class OrderDAO : BaseDao
    {
        public List<Order> GetAll()
        {
            string query1 = "SELECT OrderId, DrinkId, StudentNumber, SellDate FROM Orders";
            List<Order> orders = ReadTables(ExecuteSelectQuery(query1, new SqlParameter[0]));

            return orders;
        }

        public DateTime GetFirstOrderTime()
        {
            string query = "SELECT TOP 1 SellDate FROM Orders ORDER BY SellDate ASC";
            return (DateTime)ExecuteSelectQuery(query, new SqlParameter[0]).Rows[0]["SellDate"];
        }

        public DateTime GetLastOrderTime()
        {
            string query = "SELECT TOP 1 SellDate FROM Orders ORDER BY SellDate DESC";
            return (DateTime)ExecuteSelectQuery(query, new SqlParameter[0]).Rows[0]["SellDate"];
        }

        public void Create(Order order)
        {
            string query = @"INSERT INTO Orders (DrinkId, StudentNumber, SellDate)
                                VALUES (@DrinkId, @StudentNumber, @SellDate)";

            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@DrinkId", order.DrinkId),
                new SqlParameter("@StudentNumber", order.StudentNumber),
                new SqlParameter("@SellDate", order.SellDate),

            };

            ExecuteEditQuery(query, sqlParameters);
        }

        private List<Order> ReadTables(DataTable dataTable)
        {
            List<Order> orders = new List<Order>();

            foreach (DataRow row in dataTable.Rows)
            {
                Order order = new Order()
                {
                    OrderId = (int)row["OrderId"],
                    DrinkId = (int)row["DrinkId"],
                    StudentNumber = (int)row["StudentNumber"],
                    SellDate = (DateTime)row["SellDate"],
                };
                orders.Add(order);
            }

            return orders;
        }

    }
}
