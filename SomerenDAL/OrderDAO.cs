using SomerenModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SomerenDAL
{
    public class OrderDAO : BaseDao
    {
        public List<Order> GetAllOrders()
        {
            string query1 = "SELECT OrderID, DrinkID, VoucherID, LecturerNumber, SellDate, Quantity FROM Orders";
            List<Order> orders = ReadOrdersTable(ExecuteSelectQuery(query1, new SqlParameter[0]));

            return orders;
        }

        private List<Order> ReadOrdersTable(DataTable dataTable)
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
