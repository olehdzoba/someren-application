using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class CashRegisterControl : UserControl
    {
        public CashRegisterControl()
        {
            InitializeComponent();
        }

        public void DisplayCashRegister()
        {
            DisplayStudents();
            DisplayDrinks();
        }

        private void DisplayStudents()
        {
            List<Student> students = GetStudents();
            if (students != null) RenderStudentsList(students);
        }

        private void DisplayDrinks()
        {
            List<Drink> drinks = GetDrinks();
            if (drinks != null) RenderDrinksList(drinks);
        }

        private List<Student> GetStudents()
        {
            try
            {
                StudentService studentService = new StudentService();
                List<Student> students = studentService.GetStudents();
                return students;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the students: " + e.Message);
                return null;
            }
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

        private void CreateOrder(int drinkid, int studentnumber)
        {
            try
            {
                OrderService orderService = new OrderService();

                orderService.CreateOrder(drinkid, studentnumber);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while creating an order: " + e.Message);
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
                MessageBox.Show("Something went wrong while updating a drink: " + e.Message);
            }
        }

        private void RenderStudentsList(List<Student> students)
        {
            listViewStudents.Items.Clear();

            foreach (Student student in students)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    student.StudentNumber.ToString(),
                    student.FirstName,
                    student.LastName
                });

                li.Tag = student;
                listViewStudents.Items.Add(li);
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
                    drink.Vat.ToString()
                });

                li.Tag = drink;
                listViewDrinks.Items.Add(li);
            }
        }

        private void listViewStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count > 0 && listViewDrinks.SelectedItems.Count > 0)
            {
                Drink drink = (Drink)listViewDrinks.SelectedItems[0].Tag;


                labelAmount.Text = "Amount to be paid: " + (drink.Price + (drink.Price * drink.Vat / 100));

                labelAmount.Visible = true;
                buttonCheckout.Visible = true;
            }
            else
            {
                labelAmount.Visible = false;
                buttonCheckout.Visible = false;
            }

        }

        private void listViewDrinks_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count > 0 && listViewDrinks.SelectedItems.Count > 0)
            {
                Drink drink = (Drink)listViewDrinks.SelectedItems[0].Tag;

                decimal totalAmount = drink.Price + (drink.Price * drink.Vat / 100);
                labelAmount.Text = $"Amount to be paid: {totalAmount:C2} (incl. VAT)";
                labelAmount.Visible = true;
                buttonCheckout.Visible = true;
            }
            else
            {
                labelAmount.Visible = false;
                buttonCheckout.Visible = false;
            }
        }

        private void buttonCheckout_Click(object sender, EventArgs e)
        {
            Drink drink = (Drink)listViewDrinks.SelectedItems[0].Tag;
            Student student = (Student)listViewStudents.SelectedItems[0].Tag;

            if (drink.StockQuantity == 0)
            {
                MessageBox.Show("Drinks are out of stock!");
            }
            else
            {
                CreateOrder(drink.DrinkID, student.StudentNumber);
                UpdateDrink(drink.DrinkID, drink.Title, drink.Alcoholic, drink.Price, drink.StockQuantity - 1, drink.Vat);
                DisplayDrinks();
                labelAmount.Visible = false;
                buttonCheckout.Visible = false;
                MessageBox.Show("The purchase has been completed successfully!");
            }
        }
    }
}
