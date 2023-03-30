namespace SomerenUI
{
    partial class RevenueControl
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
            pnlRooms = new System.Windows.Forms.Panel();
            label5 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            DisplayNumberpeople = new System.Windows.Forms.Label();
            DisplayTurnover = new System.Windows.Forms.Label();
            displayTotalsales = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            DatePickerEndDate = new System.Windows.Forms.DateTimePicker();
            DatePickerStartDate = new System.Windows.Forms.DateTimePicker();
            pictureBoxRoom = new System.Windows.Forms.PictureBox();
            listViewRevenue = new System.Windows.Forms.ListView();
            lvlRevenue = new System.Windows.Forms.Label();
            pnlRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxRoom).BeginInit();
            SuspendLayout();
            // 
            // pnlRooms
            // 
            pnlRooms.BackColor = System.Drawing.SystemColors.ActiveCaption;
            pnlRooms.Controls.Add(label5);
            pnlRooms.Controls.Add(label4);
            pnlRooms.Controls.Add(DisplayNumberpeople);
            pnlRooms.Controls.Add(DisplayTurnover);
            pnlRooms.Controls.Add(displayTotalsales);
            pnlRooms.Controls.Add(label3);
            pnlRooms.Controls.Add(label2);
            pnlRooms.Controls.Add(label1);
            pnlRooms.Controls.Add(DatePickerEndDate);
            pnlRooms.Controls.Add(DatePickerStartDate);
            pnlRooms.Controls.Add(pictureBoxRoom);
            pnlRooms.Controls.Add(listViewRevenue);
            pnlRooms.Controls.Add(lvlRevenue);
            pnlRooms.Location = new System.Drawing.Point(5, 8);
            pnlRooms.Margin = new System.Windows.Forms.Padding(1);
            pnlRooms.Name = "pnlRooms";
            pnlRooms.Size = new System.Drawing.Size(1070, 620);
            pnlRooms.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = System.Drawing.SystemColors.Menu;
            label5.Location = new System.Drawing.Point(592, 144);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(70, 20);
            label5.TabIndex = 15;
            label5.Text = "End Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = System.Drawing.SystemColors.Menu;
            label4.Location = new System.Drawing.Point(54, 144);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(76, 20);
            label4.TabIndex = 14;
            label4.Text = "Start Date";
            // 
            // buttonGetRevenue
            // 
            this.buttonGetRevenue.Location = new System.Drawing.Point(47, 175);
            this.buttonGetRevenue.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonGetRevenue.Name = "buttonGetRevenue";
            this.buttonGetRevenue.Size = new System.Drawing.Size(82, 22);
            this.buttonGetRevenue.TabIndex = 13;
            this.buttonGetRevenue.Text = "Generate";
            this.buttonGetRevenue.UseVisualStyleBackColor = true;
            this.buttonGetRevenue.Click += new System.EventHandler(this.buttonGetRevenue_Click);
            // 
            // DisplayNumberpeople
            // 
            DisplayNumberpeople.AutoSize = true;
            DisplayNumberpeople.BackColor = System.Drawing.SystemColors.Menu;
            DisplayNumberpeople.Location = new System.Drawing.Point(341, 332);
            DisplayNumberpeople.Name = "DisplayNumberpeople";
            DisplayNumberpeople.Size = new System.Drawing.Size(17, 20);
            DisplayNumberpeople.TabIndex = 12;
            DisplayNumberpeople.Text = "0";
            // 
            // DisplayTurnover
            // 
            DisplayTurnover.AutoSize = true;
            DisplayTurnover.BackColor = System.Drawing.SystemColors.Menu;
            DisplayTurnover.Location = new System.Drawing.Point(341, 284);
            DisplayTurnover.Name = "DisplayTurnover";
            DisplayTurnover.Size = new System.Drawing.Size(36, 20);
            DisplayTurnover.TabIndex = 11;
            DisplayTurnover.Text = "0.00";
            // 
            // displayTotalsales
            // 
            displayTotalsales.AutoSize = true;
            displayTotalsales.BackColor = System.Drawing.SystemColors.Menu;
            displayTotalsales.Location = new System.Drawing.Point(341, 246);
            displayTotalsales.Name = "displayTotalsales";
            displayTotalsales.Size = new System.Drawing.Size(17, 20);
            displayTotalsales.TabIndex = 10;
            displayTotalsales.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.SystemColors.Menu;
            label3.Location = new System.Drawing.Point(54, 332);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(148, 20);
            label3.TabIndex = 9;
            label3.Text = "Number of Customer";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.SystemColors.Menu;
            label2.Location = new System.Drawing.Point(54, 284);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(67, 20);
            label2.TabIndex = 8;
            label2.Text = "Turnover";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.SystemColors.Menu;
            label1.Location = new System.Drawing.Point(54, 246);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(43, 20);
            label1.TabIndex = 7;
            label1.Text = "Sales";
            // 
            // DatePickerEndDate
            // 
            DatePickerEndDate.Location = new System.Drawing.Point(592, 171);
            DatePickerEndDate.Name = "DatePickerEndDate";
            DatePickerEndDate.Size = new System.Drawing.Size(250, 27);
            DatePickerEndDate.TabIndex = 4;
            DatePickerEndDate.ValueChanged += DatePickerEndDate_ValueChanged;
            // 
            // DatePickerStartDate
            // 
            DatePickerStartDate.Location = new System.Drawing.Point(54, 171);
            DatePickerStartDate.Name = "DatePickerStartDate";
            DatePickerStartDate.Size = new System.Drawing.Size(250, 27);
            DatePickerStartDate.TabIndex = 3;
            DatePickerStartDate.ValueChanged += DatePickerStartDate_ValueChanged;
            // 
            // pictureBoxRoom
            // 
            pictureBoxRoom.Image = Properties.Resources.someren;
            pictureBoxRoom.Location = new System.Drawing.Point(920, 0);
            pictureBoxRoom.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            pictureBoxRoom.Name = "pictureBoxRoom";
            pictureBoxRoom.Size = new System.Drawing.Size(149, 164);
            pictureBoxRoom.TabIndex = 2;
            pictureBoxRoom.TabStop = false;
            // 
            // listViewRevenue
            // 
            listViewRevenue.Location = new System.Drawing.Point(18, 56);
            listViewRevenue.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            listViewRevenue.Name = "listViewRevenue";
            listViewRevenue.Size = new System.Drawing.Size(875, 408);
            listViewRevenue.TabIndex = 1;
            listViewRevenue.UseCompatibleStateImageBehavior = false;
            listViewRevenue.View = System.Windows.Forms.View.Details;
            // 
            // lvlRevenue
            // 
            lvlRevenue.AutoSize = true;
            lvlRevenue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lvlRevenue.Location = new System.Drawing.Point(15, 9);
            lvlRevenue.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            lvlRevenue.Name = "lvlRevenue";
            lvlRevenue.Size = new System.Drawing.Size(131, 41);
            lvlRevenue.TabIndex = 0;
            lvlRevenue.Text = "Revenue";
            // 
            // RevenueControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlRooms);
            Name = "RevenueControl";
            Size = new System.Drawing.Size(1077, 629);
            pnlRooms.ResumeLayout(false);
            pnlRooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxRoom).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRooms;
        private System.Windows.Forms.PictureBox pictureBoxRoom;
        private System.Windows.Forms.ListView listViewRevenue;
        private System.Windows.Forms.Label lvlRevenue;
        private System.Windows.Forms.DateTimePicker DatePickerEndDate;
        private System.Windows.Forms.DateTimePicker DatePickerStartDate;
        private System.Windows.Forms.Label DisplayNumberpeople;
        private System.Windows.Forms.Label DisplayTurnover;
        private System.Windows.Forms.Label displayTotalsales;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonGetRevenue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
    }
}
