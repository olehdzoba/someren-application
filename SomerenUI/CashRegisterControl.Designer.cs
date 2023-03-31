namespace SomerenUI
{
    partial class CashRegisterControl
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
            this.pnlStudents = new System.Windows.Forms.Panel();
            this.buttonCheckout = new System.Windows.Forms.Button();
            this.labelAmount = new System.Windows.Forms.Label();
            this.listViewDrinks = new System.Windows.Forms.ListView();
            this.drinksLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBoxStudents = new System.Windows.Forms.PictureBox();
            this.listViewStudents = new System.Windows.Forms.ListView();
            this.studentsLabel = new System.Windows.Forms.Label();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.pnlStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxStudents)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlStudents
            // 
            this.pnlStudents.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlStudents.Controls.Add(this.buttonCheckout);
            this.pnlStudents.Controls.Add(this.labelAmount);
            this.pnlStudents.Controls.Add(this.listViewDrinks);
            this.pnlStudents.Controls.Add(this.drinksLabel);
            this.pnlStudents.Controls.Add(this.label1);
            this.pnlStudents.Controls.Add(this.pictureBoxStudents);
            this.pnlStudents.Controls.Add(this.listViewStudents);
            this.pnlStudents.Controls.Add(this.studentsLabel);
            this.pnlStudents.Location = new System.Drawing.Point(10, 13);
            this.pnlStudents.Margin = new System.Windows.Forms.Padding(5);
            this.pnlStudents.Name = "pnlStudents";
            this.pnlStudents.Size = new System.Drawing.Size(1338, 775);
            this.pnlStudents.TabIndex = 4;
            // 
            // buttonCheckout
            // 
            this.buttonCheckout.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonCheckout.Location = new System.Drawing.Point(1061, 700);
            this.buttonCheckout.Name = "buttonCheckout";
            this.buttonCheckout.Size = new System.Drawing.Size(249, 46);
            this.buttonCheckout.TabIndex = 7;
            this.buttonCheckout.Text = "Check Out";
            this.buttonCheckout.UseVisualStyleBackColor = true;
            this.buttonCheckout.Visible = false;
            this.buttonCheckout.Click += new System.EventHandler(this.buttonCheckout_Click);
            // 
            // labelAmount
            // 
            this.labelAmount.AutoSize = true;
            this.labelAmount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelAmount.Location = new System.Drawing.Point(15, 708);
            this.labelAmount.Name = "labelAmount";
            this.labelAmount.Size = new System.Drawing.Size(290, 38);
            this.labelAmount.TabIndex = 6;
            this.labelAmount.Text = "Amount to be paid : ";
            this.labelAmount.Visible = false;
            // 
            // listViewDrinks
            // 
            this.listViewDrinks.FullRowSelect = true;
            this.listViewDrinks.Location = new System.Drawing.Point(628, 138);
            this.listViewDrinks.Margin = new System.Windows.Forms.Padding(5);
            this.listViewDrinks.Name = "listViewDrinks";
            this.listViewDrinks.Size = new System.Drawing.Size(696, 536);
            this.listViewDrinks.TabIndex = 5;
            this.listViewDrinks.UseCompatibleStateImageBehavior = false;
            this.listViewDrinks.View = System.Windows.Forms.View.Details;
            this.listViewDrinks.SelectedIndexChanged += new System.EventHandler(this.listViewDrinks_SelectedIndexChanged_1);
            // 
            // drinksLabel
            // 
            this.drinksLabel.AutoSize = true;
            this.drinksLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.drinksLabel.Location = new System.Drawing.Point(628, 85);
            this.drinksLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.drinksLabel.Name = "drinksLabel";
            this.drinksLabel.Size = new System.Drawing.Size(120, 48);
            this.drinksLabel.TabIndex = 4;
            this.drinksLabel.Text = "Drinks";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(5, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(234, 48);
            this.label1.TabIndex = 3;
            this.label1.Text = "Cash Register";
            // 
            // pictureBoxStudents
            // 
            this.pictureBoxStudents.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBoxStudents.Location = new System.Drawing.Point(1150, 0);
            this.pictureBoxStudents.Margin = new System.Windows.Forms.Padding(5);
            this.pictureBoxStudents.Name = "pictureBoxStudents";
            this.pictureBoxStudents.Size = new System.Drawing.Size(185, 205);
            this.pictureBoxStudents.TabIndex = 2;
            this.pictureBoxStudents.TabStop = false;
            // 
            // listViewStudents
            // 
            this.listViewStudents.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listViewStudents.FullRowSelect = true;
            this.listViewStudents.Location = new System.Drawing.Point(15, 138);
            this.listViewStudents.Margin = new System.Windows.Forms.Padding(5);
            this.listViewStudents.Name = "listViewStudents";
            this.listViewStudents.Size = new System.Drawing.Size(572, 536);
            this.listViewStudents.TabIndex = 1;
            this.listViewStudents.UseCompatibleStateImageBehavior = false;
            this.listViewStudents.View = System.Windows.Forms.View.Details;
            this.listViewStudents.SelectedIndexChanged += new System.EventHandler(this.listViewStudents_SelectedIndexChanged);
            // 
            // studentsLabel
            // 
            this.studentsLabel.AutoSize = true;
            this.studentsLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.studentsLabel.Location = new System.Drawing.Point(5, 85);
            this.studentsLabel.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.studentsLabel.Name = "studentsLabel";
            this.studentsLabel.Size = new System.Drawing.Size(157, 48);
            this.studentsLabel.TabIndex = 0;
            this.studentsLabel.Text = "Students";
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "s number";
            // 
            // CashRegisterControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlStudents);
            this.Name = "CashRegisterControl";
            this.Size = new System.Drawing.Size(1358, 801);
            this.pnlStudents.ResumeLayout(false);
            this.pnlStudents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxStudents)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlStudents;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBoxStudents;
        private System.Windows.Forms.ListView listViewStudents;
        private System.Windows.Forms.Label studentsLabel;
        private System.Windows.Forms.ListView listViewDrinks;
        private System.Windows.Forms.Label drinksLabel;
        private System.Windows.Forms.Button buttonCheckout;
        private System.Windows.Forms.Label labelAmount;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
    }
}
