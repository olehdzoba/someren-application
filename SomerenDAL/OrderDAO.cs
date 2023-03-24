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
            string query1 = "SELECT OrderID, DrinkID, sellDate, Quantity FROM Orders";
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
                    sellDate = (DateTime)row["sellDate"],
                    Quantity = (int)row["Quantity"],
                };
                orders.Add(order);
            }
            return orders;
        }

        public List<DateTime> GetAllDates()
        {
            List<DateTime> dates = new List<DateTime>();

            foreach (Order ord in GetAllOrders())
            {
                dates.Add(ord.sellDate);
            }
            return dates;
        }
    }
}
