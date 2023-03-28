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
            string query1 = "SELECT OrderID, DrinkID, VoucherID, LecturerNumber, SellDate, Quantity FROM Orders";
            List<Order> orders = ReadTables(ExecuteSelectQuery(query1, new SqlParameter[0]));

            return orders;
        }

        public int CalculateVAT()
        {
            string query = @"SELECT Drinks.DrinkID, Drinks.Price, Orders.SellDate
                                FROM Orders
	                                JOIN Drinks ON Drinks.DrinkID = Orders.DrinkID
                                GROUP BY Orders.OrderID";
            List<Order> orders = ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
            int SUM = 0;
            
           foreach(Order order in orders)
            {

            }

            return SUM;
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
                    VoucherID = DBNull.Value.Equals(row["VoucherID"]) ? null : (int)row["VoucherID"],
                    LecturerNumber = DBNull.Value.Equals(row["LecturerNumber"]) ? null : (int)row["LecturerNumber"],
                    SellDate = (DateTime)row["SellDate"],
                    Quantity = (int)row["Quantity"],
                };
                orders.Add(order);
            }

            return orders;
        }
    }
}
