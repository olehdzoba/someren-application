using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace SomerenUI
{
    public partial class RevenueControl : UserControl
    {
        public RevenueControl()
        {
            InitializeComponent();
            DatePickerStartDate.MaxDate = DateTime.Now;
            DatePickerEndDate.MaxDate = DateTime.Now;
        }

        private Revenue GetRevenue(DateTime startTime, DateTime endTime)
        {
            try
            {
                RevenueService revenueService = new RevenueService();
                return revenueService.GetRevenue(startTime, endTime);
            } catch (Exception e)
            {
                MessageBox.Show("Something went wrong while calculating the revenue: " + e.Message);
                return null;
            }
        }

        private void DatePickerStartDate_ValueChanged(object sender, EventArgs e)
            {
            DatePickerEndDate.MinDate = DatePickerStartDate.Value;
            }

        private void DatePickerEndDate_ValueChanged(object sender, EventArgs e)
            {
            DateTime startDate = DatePickerStartDate.Value.Date;
            DateTime endDate = DatePickerEndDate.Value.Date;

            Revenue revenue = GetRevenue(startDate, endDate);
            if (revenue == null) return; 

            displayTotalsales.Text = revenue.Sales.ToString();
            DisplayTurnover.Text = revenue.Turnover.ToString("C2", CultureInfo.CurrentCulture);
            DisplayNumberpeople.Text = revenue.TotalCustomer.ToString();
        }
    }
}
