using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenService
{
    public class DrinkService
    {
        private DrinkDao drinkDao;

        public DrinkService()
        {
            drinkDao = new DrinkDao();
        }

        public List<Drink> GetDrinks()
        {
            List<Drink> drinks = drinkDao.GetAll();
            return drinks;
        }

        public void CreateDrink(string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            Drink drink = new Drink()
            {
                Title = title,
                Alcoholic = alcoholic,
                Price = price,
                StockQuantity = stockQuantity,
                Vat = vat
            };

            drinkDao.Create(drink);
        }

        public void DeleteDrink(Drink drink)
        {
            drinkDao.Delete(drink);
        }

        public void UpdateDrinkById(int id, string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            drinkDao.UpdateById(id, title, alcoholic, price, stockQuantity, vat);
        }

        public void UpdateDrink(Drink drink)
        {
            UpdateDrinkById(drink.DrinkID, drink.Title, drink.Alcoholic, drink.Price, drink.StockQuantity, drink.Vat);
        }

        public void ValidateDrinkProperties(string title, decimal price, int stockQuantity, int vat)
        {
            if (string.IsNullOrEmpty(title))
                throw new Exception("Title cannot be empty");

            if (price < 0)
                throw new Exception("Price is invalid");

            if (stockQuantity < 0)
                throw new Exception("Stock quantity is invalid");

            if (vat < 0)
                throw new Exception("VAT is invalid");
        }

        public decimal CaclulatVatInRange(DateTime startTime, DateTime endTime, bool alcoholic = false)
        {
            List<Drink> drinks = drinkDao.GetInTimeRange(startTime, endTime);
        
            decimal total = 0;
            foreach (Drink drink in drinks)
            {
                if (drink.Alcoholic == alcoholic) //no alco
                {
                    
                    drink.Price *= 0.06m;
                    total += drink.Price;
                    
                }
                else
                {
                    drink.Price *= 0.21m;
                    total += drink.Price;
                    
                }

                return total;
            }
            return total;

        }
    }
}
