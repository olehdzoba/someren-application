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
            DatePickerStartDate.MaxDate = DateTime.Now;
            DatePickerEndDate.MaxDate = DateTime.Now;
        }

        private void buttonGetRevenue_Click(object sender, EventArgs e)
        {
            DateTime startDate = DatePickerStartDate.Value.Date;
            DateTime endDate = DatePickerEndDate.Value.Date;            

            var data = new RevenueService().GetRevenue(startDate, endDate);
            var culture = new CultureInfo("en-GB");

            displayTotalsales.Text = data.TotalSales.ToString("C", culture);
            DisplayTurnover.Text = data.TurnOver.ToString("C", culture);
            DisplayNumberpeople.Text = data.TotalCustomer.ToString();
        }

        private void DatePickerStartDate_ValueChanged(object sender, EventArgs e)
        {
            DatePickerEndDate.MinDate = DatePickerStartDate.Value;
        }
    }
}
