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
            List<Order> orders = ordersdb.GetAll();
            return orders;
        }

        public List<int> GetPossibleYears()
        {
            List<Order> orders = ordersdb.GetAll();
            List<int> years = new List<int>(); 
            foreach (Order order in orders)
            {
                years.Add(order.SellDate.Year);
            }

            return years.Distinct().ToList();
        }
        public void CreateOrder(int drinkid, int voucherid,int lecturernumber, DateTime selldate,int quantity)
        {
            Order order = new Order()
            {
                DrinkID = drinkid,
                VoucherID = voucherid,
                LecturerNumber=lecturernumber,
                SellDate=selldate,
                Quantity=quantity,

            };

            ordersdb.Create(order);
        }
    }
}
