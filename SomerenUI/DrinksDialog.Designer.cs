namespace SomerenUI
{
    partial class DrinksDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlDialogDrinks = new System.Windows.Forms.Panel();
            this.vatLabel = new System.Windows.Forms.Label();
            this.stockQuantityLabel = new System.Windows.Forms.Label();
            this.alcoholicLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.submitButton = new System.Windows.Forms.Button();
            this.comboBoxAlcoholic = new System.Windows.Forms.ComboBox();
            this.textBoxVat = new System.Windows.Forms.TextBox();
            this.textBoxStockQuantity = new System.Windows.Forms.TextBox();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.textBoxTitle = new System.Windows.Forms.TextBox();
            this.pnlDialogDrinks.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDialogDrinks
            // 
            this.pnlDialogDrinks.Controls.Add(this.vatLabel);
            this.pnlDialogDrinks.Controls.Add(this.stockQuantityLabel);
            this.pnlDialogDrinks.Controls.Add(this.alcoholicLabel);
            this.pnlDialogDrinks.Controls.Add(this.priceLabel);
            this.pnlDialogDrinks.Controls.Add(this.titleLabel);
            this.pnlDialogDrinks.Controls.Add(this.submitButton);
            this.pnlDialogDrinks.Controls.Add(this.comboBoxAlcoholic);
            this.pnlDialogDrinks.Controls.Add(this.textBoxVat);
            this.pnlDialogDrinks.Controls.Add(this.textBoxStockQuantity);
            this.pnlDialogDrinks.Controls.Add(this.textBoxPrice);
            this.pnlDialogDrinks.Controls.Add(this.textBoxTitle);
            this.pnlDialogDrinks.Location = new System.Drawing.Point(15, 15);
            this.pnlDialogDrinks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDialogDrinks.Name = "pnlDialogDrinks";
            this.pnlDialogDrinks.Size = new System.Drawing.Size(545, 418);
            this.pnlDialogDrinks.TabIndex = 16;
            this.pnlDialogDrinks.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDialogDrinks_Paint);
            // 
            // vatLabel
            // 
            this.vatLabel.AutoSize = true;
            this.vatLabel.Location = new System.Drawing.Point(85, 272);
            this.vatLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.vatLabel.Name = "vatLabel";
            this.vatLabel.Size = new System.Drawing.Size(42, 25);
            this.vatLabel.TabIndex = 4;
            this.vatLabel.Text = "VAT";
            // 
            // stockQuantityLabel
            // 
            this.stockQuantityLabel.AutoSize = true;
            this.stockQuantityLabel.Location = new System.Drawing.Point(80, 209);
            this.stockQuantityLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.stockQuantityLabel.Name = "stockQuantityLabel";
            this.stockQuantityLabel.Size = new System.Drawing.Size(123, 25);
            this.stockQuantityLabel.TabIndex = 3;
            this.stockQuantityLabel.Text = "StockQuantity";
            // 
            // alcoholicLabel
            // 
            this.alcoholicLabel.AutoSize = true;
            this.alcoholicLabel.Location = new System.Drawing.Point(80, 152);
            this.alcoholicLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.alcoholicLabel.Name = "alcoholicLabel";
            this.alcoholicLabel.Size = new System.Drawing.Size(84, 25);
            this.alcoholicLabel.TabIndex = 2;
            this.alcoholicLabel.Text = "Alcoholic";
            // 
            // priceLabel
            // 
            this.priceLabel.AutoSize = true;
            this.priceLabel.Location = new System.Drawing.Point(80, 94);
            this.priceLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(49, 25);
            this.priceLabel.TabIndex = 1;
            this.priceLabel.Text = "Price";
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Location = new System.Drawing.Point(80, 34);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(44, 25);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Title";
            // 
            // submitButton
            // 
            this.submitButton.Location = new System.Drawing.Point(85, 346);
            this.submitButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.submitButton.Name = "submitButton";
            this.submitButton.Size = new System.Drawing.Size(382, 36);
            this.submitButton.TabIndex = 11;
            this.submitButton.Text = "Add drink";
            this.submitButton.UseVisualStyleBackColor = true;
            this.submitButton.Click += new System.EventHandler(this.submitButton_Click);
            // 
            // comboBoxAlcoholic
            // 
            this.comboBoxAlcoholic.FormattingEnabled = true;
            this.comboBoxAlcoholic.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.comboBoxAlcoholic.Location = new System.Drawing.Point(248, 142);
            this.comboBoxAlcoholic.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxAlcoholic.Name = "comboBoxAlcoholic";
            this.comboBoxAlcoholic.Size = new System.Drawing.Size(188, 33);
            this.comboBoxAlcoholic.TabIndex = 10;
            // 
            // textBoxVat
            // 
            this.textBoxVat.Location = new System.Drawing.Point(248, 264);
            this.textBoxVat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxVat.Name = "textBoxVat";
            this.textBoxVat.Size = new System.Drawing.Size(155, 31);
            this.textBoxVat.TabIndex = 9;
            // 
            // textBoxStockQuantity
            // 
            this.textBoxStockQuantity.Location = new System.Drawing.Point(248, 205);
            this.textBoxStockQuantity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxStockQuantity.Name = "textBoxStockQuantity";
            this.textBoxStockQuantity.Size = new System.Drawing.Size(155, 31);
            this.textBoxStockQuantity.TabIndex = 8;
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(248, 90);
            this.textBoxPrice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(155, 31);
            this.textBoxPrice.TabIndex = 6;
            // 
            // textBoxTitle
            // 
            this.textBoxTitle.Location = new System.Drawing.Point(248, 34);
            this.textBoxTitle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxTitle.Name = "textBoxTitle";
            this.textBoxTitle.Size = new System.Drawing.Size(155, 31);
            this.textBoxTitle.TabIndex = 5;
            // 
            // DrinksDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(576, 442);
            this.Controls.Add(this.pnlDialogDrinks);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "DrinksDialog";
            this.Text = "Drinks Dialog";
            this.pnlDialogDrinks.ResumeLayout(false);
            this.pnlDialogDrinks.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDialogDrinks;
        private System.Windows.Forms.Label vatLabel;
        private System.Windows.Forms.Label stockQuantityLabel;
        private System.Windows.Forms.Label alcoholicLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button submitButton;
        private System.Windows.Forms.ComboBox comboBoxAlcoholic;
        private System.Windows.Forms.TextBox textBoxVat;
        private System.Windows.Forms.TextBox textBoxStockQuantity;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.TextBox textBoxTitle;
    }
}