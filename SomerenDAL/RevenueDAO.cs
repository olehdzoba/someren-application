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
            string query1 = @"SELECT COUNT(*) AS Sales 
                                FROM Orders 
                                WHERE SellDate BETWEEN @StartDate AND @EndDate";

            string query2 = @"SELECT SUM(Drinks.Price) AS Turnover 
                                FROM Drinks JOIN Orders ON Drinks.DrinkId = Orders.DrinkId 
                                WHERE SellDate BETWEEN @StartDate AND @EndDate";

            string query3 = @"SELECT COUNT(DISTINCT StudentNumber) AS TotalCustomers 
                                FROM Orders
                                WHERE Orders.SellDate BETWEEN @StartDate AND @EndDate";

            int sales = (int)ExecuteSelectQuery(query1, new SqlParameter[] {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            }).Rows[0]["Sales"];

            DataTable turnoverResult = ExecuteSelectQuery(query2, new SqlParameter[] {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            });

            decimal turnover = DBNull.Value.Equals(turnoverResult.Rows[0]["Turnover"]) ? 0 : 
                (decimal)turnoverResult.Rows[0]["Turnover"];

            int totalCustomer = (int)ExecuteSelectQuery(query3, new SqlParameter[] {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            }).Rows[0]["TotalCustomers"];

            return new Revenue()
            {
                Sales = sales,
                Turnover = turnover,
                TotalCustomer = totalCustomer
            };
        }
    }
}