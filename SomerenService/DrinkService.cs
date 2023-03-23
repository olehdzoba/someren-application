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
        private DrinkDao drinkdao;

        public DrinkService()
        {
            drinkdao = new DrinkDao();
        }

        public List<Drink> GetAllDrinks()
        {
            return drinkdao.GetAllDrinks();
        }

        public List<Drink> GetDrinks()
        {
            List<Drink> drinks = drinkdao.GetAllDrinks();
            return drinks;
        }

        public void CreateDrink(string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            drinkdao.CreateNew(title, alcoholic, price, stockQuantity, vat);
        }


        public void DeleteDrink(Drink drink)
        {
            drinkdao.DeleteById(drink.DrinkID);
        }

        public void UpdateDrink(Drink drink, string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            drinkdao.UpdateById(drink.DrinkID, title, alcoholic, price, stockQuantity, vat);
        }

    }

}
