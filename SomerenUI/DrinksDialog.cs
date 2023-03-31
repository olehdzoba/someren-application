using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SomerenModel;

namespace SomerenUI
{
    public partial class DrinksDialog : Form
    {
        public DrinksDialog()
        {
            InitializeComponent();
            Submitted = false;
        }

        public string Title
        {
            get
            {
                return textBoxTitle.Text;
            }
            set
            {
                textBoxTitle.Text = value;
            }
        }

        public decimal Price
        {
            get
            {
                try
                {
                    return decimal.Parse(textBoxPrice.Text);
                } catch
                {
                    return -1;
                }
            }
            set
            {
                textBoxPrice.Text = value.ToString();
            }
        }

        public bool Alcoholic
        {
            get
            {
                return comboBoxAlcoholic.Text == "Yes";
            } 
            set
            {
                comboBoxAlcoholic.Text = value ? "Yes" : "No"; 
            }
        }

        public int StockQuantity
        {
            get
            {
                try
                {
                    return int.Parse(textBoxStockQuantity.Text);
                } catch
                {
                    return -1;
                }
            }
            set
            {
                textBoxStockQuantity.Text = value.ToString();
            }
        }

        public int Vat
        {
            get
            {
                try
                {
                    return int.Parse(textBoxVat.Text);
                }
                catch
                {
                    return -1;
                }
            }
            set
            {
                textBoxVat.Text = value.ToString();
            }
        }

        public bool Submitted { get; private set; }

        public void SetAddButton()
        {
            submitButton.Text = "Add drink";
        }

        public void SetEditButton()
        {
            submitButton.Text = "Edit drink";
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            Submitted = true;
            Close();
        }

        private void pnlDialogDrinks_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
