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
using System.Threading;

namespace SomerenDAL
{
    public class DrinkDao : BaseDao
    {
        public List<Drink> GetAll(bool sorted = true)
        {
            string query;
            if (sorted)
            {
                query = "SELECT DrinkID, Title, Alcoholic, Price, StockQuantity, VAT FROM Drinks ORDER BY Title";
            }
            else
            {
                query = "SELECT DrinkID, Title, Alcoholic, Price, StockQuantity, VAT FROM Drinks";
            }   

            List<Drink> drinks = ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
            FillItemsSold(drinks);
            return drinks;
        }

        public void Create(Drink drink)
        {
            string query = @"INSERT INTO Drinks (Title, Alcoholic, Price, StockQuantity, VAT)
                                VALUES (@Title, @Alcoholic, @Price, @StockQuantity, @VAT)";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@Title", drink.Title),
                new SqlParameter("@Alcoholic", drink.Alcoholic ? 1 : 0),
                new SqlParameter("@Price", drink.Price),
                new SqlParameter("@StockQuantity", drink.StockQuantity),
                new SqlParameter("@VAT", drink.Vat),
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void UpdateById(int id, string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            string query = @"UPDATE Drinks 
                                SET Title = @Title, Alcoholic = @Alcoholic, Price = @Price, StockQuantity = @StockQuantity, VAT = @VAT
                                WHERE DrinkID = @Id";

            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@Id", id),
                new SqlParameter("@Title", title),
                new SqlParameter("@Alcoholic", alcoholic ? 1 : 0),
                new SqlParameter("@Price", price),
                new SqlParameter("@StockQuantity", stockQuantity),
                new SqlParameter("@VAT", vat),
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void Update(Drink drink)
        {
            UpdateById(drink.DrinkID, drink.Title, drink.Alcoholic, drink.Price, drink.StockQuantity, drink.Vat);
        }

        public void Delete(Drink drink)
        {
            string query = "DELETE FROM Drinks WHERE DrinkID = @Id";
            SqlParameter[] sqlParameters = new SqlParameter[] { new SqlParameter("@Id", drink.DrinkID) };
            ExecuteEditQuery(query, sqlParameters);
        }

        public List<Drink> GetInTimeRange(DateTime startTime, DateTime endTime)
        {
            string query = @"SELECT Drinks.DrinkID, Title, Alcoholic, Price, StockQuantity, VAT 
                                FROM Drinks
	                                JOIN Orders ON Drinks.DrinkID = Orders.DrinkID
	                                WHERE Orders.SellDate BETWEEN @StartTime AND @EndTime";

            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@StartTime", startTime),
                new SqlParameter("@EndTime", endTime)
            };

            List<Drink> drinks = ReadTables(ExecuteSelectQuery(query, sqlParameters));
            FillItemsSold(drinks);

            return drinks;
        }

        private void FillItemsSold(List<Drink> drinks)
        {
            string query = @"SELECT Drinks.DrinkID, SUM(Orders.Quantity) AS ItemsSold
                                FROM Orders
	                                JOIN Drinks ON Drinks.DrinkID = Orders.DrinkID
                                GROUP BY Drinks.DrinkID";

            DataTable dataTable = ExecuteSelectQuery(query, new SqlParameter[0]);
            Dictionary<int, int> itemsSold = new Dictionary<int, int>();
            
            foreach (DataRow row in dataTable.Rows)
            {
                itemsSold[(int)row["DrinkID"]] = (int)row["ItemsSold"];
            }

            foreach (Drink drink in drinks)
            {
                if (itemsSold.ContainsKey(drink.DrinkID))
                {
                    drink.ItemsSold = itemsSold[drink.DrinkID];
                }
                else
                {
                    drink.ItemsSold = 0;
                }
            }
        }

        private List<Drink> ReadTables(DataTable dataTable)
        {
            List<Drink> drinks = new List<Drink>();

            foreach (DataRow row in dataTable.Rows)
            {
                Drink drink = new Drink()
                {
                    DrinkID = (int)row["DrinkID"],
                    Title = (string)row["Title"],
                    Alcoholic = (bool)row["Alcoholic"],
                    Price = (decimal)row["Price"],
                    StockQuantity = (int)row["StockQuantity"],
                    Vat = (int)row["VAT"],
                };
                drinks.Add(drink);
            }
            
            return drinks;
        }
    }
}
