using System.Windows.Forms;

namespace SomerenUI
{
    partial class SomerenUI
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.dashboardToolStripMenuList = new System.Windows.Forms.ToolStripMenuItem();
            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.studentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lecturersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.activitiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.roomsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drinkSuppliesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.revenueToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.vatCalculationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timetableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cashRegisterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageActivitiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageSupervisorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageParticipantsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuList,
            this.studentsToolStripMenuItem,
            this.lecturersToolStripMenuItem,
            this.roomsToolStripMenuItem,
            this.activitiesToolStripMenuItem,
            this.timetableToolStripMenuItem,
            this.cashRegisterToolStripMenuItem,
            this.drinkSuppliesToolStripMenuItem,
            this.revenueToolStripMenuItem1,
            this.vatCalculationToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(6, 1, 0, 1);
            this.menuStrip.Size = new System.Drawing.Size(1101, 26);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // dashboardToolStripMenuList
            // 
            this.dashboardToolStripMenuList.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.dashboardToolStripMenuList.Name = "dashboardToolStripMenuList";
            this.dashboardToolStripMenuList.Size = new System.Drawing.Size(100, 24);
            this.dashboardToolStripMenuList.Text = "Application";
            // 
            // dashboardToolStripMenuItem
            // 
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.dashboardToolStripMenuItem.Text = "Dashboard";
            this.dashboardToolStripMenuItem.Click += new System.EventHandler(this.dashboardToolStripMenuItem1_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // studentsToolStripMenuItem
            // 
            this.studentsToolStripMenuItem.Name = "studentsToolStripMenuItem";
            this.studentsToolStripMenuItem.Size = new System.Drawing.Size(80, 24);
            this.studentsToolStripMenuItem.Text = "Students";
            this.studentsToolStripMenuItem.Click += new System.EventHandler(this.studentsToolStripMenuItem_Click);
            // 
            // lecturersToolStripMenuItem
            // 
            this.lecturersToolStripMenuItem.Name = "lecturersToolStripMenuItem";
            this.lecturersToolStripMenuItem.Size = new System.Drawing.Size(82, 24);
            this.lecturersToolStripMenuItem.Text = "Lecturers";
            this.lecturersToolStripMenuItem.Click += new System.EventHandler(this.lecturersToolStripMenuItem_Click);
            // 
            // activitiesToolStripMenuItem
            // 
            this.activitiesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manageActivitiesToolStripMenuItem,
            this.manageSupervisorsToolStripMenuItem,
            this.manageParticipantsToolStripMenuItem});
            this.activitiesToolStripMenuItem.Name = "activitiesToolStripMenuItem";
            this.activitiesToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.activitiesToolStripMenuItem.Text = "Activities";
            // 
            // roomsToolStripMenuItem
            // 
            this.roomsToolStripMenuItem.Name = "roomsToolStripMenuItem";
            this.roomsToolStripMenuItem.Size = new System.Drawing.Size(69, 24);
            this.roomsToolStripMenuItem.Text = "Rooms";
            this.roomsToolStripMenuItem.Click += new System.EventHandler(this.roomsToolStripMenuItem_Click);
            // 
            // drinkSuppliesToolStripMenuItem
            // 
            this.drinkSuppliesToolStripMenuItem.Name = "drinkSuppliesToolStripMenuItem";
            this.drinkSuppliesToolStripMenuItem.Size = new System.Drawing.Size(118, 24);
            this.drinkSuppliesToolStripMenuItem.Text = "Drink Supplies";
            this.drinkSuppliesToolStripMenuItem.Click += new System.EventHandler(this.drinkSuppliesToolStripMenuItem_Click);
            // 
            // revenueToolStripMenuItem1
            // 
            this.revenueToolStripMenuItem1.Name = "revenueToolStripMenuItem1";
            this.revenueToolStripMenuItem1.Size = new System.Drawing.Size(79, 24);
            this.revenueToolStripMenuItem1.Text = "Revenue";
            this.revenueToolStripMenuItem1.Click += new System.EventHandler(this.revenueToolStripMenuItem1_Click);
            // 
            // vatCalculationToolStripMenuItem
            // 
            this.vatCalculationToolStripMenuItem.Name = "vatCalculationToolStripMenuItem";
            this.vatCalculationToolStripMenuItem.Size = new System.Drawing.Size(48, 24);
            this.vatCalculationToolStripMenuItem.Text = "VAT";
            this.vatCalculationToolStripMenuItem.Click += new System.EventHandler(this.vatCalculationToolStripMenuItem_Click);
            // 
            // timetableToolStripMenuItem
            // 
            this.timetableToolStripMenuItem.Name = "timetableToolStripMenuItem";
            this.timetableToolStripMenuItem.Size = new System.Drawing.Size(90, 24);
            this.timetableToolStripMenuItem.Text = "Timetable";
            this.timetableToolStripMenuItem.Click += new System.EventHandler(this.timetableToolStripMenuItem_Click);
            // 
            // cashRegisterToolStripMenuItem
            // 
            this.cashRegisterToolStripMenuItem.Name = "cashRegisterToolStripMenuItem";
            this.cashRegisterToolStripMenuItem.Size = new System.Drawing.Size(112, 24);
            this.cashRegisterToolStripMenuItem.Text = "Cash Register";
            this.cashRegisterToolStripMenuItem.Click += new System.EventHandler(this.cashRegisterToolStripMenuItem_Click);
            // 
            // manageActivitiesToolStripMenuItem
            // 
            this.manageActivitiesToolStripMenuItem.Name = "manageActivitiesToolStripMenuItem";
            this.manageActivitiesToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            this.manageActivitiesToolStripMenuItem.Text = "Manage activities";
            this.manageActivitiesToolStripMenuItem.Click += new System.EventHandler(this.activitiesToolStripMenuItem_Click);
            // 
            // manageSupervisorsToolStripMenuItem
            // 
            this.manageSupervisorsToolStripMenuItem.Name = "manageSupervisorsToolStripMenuItem";
            this.manageSupervisorsToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            this.manageSupervisorsToolStripMenuItem.Text = "Manage supervisors";
            this.manageSupervisorsToolStripMenuItem.Click += new System.EventHandler(this.supervisorsToolStripMenuItem_Click);
            // 
            // manageParticipantsToolStripMenuItem
            // 
            this.manageParticipantsToolStripMenuItem.Name = "manageParticipantsToolStripMenuItem";
            this.manageParticipantsToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            this.manageParticipantsToolStripMenuItem.Text = "Manage participants";
            this.manageParticipantsToolStripMenuItem.Click += new System.EventHandler(this.participantActivityToolStripMenuItem_Click_1);
            // 
            // SomerenUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 659);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.Name = "SomerenUI";
            this.Text = "Someren Application";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuList;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem studentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lecturersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem activitiesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem roomsToolStripMenuItem;
        private ToolStripMenuItem drinkSuppliesToolStripMenuItem;
        private ToolStripMenuItem revenueToolStripMenuItem1;
        private ToolStripMenuItem timetableToolStripMenuItem;
        private ToolStripMenuItem cashRegisterToolStripMenuItem;
        private ToolStripMenuItem vatCalculationToolStripMenuItem;
        private ToolStripMenuItem manageActivitiesToolStripMenuItem;
        private ToolStripMenuItem manageSupervisorsToolStripMenuItem;
        private ToolStripMenuItem manageParticipantsToolStripMenuItem;
    }
}