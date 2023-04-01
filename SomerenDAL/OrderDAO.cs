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
            string query1 = "SELECT OrderID, DrinkID, StudentNumber, SellDate FROM Orders";
            List<Order> orders = ReadTables(ExecuteSelectQuery(query1, new SqlParameter[0]));

            return orders;
        }

        public void Create(Order order)
        {
            string query = @"INSERT INTO Orders (DrinkID, StudentNumber, SellDate)
                                VALUES (@DrinkID, @StudentNumber, @SellDate)";

            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@DrinkID", order.DrinkID),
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
                    OrderID = (int)row["OrderID"],
                    DrinkID = (int)row["DrinkID"],
                    StudentNumber = (int)row["StudentNumber"],
                    SellDate = (DateTime)row["SellDate"],
                };
                orders.Add(order);
            }

            return orders;
        }

    }
}
