using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using SomerenModel;

namespace SomerenService
{
    public class RevenueService
    {
        private RevenueDAO revenueDao;

        public RevenueService()
        {
            revenueDao = new RevenueDAO();
        }
        public Revenue GetRevenue(DateTime startDate, DateTime endDate)
        {
            return revenueDao.GetRevenue(startDate, endDate);
        }

    }
}