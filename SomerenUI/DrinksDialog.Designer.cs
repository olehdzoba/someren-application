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
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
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
            this.pnlDialogDrinks.Controls.Add(this.label5);
            this.pnlDialogDrinks.Controls.Add(this.label4);
            this.pnlDialogDrinks.Controls.Add(this.label3);
            this.pnlDialogDrinks.Controls.Add(this.label2);
            this.pnlDialogDrinks.Controls.Add(this.label6);
            this.pnlDialogDrinks.Controls.Add(this.submitButton);
            this.pnlDialogDrinks.Controls.Add(this.comboBoxAlcoholic);
            this.pnlDialogDrinks.Controls.Add(this.textBoxVat);
            this.pnlDialogDrinks.Controls.Add(this.textBoxStockQuantity);
            this.pnlDialogDrinks.Controls.Add(this.textBoxPrice);
            this.pnlDialogDrinks.Controls.Add(this.textBoxTitle);
            this.pnlDialogDrinks.Location = new System.Drawing.Point(12, 12);
            this.pnlDialogDrinks.Name = "pnlDialogDrinks";
            this.pnlDialogDrinks.Size = new System.Drawing.Size(436, 334);
            this.pnlDialogDrinks.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(68, 218);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "VAT";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(64, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "StockQuantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(64, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Alcoholic";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(64, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Price";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(64, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Title";
            // 
            // submitButton
            // 
            this.submitButton.Location = new System.Drawing.Point(68, 277);
            this.submitButton.Name = "submitButton";
            this.submitButton.Size = new System.Drawing.Size(306, 29);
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
            this.comboBoxAlcoholic.Location = new System.Drawing.Point(198, 114);
            this.comboBoxAlcoholic.Name = "comboBoxAlcoholic";
            this.comboBoxAlcoholic.Size = new System.Drawing.Size(151, 28);
            this.comboBoxAlcoholic.TabIndex = 10;
            // 
            // textBoxVat
            // 
            this.textBoxVat.Location = new System.Drawing.Point(198, 211);
            this.textBoxVat.Name = "textBoxVat";
            this.textBoxVat.Size = new System.Drawing.Size(125, 27);
            this.textBoxVat.TabIndex = 9;
            // 
            // textBoxStockQuantity
            // 
            this.textBoxStockQuantity.Location = new System.Drawing.Point(198, 164);
            this.textBoxStockQuantity.Name = "textBoxStockQuantity";
            this.textBoxStockQuantity.Size = new System.Drawing.Size(125, 27);
            this.textBoxStockQuantity.TabIndex = 8;
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(198, 72);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(125, 27);
            this.textBoxPrice.TabIndex = 6;
            // 
            // textBoxTitle
            // 
            this.textBoxTitle.Location = new System.Drawing.Point(198, 27);
            this.textBoxTitle.Name = "textBoxTitle";
            this.textBoxTitle.Size = new System.Drawing.Size(125, 27);
            this.textBoxTitle.TabIndex = 5;
            // 
            // DrinksDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(461, 354);
            this.Controls.Add(this.pnlDialogDrinks);
            this.Name = "DrinksDialog";
            this.Text = "Drinks Dialog";
            this.pnlDialogDrinks.ResumeLayout(false);
            this.pnlDialogDrinks.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDialogDrinks;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button submitButton;
        private System.Windows.Forms.ComboBox comboBoxAlcoholic;
        private System.Windows.Forms.TextBox textBoxVat;
        private System.Windows.Forms.TextBox textBoxStockQuantity;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.TextBox textBoxTitle;
    }
}