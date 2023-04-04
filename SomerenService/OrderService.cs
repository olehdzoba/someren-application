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
        private OrderDAO orderDao;
        public OrderService()
        {
            orderDao = new OrderDAO();
        }
        public List<Order> GetOrders()
        {
            List<Order> orders = orderDao.GetAll();
            return orders;
        }

        public List<int> GetPossibleYears()
        {
            List<Order> orders = orderDao.GetAll();
            List<int> years = new List<int>();
            foreach (Order order in orders)
            {
                years.Add(order.SellDate.Year);
            }

            return years.Distinct().ToList();
        }
        public void CreateOrder(int drinkId, int studentNumber)
        {
            Order order = new Order()
            {
                DrinkID = drinkId,
                StudentNumber = studentNumber,
                SellDate = DateTime.Now,
            };

            orderDao.Create(order);
        }
    }
}
