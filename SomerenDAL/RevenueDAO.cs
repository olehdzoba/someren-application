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
                                FROM Drinks JOIN Orders ON Drinks.DrinkID = Orders.DrinkID 
                                WHERE SellDate BETWEEN @StartDate AND @EndDate";

            string query3 = @"SELECT COUNT(DISTINCT Vouchers.BuyerID) AS TotalCustomers 
                                FROM Orders
	                                JOIN Vouchers ON Vouchers.VoucherID = Orders.VoucherID
                                WHERE Orders.SellDate BETWEEN @StartDate AND @EndDate";

            int sales = (int)ExecuteSelectQuery(query1, new SqlParameter[] {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            }).Rows[0]["Sales"];

            decimal turnover = (decimal)ExecuteSelectQuery(query2, new SqlParameter[] {
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            }).Rows[0]["Turnover"];
            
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
            catch (Exception ex)
            {
                revenue = new Revenue();
            }

            return revenue;

        }

    }
}