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
        public VATControl()
        {
            InitializeComponent();
            List<DateTime> years = GetDates();
            
            yearBox.Items.Add(years.Distinct().ToList());


            //for (int i = 0; i < years.Count; i++)
            //{

            //    yearBox.Items.Add(years[i].Year);
            //}
            
        }

        public void DisplayVAT()
        {
            List<Order> orders = GetOrders();
        }

        private List<DateTime> GetDates()
        {
            try
            {
                OrderService orderService = new OrderService();
                List<DateTime> dates = orderService.GetDates();
                return dates;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the drinks: " + e.Message);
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

        }

        private void quarterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            beginOfQuarterBox.Text = yearBox.Text + quarterBox.Text;
        }
    }
}
