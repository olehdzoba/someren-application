using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SomerenModel;
using System.Diagnostics;

namespace SomerenDAL
{
    public class RevenueDAO : BaseDao
    {
        public Revenue GetRevenue(DateTime startDate, DateTime endDate)
        {
            string query1 = "SELECT SUM(Drinks.Price) AS TotalRevenue FROM Orders JOIN Drinks ON Orders.DrinkID = Drinks.DrinkID WHERE sellDate BETWEEN @startDate1 AND @endDate1 AND LecturerNumber IS NULL";
            string query2 = "SELECT SUM(Orders.Quantity*Drinks.Price) AS TotalSell FROM Orders JOIN Drinks ON Orders.DrinkID = Drinks.DrinkID WHERE sellDate BETWEEN @startDate2 AND @endDate2 AND LecturerNumber IS NULL";
            string query3 = "SELECT COUNT(*) AS TotalCustomers FROM Orders WHERE LecturerNumber IS NULL AND sellDate BETWEEN @startDate3 AND @endDate3";

            SqlParameter[] sqlParameters1 =
            {
                new SqlParameter("@startDate1", startDate),
                new SqlParameter("@endDate1", endDate)
            };

            SqlParameter[] sqlParameters2 =
            {
                new SqlParameter("@startDate2", startDate),
                new SqlParameter("@endDate2", endDate)
            };

            SqlParameter[] sqlParameters3 =
            {
                new SqlParameter("@startDate3", startDate),
                new SqlParameter("@endDate3", endDate)
            };
            Revenue revenue;
            try
            {
                revenue = new Revenue
                {
                    TotalSales = (decimal)ExecuteSelectQuery(query2, sqlParameters2).Rows[0]["TotalSell"],
                    TurnOver = (decimal)ExecuteSelectQuery(query1, sqlParameters1).Rows[0]["TotalRevenue"],
                    TotalCustomer = (int)ExecuteSelectQuery(query3, sqlParameters3).Rows[0]["TotalCustomers"],
                };
            }
            catch (Exception ex)
            {
                revenue = new Revenue();
            }

            return revenue;

        }

    }
}