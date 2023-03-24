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
    public class CashRegisterControl
    {
        private Database db;  
        private List<Student> students;
        private List<Drink> drinks;
        private Student selectedStudent;
        private Drink selectedDrink;

        public CashRegisterControl()
        {
            db = new Database();  
            students = db.GetStudents();  
            drinks = db.GetDrinks();  
            selectedStudent = null;
            selectedDrink = null;
        }

        public void DisplayStudents(ListBox studentListBox)
        {
            studentListBox.Items.Clear();  
            foreach (Student student in students)
            {
                studentListBox.Items.Add(student.FullName);  
            }
        }

        public void DisplayDrinks(ListBox drinkListBox)
        {
            drinkListBox.Items.Clear(); 
            foreach (Drink drink in drinks)
            {
                string drinkName = drink.Title;
                string drinkPrice = drink.Price.ToString("C2"); 
                string drinkStock = drink.StockQuantity.ToString();
                string drinkType = drink.IsAlcoholic ? "Alcoholic" : "Non-Alcoholic";
                string drinkText = $"{drinkName} ({drinkType}) - {drinkPrice} ({drinkStock})";
                drinkListBox.Items.Add(drinkText);  
            }
        }

        public void SelectStudent(ListBox studentListBox)
        {
            int selectedIndex = studentListBox.SelectedIndex;
            if (selectedIndex != -1)
            {
                selectedStudent = students[selectedIndex]; 
            }
        }

        public void SelectDrink(ListBox drinkListBox)
        {
            int selectedIndex = drinkListBox.SelectedIndex;
            if (selectedIndex != -1)
            {
                selectedDrink = drinks[selectedIndex]; 
            }
        }

        public void Checkout(Label amountLabel)
        {
            if (selectedStudent != null && selectedDrink != null)
            {
                decimal amount = selectedDrink.Price; 
                if (selectedDrink.IsAlcoholic)
                {
                    amount *= 1.10m; 
                }
                amountLabel.Text = amount.ToString("C2");  
                db.AddSale(selectedStudent, selectedDrink, amount);  
                selectedStudent = null;  
                selectedDrink = null; 
                amountLabel.Text = "";  
            }
        }
    }
}

