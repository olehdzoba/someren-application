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
            this.pnlRooms = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonGetRevenue = new System.Windows.Forms.Button();
            this.DisplayNumberpeople = new System.Windows.Forms.Label();
            this.DisplayTurnover = new System.Windows.Forms.Label();
            this.displayTotalsales = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.DatePickerEndDate = new System.Windows.Forms.DateTimePicker();
            this.DatePickerStartDate = new System.Windows.Forms.DateTimePicker();
            this.pictureBoxRoom = new System.Windows.Forms.PictureBox();
            this.listViewRevenue = new System.Windows.Forms.ListView();
            this.lvlRevenue = new System.Windows.Forms.Label();
            this.pnlRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRoom)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlRooms
            // 
            this.pnlRooms.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlRooms.Controls.Add(this.label5);
            this.pnlRooms.Controls.Add(this.label4);
            this.pnlRooms.Controls.Add(this.buttonGetRevenue);
            this.pnlRooms.Controls.Add(this.DisplayNumberpeople);
            this.pnlRooms.Controls.Add(this.DisplayTurnover);
            this.pnlRooms.Controls.Add(this.displayTotalsales);
            this.pnlRooms.Controls.Add(this.label3);
            this.pnlRooms.Controls.Add(this.label2);
            this.pnlRooms.Controls.Add(this.label1);
            this.pnlRooms.Controls.Add(this.DatePickerEndDate);
            this.pnlRooms.Controls.Add(this.DatePickerStartDate);
            this.pnlRooms.Controls.Add(this.pictureBoxRoom);
            this.pnlRooms.Controls.Add(this.listViewRevenue);
            this.pnlRooms.Controls.Add(this.lvlRevenue);
            this.pnlRooms.Location = new System.Drawing.Point(4, 6);
            this.pnlRooms.Margin = new System.Windows.Forms.Padding(1);
            this.pnlRooms.Name = "pnlRooms";
            this.pnlRooms.Size = new System.Drawing.Size(936, 465);
            this.pnlRooms.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(518, 108);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 15);
            this.label5.TabIndex = 15;
            this.label5.Text = "End Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(47, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 15);
            this.label4.TabIndex = 14;
            this.label4.Text = "Start Date";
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
            this.DisplayNumberpeople.AutoSize = true;
            this.DisplayNumberpeople.Location = new System.Drawing.Point(298, 283);
            this.DisplayNumberpeople.Name = "DisplayNumberpeople";
            this.DisplayNumberpeople.Size = new System.Drawing.Size(13, 15);
            this.DisplayNumberpeople.TabIndex = 12;
            this.DisplayNumberpeople.Text = "0";
            // 
            // DisplayTurnover
            // 
            this.DisplayTurnover.AutoSize = true;
            this.DisplayTurnover.Location = new System.Drawing.Point(298, 247);
            this.DisplayTurnover.Name = "DisplayTurnover";
            this.DisplayTurnover.Size = new System.Drawing.Size(28, 15);
            this.DisplayTurnover.TabIndex = 11;
            this.DisplayTurnover.Text = "0.00";
            // 
            // displayTotalsales
            // 
            this.displayTotalsales.AutoSize = true;
            this.displayTotalsales.Location = new System.Drawing.Point(298, 218);
            this.displayTotalsales.Name = "displayTotalsales";
            this.displayTotalsales.Size = new System.Drawing.Size(13, 15);
            this.displayTotalsales.TabIndex = 10;
            this.displayTotalsales.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(67, 283);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "Number of Customer";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(69, 247);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "Turnover";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 218);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 15);
            this.label1.TabIndex = 7;
            this.label1.Text = "Sales";
            // 
            // DatePickerEndDate
            // 
            this.DatePickerEndDate.Location = new System.Drawing.Point(518, 128);
            this.DatePickerEndDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DatePickerEndDate.Name = "DatePickerEndDate";
            this.DatePickerEndDate.Size = new System.Drawing.Size(219, 23);
            this.DatePickerEndDate.TabIndex = 4;
            // 
            // DatePickerStartDate
            // 
            this.DatePickerStartDate.Location = new System.Drawing.Point(47, 128);
            this.DatePickerStartDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DatePickerStartDate.Name = "DatePickerStartDate";
            this.DatePickerStartDate.Size = new System.Drawing.Size(219, 23);
            this.DatePickerStartDate.TabIndex = 3;
            this.DatePickerStartDate.ValueChanged += new System.EventHandler(this.DatePickerStartDate_ValueChanged);
            // 
            // pictureBoxRoom
            // 
            this.pictureBoxRoom.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBoxRoom.Location = new System.Drawing.Point(805, 0);
            this.pictureBoxRoom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pictureBoxRoom.Name = "pictureBoxRoom";
            this.pictureBoxRoom.Size = new System.Drawing.Size(130, 123);
            this.pictureBoxRoom.TabIndex = 2;
            this.pictureBoxRoom.TabStop = false;
            // 
            // listViewRevenue
            // 
            this.listViewRevenue.Location = new System.Drawing.Point(16, 42);
            this.listViewRevenue.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.listViewRevenue.Name = "listViewRevenue";
            this.listViewRevenue.Size = new System.Drawing.Size(766, 307);
            this.listViewRevenue.TabIndex = 1;
            this.listViewRevenue.UseCompatibleStateImageBehavior = false;
            this.listViewRevenue.View = System.Windows.Forms.View.Details;
            // 
            // lvlRevenue
            // 
            this.lvlRevenue.AutoSize = true;
            this.lvlRevenue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lvlRevenue.Location = new System.Drawing.Point(13, 7);
            this.lvlRevenue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lvlRevenue.Name = "lvlRevenue";
            this.lvlRevenue.Size = new System.Drawing.Size(106, 32);
            this.lvlRevenue.TabIndex = 0;
            this.lvlRevenue.Text = "Revenue";
            // 
            // RevenueControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlRooms);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "RevenueControl";
            this.Size = new System.Drawing.Size(942, 472);
            this.pnlRooms.ResumeLayout(false);
            this.pnlRooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRoom)).EndInit();
            this.ResumeLayout(false);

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
