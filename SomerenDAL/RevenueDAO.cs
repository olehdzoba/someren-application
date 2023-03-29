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
            string query1 = "SELECT SUM(d.Price * o.Quantity) as TotalRevenue FROM Drinks d JOIN Orders o ON d.DrinkID = o.DrinkID WHERE o.sellDate BETWEEN @startDate1 AND @endDate1;";
            string query2 = "SELECT COUNT(*) AS TotalSell FROM Orders WHERE sellDate BETWEEN @startDate2 AND @endDate2";
            string query3 = "SELECT COUNT(DISTINCT s.StudentNumber) as TotalCustomers FROM Students s JOIN Vouchers v ON s.StudentNumber = v.BuyerID JOIN Orders o ON v.VoucherID = o.VoucherID WHERE o.sellDate BETWEEN @startDate3 AND @endDate3;";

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
                    TotalSales = (int)ExecuteSelectQuery(query2, sqlParameters2).Rows[0]["TotalSell"],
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