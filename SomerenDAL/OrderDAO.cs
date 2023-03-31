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
        public void Create(Order order)
        {
            string query = @"INSERT INTO Orders (DrinkID,VoucherID,LecuturerNumber,sellDate,Quantity)
                                VALUES (@DrinkID,@VoucherID,@LecuturerNumber,@sellDate,@Quantity)";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@DrinkID", order.DrinkID),
                new SqlParameter("@VoucherID", order.VoucherID),
                new SqlParameter("@LecturerNumber", order.LecturerNumber),
                new SqlParameter("@sellDate", order.SellDate),
                new SqlParameter("@Quantity", order.Quantity),

            };

            ExecuteEditQuery(query, sqlParameters);
        }
    }
}
