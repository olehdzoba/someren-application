using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenService
{
    public class OrderService
    {
        private OrderDAO ordersdb;
        public OrderService()
        {
            ordersdb = new OrderDAO();
        }
        public List<Order> GetOrders()
        {
            List<Order> orders = ordersdb.GetAllOrders();
            return orders;
        }

        public List<DateTime> GetDates()
        {
            List<DateTime> dates = ordersdb.GetAllDates();
            return dates;
        }
    }
}
