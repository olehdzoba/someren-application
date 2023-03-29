using Microsoft.VisualBasic;
using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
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
            DateTime quaterStart = GetQuaterStart(selectedYear, selectedQuater);
            DateTime quaterEnd = GetQuaterEnd(selectedYear, selectedQuater);

            DisplayQuaterRange(quaterStart, quaterEnd);
            DisplayVatValues(quaterStart, quaterEnd);
        }

        private void DisplayQuaterRange(DateTime quaterStart, DateTime queterEnd)
        {
            beginOfQuarterBox.Text = quaterStart.ToString("dd-MM-yyyy");
            endOfQuarterBox.Text = queterEnd.ToString("dd-MM-yyyy");
        }

        private void DisplayVatValues(DateTime quaterStart, DateTime queterEnd)
        {
            try
            {
                DrinkService drinkService = new DrinkService();
                decimal alcoholic = drinkService.CaclulatVatInRange(quaterStart, queterEnd, true);
                decimal nonAlcoholic = drinkService.CaclulatVatInRange(quaterStart, queterEnd, false);

                VAThighBox.Text = $"{alcoholic:C2}";
                VATlowBox.Text = $"{nonAlcoholic:C2}";
                TotalVATBox.Text = $"{alcoholic + nonAlcoholic:C2}";

                if (alcoholic == 0)
                {
                    VAThighBox.Text = $"No alco was selled in this quart";
                }
                if (nonAlcoholic == 0)
                {
                    VATlowBox.Text = $"No noalco was selled in this quart";
                }
                if (nonAlcoholic == 0 && alcoholic == 0)
                {
                    TotalVATBox.Text = $"No vat has to be payed";
                }
                // verify with rubrics: 
                /*
                The VAT calculation is shown immediately after the menu button has been loaded. - 1
                The report The report looks as the example given in the assignment. - 1
                The query does not use SELECT * FROM. Once the date is changed (quarter and year selector), the rest of the screen
                is automatically recalculated without the Form having to be reloaded. - 1
                The application either does not allow the selection of invalid dates/periods or gives the user feedback if they have
                chosen an invalid date and/or period. All figures are preceded by the euro symbol (€) and are rounded off to two
                decimal places. All monetary amounts use periods (.) for decimals and commas (.) for thousands. The dates used are
                displayed in order of size (dd-mm-yyyy). - 1
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while calculating VAT: " + ex.Message);
            }
        }

        private DateTime GetQuaterStart(string selectedYear, string quater)
        {
            int year = int.Parse(selectedYear);

            DateTime quarter1Start = new DateTime(year, 01, 01);
            DateTime quarter2Start = new DateTime(year, 04, 01);
            DateTime quarter3Start = new DateTime(year, 07, 01);
            DateTime quarter4Start = new DateTime(year, 10, 01);

            if (quater == "Quater 1")
                return quarter1Start;
            else if (quater == "Quater 2")
                return quarter2Start;
            else if (quater == "Quater 3")
                return quarter3Start;
            else
                return quarter4Start;
        }

        private DateTime GetQuaterEnd(string selectedYear, string quater)
        {

            int year = int.Parse(selectedYear);

            DateTime quarter1End = new DateTime(year, 03, 31);
            DateTime quarter2End = new DateTime(year, 06, 30);
            DateTime quarter3End = new DateTime(year, 09, 30);
            DateTime quarter4End = new DateTime(year, 12, 31);

            if (quater == "Quater 1")
                return quarter1End;
            else if (quater == "Quater 2")
                return quarter2End;
            else if (quater == "Quater 3")
                return quarter3End;
            else
                return quarter4End;
        }

        private void FillYearOptions()
        {
            yearBox.Items.Clear();

            List<int> years = GetOrderYears();
            years.Sort();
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
