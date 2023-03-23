using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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

            listViewDrinks.FullRowSelect = true;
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
                bool isValid = ValidateDrinkProperties(title, price, stockQuantity, vat);
                if (!isValid) return;

                DrinkService drinkService = new DrinkService();
                drinkService.CreateDrink(title, alcoholic, price, stockQuantity, vat);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while creating a drink: " + e.Message);
            }
        }

        private void UpdateDrink(Drink drink, string title, bool alcoholic, decimal price, int stockQuantity, int vat)
        {
            try
            {
                bool isValid = ValidateDrinkProperties(title, price, stockQuantity, vat);
                if (!isValid) return; 

                DrinkService drinkService = new DrinkService();
                drinkService.UpdateDrink(drink, title, alcoholic, price, stockQuantity, vat);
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

        private bool ValidateDrinkProperties(string title, decimal price, int stockQuantity, int vat)
        {
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Title is invalid");
                return false;
            }

            if (price < 0) {
                MessageBox.Show("Price is invalid");
                return false;
            }

            if (stockQuantity < 0)
            {
                MessageBox.Show("Stock quantity is invalid");
                return false;
            }

            if (vat < 0)
            {
                MessageBox.Show("VATis invalid");
                return false;
            }

            return true;
        }

        private void RenderDrinksList(List<Drink> drinks)
        {

            listViewDrinks.Clear();

            listViewDrinks.View = View.Details;
            listViewDrinks.Columns.Add("Drink Id", 150);
            listViewDrinks.Columns.Add("Title", 150);
            listViewDrinks.Columns.Add("Alcoholic", 150);
            listViewDrinks.Columns.Add("Price", 200);
            listViewDrinks.Columns.Add("Stock Quantity", 200);
            listViewDrinks.Columns.Add("Stock Status", 200);
            listViewDrinks.Columns.Add("Items Sold", 100);
            listViewDrinks.Columns.Add("VAT", 200);

            foreach (Drink drink in drinks)
            {
                ListViewItem li = new ListViewItem(drink.DrinkID.ToString());

                li.SubItems.Add(drink.Title);
                li.SubItems.Add(drink.IsAlcoholic ? "Yes" : "No");
                li.SubItems.Add(drink.Price.ToString("F2"));
                li.SubItems.Add(drink.StockQuantity.ToString());
                li.SubItems.Add(drink.StockQuantity < 10 ? drink.StockQuantity == 0 ? "Depleted" : "Stock nearly depleted" : "Stock sufficient");
                li.SubItems.Add(drink.ItemsSold.ToString());
                li.SubItems.Add(drink.Vat.ToString());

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

            CreateDrink(
                drinksDialog.Title, 
                drinksDialog.IsAlcoholic, 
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
                drinksDialog.IsAlcoholic = drink.IsAlcoholic;
                drinksDialog.Price = drink.Price;
                drinksDialog.StockQuantity = drink.StockQuantity;
                drinksDialog.Vat = drink.Vat;

                drinksDialog.ShowDialog(this);

                UpdateDrink(
                    drink,
                    drinksDialog.Title,
                    drinksDialog.IsAlcoholic,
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
                DeleteDrink(drink);
                DisplayDrinks();
            } else
            {
                MessageBox.Show("No selected items to delete!");
            }
        }

        private void pnlDrinks_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listViewDrinks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
