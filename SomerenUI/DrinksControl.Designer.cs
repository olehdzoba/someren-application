namespace SomerenUI
{
    partial class DrinksControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlDrinks = new System.Windows.Forms.Panel();
            this.addDrinkButton = new System.Windows.Forms.Button();
            this.editDrinkButton = new System.Windows.Forms.Button();
            this.deleteDrinkButton = new System.Windows.Forms.Button();
            this.pictureBoxDrinks = new System.Windows.Forms.PictureBox();
            this.listViewDrinks = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
            this.drinksLabel = new System.Windows.Forms.Label();
            this.pnlDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDrinks)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlDrinks
            // 
            this.pnlDrinks.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlDrinks.Controls.Add(this.addDrinkButton);
            this.pnlDrinks.Controls.Add(this.editDrinkButton);
            this.pnlDrinks.Controls.Add(this.deleteDrinkButton);
            this.pnlDrinks.Controls.Add(this.pictureBoxDrinks);
            this.pnlDrinks.Controls.Add(this.listViewDrinks);
            this.pnlDrinks.Controls.Add(this.drinksLabel);
            this.pnlDrinks.Location = new System.Drawing.Point(10, 12);
            this.pnlDrinks.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.pnlDrinks.Name = "pnlDrinks";
            this.pnlDrinks.Size = new System.Drawing.Size(1338, 775);
            this.pnlDrinks.TabIndex = 4;
            this.pnlDrinks.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDrinks_Paint_1);
            // 
            // addDrinkButton
            // 
            this.addDrinkButton.Location = new System.Drawing.Point(18, 534);
            this.addDrinkButton.Margin = new System.Windows.Forms.Padding(5);
            this.addDrinkButton.Name = "addDrinkButton";
            this.addDrinkButton.Size = new System.Drawing.Size(153, 46);
            this.addDrinkButton.TabIndex = 3;
            this.addDrinkButton.Text = "Add";
            this.addDrinkButton.UseVisualStyleBackColor = true;
            this.addDrinkButton.Click += new System.EventHandler(this.addDrinkButton_Click);
            // 
            // editDrinkButton
            // 
            this.editDrinkButton.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.editDrinkButton.Location = new System.Drawing.Point(721, 668);
            this.editDrinkButton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.editDrinkButton.Name = "editDrinkButton";
            this.editDrinkButton.Size = new System.Drawing.Size(191, 58);
            this.editDrinkButton.TabIndex = 4;
            this.editDrinkButton.Text = "Edit";
            this.editDrinkButton.UseVisualStyleBackColor = false;
            this.editDrinkButton.Click += new System.EventHandler(this.editDrinkButton_Click);
            // 
            // deleteDrinkButton
            // 
            this.deleteDrinkButton.Location = new System.Drawing.Point(740, 534);
            this.deleteDrinkButton.Margin = new System.Windows.Forms.Padding(5);
            this.deleteDrinkButton.Name = "deleteDrinkButton";
            this.deleteDrinkButton.Size = new System.Drawing.Size(153, 46);
            this.deleteDrinkButton.TabIndex = 5;
            this.deleteDrinkButton.Text = "Delete";
            this.deleteDrinkButton.UseVisualStyleBackColor = true;
            this.deleteDrinkButton.Click += new System.EventHandler(this.deleteDrinkButton_Click);
            // 
            // pictureBoxDrinks
            // 
            this.pictureBoxDrinks.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBoxDrinks.Location = new System.Drawing.Point(1150, 0);
            this.pictureBoxDrinks.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.pictureBoxDrinks.Name = "pictureBoxDrinks";
            this.pictureBoxDrinks.Size = new System.Drawing.Size(185, 205);
            this.pictureBoxDrinks.TabIndex = 2;
            this.pictureBoxDrinks.TabStop = false;
            // 
            // listViewDrinks
            // 
            this.listViewDrinks.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.listViewDrinks.FullRowSelect = true;
            this.listViewDrinks.Location = new System.Drawing.Point(22, 70);
            this.listViewDrinks.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.listViewDrinks.Name = "listViewDrinks";
            this.listViewDrinks.Size = new System.Drawing.Size(1093, 509);
            this.listViewDrinks.TabIndex = 1;
            this.listViewDrinks.UseCompatibleStateImageBehavior = false;
            this.listViewDrinks.View = System.Windows.Forms.View.Details;
            this.listViewDrinks.SelectedIndexChanged += new System.EventHandler(this.listViewDrinks_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Drink ID";
            this.columnHeader1.Width = 80;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Title";
            this.columnHeader2.Width = 160;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Alcoholic";
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Price";
            this.columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Stock Quantity";
            this.columnHeader5.Width = 120;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Stock Status";
            this.columnHeader6.Width = 140;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Items Sold";
            this.columnHeader7.Width = 100;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "VAT";
            // 
            // drinksLabel
            // 
            this.drinksLabel.AutoSize = true;
            this.drinksLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.drinksLabel.Location = new System.Drawing.Point(19, 11);
            this.drinksLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.drinksLabel.Name = "drinksLabel";
            this.drinksLabel.Size = new System.Drawing.Size(120, 48);
            this.drinksLabel.TabIndex = 0;
            this.drinksLabel.Text = "Drinks";
            // 
            // DrinksControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlDrinks);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "DrinksControl";
            this.Size = new System.Drawing.Size(1353, 792);
            this.pnlDrinks.ResumeLayout(false);
            this.pnlDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDrinks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDrinks;
        private System.Windows.Forms.PictureBox pictureBoxDrinks;
        private System.Windows.Forms.ListView listViewDrinks;
        private System.Windows.Forms.Label drinksLabel;
        private System.Windows.Forms.Button deleteDrinkButton;
        private System.Windows.Forms.Button editDrinkButton;
        private System.Windows.Forms.Button addDrinkButton;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
    }
}
