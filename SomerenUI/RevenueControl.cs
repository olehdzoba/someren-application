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
        private DateTime firstOrderDate;
        private DateTime lastOrderDate;

        public RevenueControl()
        {
            InitializeComponent();
            
            OrderService orderService = new OrderService();

            firstOrderDate = orderService.GetFirstOrderTime();
            lastOrderDate = orderService.GetLastOrderTime();

            DatePickerStartDate.MinDate = firstOrderDate;
            DatePickerEndDate.MinDate = firstOrderDate;

            DatePickerStartDate.MaxDate = lastOrderDate;
            DatePickerEndDate.MaxDate = lastOrderDate;

            DatePickerStartDate.Value = firstOrderDate;
            DatePickerEndDate.Value = lastOrderDate;

            DisplayRevenue();
        }

        private void DisplayRevenue()
        {
            DateTime startDate = DatePickerStartDate.Value;
            DateTime endDate = DatePickerEndDate.Value;

            Revenue revenue = GetRevenue(startDate, endDate);
            if (revenue == null) return;

            displayTotalsales.Text = revenue.Sales.ToString();
            DisplayTurnover.Text = revenue.Turnover.ToString("C2");
            DisplayNumberpeople.Text = revenue.TotalCustomer.ToString();
        }

        private Revenue GetRevenue(DateTime startTime, DateTime endTime)
        {
            try
            {
                TimetableService timetableService = new TimetableService();
                RevenueService revenueService = new RevenueService();

                return revenueService.GetRevenue(startTime, endTime);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while calculating the revenue: " + e.Message);
                return null;
            }
        }

        private void DatePickerStartDate_CloseUp(object sender, EventArgs e)
        {
            DatePickerEndDate.MinDate = DatePickerStartDate.Value;
            DisplayRevenue();
        }

        private void DatePickerEndDate_CloseUp(object sender, EventArgs e)
        {
            DatePickerStartDate.MaxDate = DatePickerEndDate.Value;
            DisplayRevenue();
        }
    }
}
