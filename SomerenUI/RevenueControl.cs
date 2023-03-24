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

namespace SomerenUI
{
    public partial class RevenueControl : UserControl
    {
        public RevenueControl()
        {
            InitializeComponent();
        }

        private void buttonGetRevenue_Click(object sender, EventArgs e)
        {
            DateTime startDate = DatePickerStartDate.Value.Date;
            DateTime endDate = DatePickerEndDate.Value.Date;

            // Check if start date is yesterday or the day before yesterday
            if (startDate < DateTime.Today.AddDays(-2))
            {
                MessageBox.Show("Please select a start date that is yesterday or the day before yesterday.");
                return;
            }

            // Check if end date is not in the future and not before the start date
            if (endDate > DateTime.Today || endDate < startDate)
            {
                MessageBox.Show("Please select an end date that is today or earlier, and not earlier than the start date.");
                return;
            }

            var data = new RevenueService().GetRevenue(startDate, endDate);
            var culture = new CultureInfo("en-GB");

            displayTotalsales.Text = data.TotalSales.ToString("C", culture);
            DisplayTurnover.Text = data.TurnOver.ToString("C", culture);
            DisplayNumberpeople.Text = data.TotalCustomer.ToString();
        }
    }
}
