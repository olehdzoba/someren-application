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
using static System.Windows.Forms.LinkLabel;

namespace SomerenUI
{
    public partial class CashRegisterControl : UserControl
    {
        public CashRegisterControl()
        {
            InitializeComponent();
        }

        public void DisplayCashRegister_Students()
        {
            List<Student> students = GetStudents();
            if (students != null) RenderStudentsList(students);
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

        /* private void RenderStudentsList(List<Student> students)
        {
            listViewStudents.Items.Clear();

            //listViewStudents.View = View.Details;
            //listViewStudents.Columns.Add("Student Number", 150);
            //listViewStudents.Columns.Add("First Name", 200);
            //listViewStudents.Columns.Add("Last Name", 200);

            foreach (Student student in students)
            {

                ListViewItem li = new ListViewItem(student.StudentNumber.ToString());
                li.SubItems.Add(student.FirstName);
                li.SubItems.Add(student.LastName);

                li.Tag = student;
                listViewStudents.Items.Add(li);
            }
        } */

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




        public void DisplayCashRegister_Drinks()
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
   
            private void RenderDrinksList(List<Drink> drinks)
            {

                listViewDrinks.Items.Clear();

                //listViewDrinks.View = View.Details;
                //listViewDrinks.Columns.Add("Drink Id", 150);
                //listViewDrinks.Columns.Add("Title", 150);
                //listViewDrinks.Columns.Add("Alcoholic", 150);
                //listViewDrinks.Columns.Add("Price", 200);
                //listViewDrinks.Columns.Add("Stock Quantity", 200);
                //listViewDrinks.Columns.Add("Stock Status", 200);
                //listViewDrinks.Columns.Add("Items Sold", 100);
                //listViewDrinks.Columns.Add("VAT", 200);

                foreach (Drink drink in drinks)
                {
                    ListViewItem li = new ListViewItem(drink.DrinkID.ToString());

                    li.SubItems.Add(drink.Title);
                    li.SubItems.Add(drink.Alcoholic ? "Yes" : "No");
                    li.SubItems.Add(drink.Price.ToString("F2"));
                    li.SubItems.Add(drink.StockQuantity.ToString());
                   // li.SubItems.Add(drink.StockQuantity < 10 ? drink.StockQuantity == 0 ? "Depleted" : "Stock nearly depleted" : "Stock sufficient");

                    // TODO: fix later, feels hacky a little bit
                   //li.SubItems.Add(drink.ItemsSold.ToString());
                    li.SubItems.Add(drink.Vat.ToString());

                    li.Tag = drink;
                    listViewDrinks.Items.Add(li);
                }
            }


        private void listViewStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count > 0 && listViewDrinks.SelectedItems.Count > 0)
            {
                Drink drink = (Drink)listViewDrinks.SelectedItems[0].Tag;


                labelAmount.Text = "Amount to be paid: " + (drink.Price+(drink.Price*drink.Vat/100));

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


                labelAmount.Text = "Amount to be paid: " +  (drink.Price + (drink.Price * drink.Vat / 100));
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
                DisplayCashRegister_Drinks();
                labelAmount.Visible = false;
                buttonCheckout.Visible = false;
                MessageBox.Show("The purchase has been completed successfully!");

                // CreateOrder(drinkid, null, null, DateTime.Now, 1);
                // UpdateDrink(drinkid, title, alcoholic, val, stock - 1, vat);

            }
        }

        /* private void CreateOrder(int orderid, int )
        {
            try
            {
                VoucherService voucherService = new VoucherService();

                voucherService.CreateVoucher(value, buyerid);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while creating a drink: " + e.Message);
            }
        } */
        private void CreateOrder(int drinkid, int studentnumber)
        {
            try
            {
                OrderService orderService = new OrderService();

                orderService.CreateOrder( drinkid, studentnumber);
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
                MessageBox.Show("Something went wrong while creating a drink: " + e.Message);
            }
        }

        private void pnlStudents_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CashRegisterControl_Load(object sender, EventArgs e)
        {

        }
    }
}
