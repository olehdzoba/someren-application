using System;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using SomerenModel.CashRegister.Models;
using SomerenModel;
using SomerenService;

public partial class CashRegisterControl : UserControl
{


    private List<Student> _students;
    private List<Drink> _drinks;


    public CashRegisterControl()
    {
        InitializeComponent();
        LoadStudents();
        LoadDrinks();
    }

    private void LoadStudents()
    {
        _students = StudentService.GetAllStudents().ToList();
        studentsListBox.DataSource = _students;
        studentsListBox.DisplayMember = "Name";
    }

    private void LoadDrinks()
    {
        _drinks = DrinkService.GetAllDrinks().ToList();
        drinksListBox.DataSource = _drinks;
        drinksListBox.DisplayMember = "DisplayText";
    }

    private void checkoutButton_Click(object sender, EventArgs e)
    {
        var selectedStudent = (Student)studentsListBox.SelectedItem;
        var selectedDrink = (Drink)drinksListBox.SelectedItem;

        if (selectedStudent == null || selectedDrink == null)
        {
            MessageBox.Show("Please select both a student and a drink to proceed.");
            return;
        }

        var amountToPay = selectedDrink.Price;
        MessageBox.Show($"Amount to be paid: {amountToPay:C}");

        var voucher = new Voucher { Value = amountToPay };
        var order = new Order { StudentNumber = selectedStudent.Number, DrinkId = selectedDrink.Id };

        OrderService.CreateOrder(order);
        VoucherService.CreateVoucher(voucher);

        // Clear selections in list boxes
        studentsListBox.ClearSelected();
        drinksListBox.ClearSelected();
    }

    private void InitializeComponent()
    {
            this.SuspendLayout();
            // 
            // CashRegisterControl
            // 
            this.Name = "CashRegisterControl";
            this.Load += new System.EventHandler(this.CashRegisterControl_Load);
            this.ResumeLayout(false);

    }

    private void CashRegisterControl_Load(object sender, EventArgs e)
    {

    }
}

