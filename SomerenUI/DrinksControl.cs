using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class DrinksControl : UserControl
    {
        public DrinksControl()
        {
            InitializeComponent();
        }

        public void DisplayDrinks()
        {
            List<Drink> drinks = GetDrinks();
            if (drinks != null) RenderDrinksList(drinks);
        }

        private List<Drink> GetDrinks()
        {
            try
            {
                DrinkService drinkService = new DrinkService();
                List<Drink> drinks = drinkService.GetDrinks();
                return drinks;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the drinks: " + e.Message);
                return null;
            }
        }

        private void CreateDrink(string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            try
            {
                DrinkService drinkService = new DrinkService();

                drinkService.ValidateDrinkProperties(title, price, stockQuantity, vat);
                drinkService.CreateDrink(title, alcoholic, price, stockQuantity, vat);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while creating a drink: " + e.Message);
            }
        }

        private void UpdateDrink(int id, string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            try
            {
                DrinkService drinkService = new DrinkService();

                drinkService.ValidateDrinkProperties(title, price, stockQuantity, vat);
                drinkService.UpdateDrinkById(id, title, alcoholic, price, stockQuantity, vat);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while creating a drink: " + e.Message);
            }
        }

        private void DeleteDrink(Drink drink)
        {
            try
            {
                DrinkService drinkService = new DrinkService();
                drinkService.DeleteDrink(drink);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while deleting the drink: " + e.Message);
            }
        }

        private void RenderDrinksList(List<Drink> drinks)
        {

            listViewDrinks.Items.Clear();

            foreach (Drink drink in drinks)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    drink.DrinkID.ToString(),
                    drink.Title,
                    drink.Alcoholic ? "Yes" : "No",
                    drink.Price.ToString("F2"),
                    drink.StockQuantity.ToString(),
                    drink.StockQuantity < 10 ? drink.StockQuantity == 0 ? "Depleted" : "Stock nearly depleted" : "Stock sufficient",
                    drink.ItemsSold.ToString(),
                    drink.Vat.ToString()
                });

                li.Tag = drink;
                listViewDrinks.Items.Add(li);
            }
        }

        private void addDrinkButton_Click(object sender, EventArgs e)
        {
            // display add panel inside DrinksDialog
            DrinksDialog drinksDialog = new DrinksDialog();
            drinksDialog.SetAddButton();

            drinksDialog.ShowDialog(this);
            if (!drinksDialog.Submitted) return;

            CreateDrink(
                drinksDialog.Title, 
                drinksDialog.Alcoholic, 
                drinksDialog.Price, 
                drinksDialog.StockQuantity, 
                drinksDialog.Vat
            );

            DisplayDrinks();
        }

        private void editDrinkButton_Click(object sender, EventArgs e)
        {
            if (listViewDrinks.SelectedItems.Count > 0)
            {
                DrinksDialog drinksDialog = new DrinksDialog();
                drinksDialog.SetEditButton();

                Drink drink = (Drink)listViewDrinks.SelectedItems[0].Tag;

                drinksDialog.Title = drink.Title;
                drinksDialog.Alcoholic = drink.Alcoholic;
                drinksDialog.Price = drink.Price;
                drinksDialog.StockQuantity = drink.StockQuantity;
                drinksDialog.Vat = drink.Vat;

                drinksDialog.ShowDialog(this);
                if (!drinksDialog.Submitted) return;

                UpdateDrink(
                    drink.DrinkID,
                    drinksDialog.Title,
                    drinksDialog.Alcoholic,
                    drinksDialog.Price,
                    drinksDialog.StockQuantity,
                    drinksDialog.Vat
                );

                DisplayDrinks();
            }
            else
            {
                MessageBox.Show("No selected items to edit!");
            }
        }

        private void deleteDrinkButton_Click(object sender, EventArgs e)
        {
            if (listViewDrinks.SelectedItems.Count > 0)
            {
                Drink drink = (Drink)listViewDrinks.SelectedItems[0].Tag;
                if (drink.ItemsSold > 0)
                {
                    MessageBox.Show("Cannot delete the item which was previously sold!");
                } else
                {
                    DeleteDrink(drink);
                    DisplayDrinks();
                }
            }
            else
            {
                MessageBox.Show("No selected items to delete!");
            }
        }

        private void listViewDrinks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnlDrinks_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
