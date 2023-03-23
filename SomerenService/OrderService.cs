using SomerenDAL;
using SomerenModel.CashRegister.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenService
{
    public class OrderService
    {
        private readonly OrderDao orderDao;

        public OrderService(OrderDao orderDao)
        {
            this.orderDao = orderDao;
        }

        public void CreateOrder(Order order)
        {
            orderDao.CreateOrder(order);
        }

    }
}
