using Microsoft.VisualBasic;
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

namespace SomerenUI
{
    public partial class VATControl : UserControl
    {
        private string selectedYear;
        private string selectedQuater;

        public VATControl()
        {
            InitializeComponent();
            FillYearOptions();
        }

        public void DisplayVAT()
        {
            List<Order> orders = GetOrders();
            DateTime quaterStart = GetQuaterStart(int.Parse(selectedYear), selectedQuater);
            DateTime quaterEnd = GetQuaterEnd(int.Parse(selectedYear), selectedQuater);

            DisplayQuaterRange(quaterStart, quaterEnd);
            DisplayVatValues();
            MessageBox.Show($"Calculation for year: {selectedYear}, and quater: {selectedQuater}!");
        }

        private void DisplayQuaterRange(DateTime quaterStart, DateTime queterEnd)
        {
            beginOfQuarterBox.Text = quaterStart.ToString();
            endOfQuarterBox.Text = queterEnd.ToString();
        }

        private void DisplayVatValues()
        {
            // here you have to use other sql queries to join orders with drinks
            // and calcuate all three vat values
        }

        private DateTime GetQuaterStart(int year, string quater)
        {
            // implement...
            return new DateTime();
        }

        private DateTime GetQuaterEnd(int year, string quater)
        {
            // implement...
            return new DateTime();
        }

        private void FillYearOptions()
        {
            yearBox.Items.Clear();

            List<int> years = GetOrderYears();
            foreach (int year in years)
            {
                yearBox.Items.Add(year);
            }
        }

        private List<int> GetOrderYears()
        {
            try
            {
                OrderService orderService = new OrderService();
                List<int> years = orderService.GetPossibleYears();
                return years;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading orders: " + e.Message);
                return null;
            }
        }

        private List<Order> GetOrders()
        {
            try
            {
                OrderService orderService = new OrderService();
                List<Order> orders = orderService.GetOrders();
                return orders;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the drinks: " + e.Message);
                return null;
            }
        }

        private void yearBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedYear = yearBox.GetItemText(yearBox.SelectedItem);
            if (selectedYear != null && selectedQuater != null) DisplayVAT();
        }

        private void quarterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedQuater = quarterBox.GetItemText(quarterBox.SelectedItem);
            if (selectedYear != null && selectedQuater != null) DisplayVAT();
        }
    }
}
