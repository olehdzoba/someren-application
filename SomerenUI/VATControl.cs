using SomerenService;
using System;
using System.Collections.Generic;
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

                VATlowBox.Text = $"{Math.Round(nonAlcoholic, 2):C2}";
                VAThighBox.Text = $"{Math.Round(alcoholic, 2):C2}";
                decimal totalVat = Math.Round(nonAlcoholic, 2) + Math.Round(alcoholic, 2);

                TotalVATBox.Text = $"{totalVat:C2}";

                if (nonAlcoholic == 0)
                {
                    VATlowBox.Text = $"No non-alcoholic drinks were sold in this quater";
                }
                if (alcoholic == 0)
                {
                    VAThighBox.Text = $"No alcoholic drinks were sold in this quater";
                }
                if (nonAlcoholic == 0 && alcoholic == 0)
                {
                    TotalVATBox.Text = $"No VAT to be payed";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while calculating VAT: " + ex.Message);
            }
        }

        private DateTime GetQuaterStart(string selectedYear, string quater)
        {
            int year = int.Parse(selectedYear);
            
            if (quater == "Quater 1")
                return new DateTime(year, 01, 01);
            else if (quater == "Quater 2")
                return new DateTime(year, 04, 01);
            else if (quater == "Quater 3")
                return new DateTime(year, 07, 01);
            else
                return new DateTime(year, 10, 01);
        }

        private DateTime GetQuaterEnd(string selectedYear, string quater)
        {

            int year = int.Parse(selectedYear);

            if (quater == "Quater 1")
                return new DateTime(year, 03, 31);
            else if (quater == "Quater 2")
                return new DateTime(year, 06, 30);
            else if (quater == "Quater 3")
                return new DateTime(year, 09, 30);
            else
                return new DateTime(year, 12, 31);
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
