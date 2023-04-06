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
            pnlDrinks = new System.Windows.Forms.Panel();
            addDrinkButton = new System.Windows.Forms.Button();
            editDrinkButton = new System.Windows.Forms.Button();
            deleteDrinkButton = new System.Windows.Forms.Button();
            pictureBoxDrinks = new System.Windows.Forms.PictureBox();
            listViewDrinks = new System.Windows.Forms.ListView();
            columnHeader1 = new System.Windows.Forms.ColumnHeader();
            columnHeader2 = new System.Windows.Forms.ColumnHeader();
            columnHeader3 = new System.Windows.Forms.ColumnHeader();
            columnHeader4 = new System.Windows.Forms.ColumnHeader();
            columnHeader5 = new System.Windows.Forms.ColumnHeader();
            columnHeader6 = new System.Windows.Forms.ColumnHeader();
            columnHeader7 = new System.Windows.Forms.ColumnHeader();
            columnHeader8 = new System.Windows.Forms.ColumnHeader();
            drinksLabel = new System.Windows.Forms.Label();
            pnlDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDrinks).BeginInit();
            SuspendLayout();
            // 
            // pnlDrinks
            // 
            pnlDrinks.BackColor = System.Drawing.SystemColors.ActiveCaption;
            pnlDrinks.Controls.Add(addDrinkButton);
            pnlDrinks.Controls.Add(editDrinkButton);
            pnlDrinks.Controls.Add(deleteDrinkButton);
            pnlDrinks.Controls.Add(pictureBoxDrinks);
            pnlDrinks.Controls.Add(listViewDrinks);
            pnlDrinks.Controls.Add(drinksLabel);
            pnlDrinks.Location = new System.Drawing.Point(8, 10);
            pnlDrinks.Margin = new System.Windows.Forms.Padding(4);
            pnlDrinks.Name = "pnlDrinks";
            pnlDrinks.Size = new System.Drawing.Size(1070, 620);
            pnlDrinks.TabIndex = 4;
            // 
            // addDrinkButton
            // 
            addDrinkButton.Location = new System.Drawing.Point(18, 531);
            addDrinkButton.Margin = new System.Windows.Forms.Padding(4);
            addDrinkButton.Name = "addDrinkButton";
            addDrinkButton.Size = new System.Drawing.Size(160, 40);
            addDrinkButton.TabIndex = 3;
            addDrinkButton.Text = "Add";
            addDrinkButton.UseVisualStyleBackColor = true;
            addDrinkButton.Click += addDrinkButton_Click;
            // 
            // editDrinkButton
            // 
            editDrinkButton.BackColor = System.Drawing.SystemColors.ButtonFace;
            editDrinkButton.Location = new System.Drawing.Point(564, 534);
            editDrinkButton.Margin = new System.Windows.Forms.Padding(5);
            editDrinkButton.Name = "editDrinkButton";
            editDrinkButton.Size = new System.Drawing.Size(160, 40);
            editDrinkButton.TabIndex = 4;
            editDrinkButton.Text = "Edit";
            editDrinkButton.UseVisualStyleBackColor = false;
            editDrinkButton.Click += editDrinkButton_Click;
            // 
            // deleteDrinkButton
            // 
            deleteDrinkButton.Location = new System.Drawing.Point(733, 534);
            deleteDrinkButton.Margin = new System.Windows.Forms.Padding(4);
            deleteDrinkButton.Name = "deleteDrinkButton";
            deleteDrinkButton.Size = new System.Drawing.Size(160, 40);
            deleteDrinkButton.TabIndex = 5;
            deleteDrinkButton.Text = "Delete";
            deleteDrinkButton.UseVisualStyleBackColor = true;
            deleteDrinkButton.Click += deleteDrinkButton_Click;
            // 
            // pictureBoxDrinks
            // 
            pictureBoxDrinks.Image = Properties.Resources.someren;
            pictureBoxDrinks.Location = new System.Drawing.Point(920, 0);
            pictureBoxDrinks.Margin = new System.Windows.Forms.Padding(4);
            pictureBoxDrinks.Name = "pictureBoxDrinks";
            pictureBoxDrinks.Size = new System.Drawing.Size(148, 164);
            pictureBoxDrinks.TabIndex = 2;
            pictureBoxDrinks.TabStop = false;
            // 
            // listViewDrinks
            // 
            listViewDrinks.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7, columnHeader8 });
            listViewDrinks.FullRowSelect = true;
            listViewDrinks.Location = new System.Drawing.Point(18, 56);
            listViewDrinks.Margin = new System.Windows.Forms.Padding(4);
            listViewDrinks.Name = "listViewDrinks";
            listViewDrinks.Size = new System.Drawing.Size(875, 408);
            listViewDrinks.TabIndex = 1;
            listViewDrinks.UseCompatibleStateImageBehavior = false;
            listViewDrinks.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Drink Id";
            columnHeader1.Width = 80;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Title";
            columnHeader2.Width = 160;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Alcoholic";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Price";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Stock Quantity";
            columnHeader5.Width = 120;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Stock Status";
            columnHeader6.Width = 140;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Items Sold";
            columnHeader7.Width = 100;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "VAT";
            // 
            // drinksLabel
            // 
            drinksLabel.AutoSize = true;
            drinksLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            drinksLabel.Location = new System.Drawing.Point(15, 9);
            drinksLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            drinksLabel.Name = "drinksLabel";
            drinksLabel.Size = new System.Drawing.Size(101, 41);
            drinksLabel.TabIndex = 0;
            drinksLabel.Text = "Drinks";
            // 
            // DrinksControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlDrinks);
            Name = "DrinksControl";
            Size = new System.Drawing.Size(1082, 634);
            pnlDrinks.ResumeLayout(false);
            pnlDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDrinks).EndInit();
            ResumeLayout(false);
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
