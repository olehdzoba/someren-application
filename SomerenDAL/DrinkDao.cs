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

namespace SomerenDAL
{
    public class DrinkDao : BaseDao
    {
        public List<Drink> GetAllDrinks()
        {
            string query1 = "SELECT DrinkID, Title, Alcoholic, Price, StockQuantity, VAT FROM Drinks";
            List<Drink> drinks = ReadDrinksTable(ExecuteSelectQuery(query1, new SqlParameter[0]));

            string query2 = @"SELECT Drinks.DrinkID, COUNT(*) AS ItemsSold
                                FROM Orders
	                                JOIN Drinks ON Drinks.DrinkID = Orders.DrinkID
                                GROUP BY Drinks.DrinkID";

            Dictionary<int, int> itemsSold = ReadItemsSold(ExecuteSelectQuery(query2, new SqlParameter[0]));

            foreach (Drink drink in drinks)
            {
                if (itemsSold.ContainsKey(drink.DrinkID))
                {
                    drink.ItemsSold = itemsSold[drink.DrinkID];
                } else
                {
                    drink.ItemsSold = 0;
                }
            }

            return drinks;
        }

        public void CreateNew(string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            string query = @"INSERT INTO Drinks (Title, Alcoholic, Price, StockQuantity, VAT)
                                VALUES (@Title, @Alcoholic, @Price, @StockQuantity, @VAT)";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@Title", title),
                new SqlParameter("@Alcoholic", alcoholic ? 1 : 0),
                new SqlParameter("@Price", price),
                new SqlParameter("@StockQuantity", stockQuantity),
                new SqlParameter("@VAT", vat),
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

        public void DeleteById(int id)
        {
            string query = "DELETE FROM Drinks WHERE DrinkID = @Id";
            SqlParameter[] sqlParameters = new SqlParameter[] { new SqlParameter("@Id", id) };
            ExecuteEditQuery(query, sqlParameters);
        }

        private List<Drink> ReadDrinksTable(DataTable dataTable)
        {
            List<Drink> drinks = new List<Drink>();
            foreach (DataRow row in dataTable.Rows)
            {
                Drink drink = new Drink()
                {
                    DrinkID = (int)row["DrinkID"],
                    Title = (string)row["Title"],
                    IsAlcoholic = (bool)row["Alcoholic"],
                    Price = (decimal)row["Price"],
                    StockQuantity = (int)row["StockQuantity"],
                    Vat = (int)row["VAT"],
                };
                drinks.Add(drink);
            }
            return drinks;
        }

        private Dictionary<int, int> ReadItemsSold(DataTable dataTable)
        {
            Dictionary<int, int> itemsSold = new Dictionary<int, int>();
            foreach (DataRow row in dataTable.Rows)
            {
                itemsSold[(int)row["DrinkID"]] = (int)row["ItemsSold"];
            }
            return itemsSold;
        }
    }
}
