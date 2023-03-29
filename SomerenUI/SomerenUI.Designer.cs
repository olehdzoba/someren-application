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
            menuStrip = new MenuStrip();
            dashboardToolStripMenuList = new ToolStripMenuItem();
            dashboardToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            studentsToolStripMenuItem = new ToolStripMenuItem();
            lecturersToolStripMenuItem = new ToolStripMenuItem();
            activitiesToolStripMenuItem = new ToolStripMenuItem();
            roomsToolStripMenuItem = new ToolStripMenuItem();
            drinkSuppliesToolStripMenuItem = new ToolStripMenuItem();
            revenueToolStripMenuItem1 = new ToolStripMenuItem();
            vatCalculationToolStripMenuItem = new ToolStripMenuItem();
            timetableToolStripMenuItem = new ToolStripMenuItem();
            supervisorsToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            menuStrip.Items.AddRange(new ToolStripItem[] { dashboardToolStripMenuList, studentsToolStripMenuItem, lecturersToolStripMenuItem, activitiesToolStripMenuItem, roomsToolStripMenuItem, drinkSuppliesToolStripMenuItem, revenueToolStripMenuItem1, vatCalculationToolStripMenuItem, timetableToolStripMenuItem });
            menuStrip.Location = new System.Drawing.Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 2, 0, 2);
            menuStrip.Size = new System.Drawing.Size(1788, 42);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // dashboardToolStripMenuList
            // 
            dashboardToolStripMenuList.DropDownItems.AddRange(new ToolStripItem[] { dashboardToolStripMenuItem, exitToolStripMenuItem });
            dashboardToolStripMenuList.Name = "dashboardToolStripMenuList";
            dashboardToolStripMenuList.Size = new System.Drawing.Size(154, 38);
            dashboardToolStripMenuList.Text = "Application";
            // 
            // dashboardToolStripMenuItem
            // 
            dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            dashboardToolStripMenuItem.Size = new System.Drawing.Size(262, 44);
            dashboardToolStripMenuItem.Text = "Dashboard";
            dashboardToolStripMenuItem.Click += dashboardToolStripMenuItem1_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new System.Drawing.Size(262, 44);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // studentsToolStripMenuItem
            // 
            studentsToolStripMenuItem.Name = "studentsToolStripMenuItem";
            studentsToolStripMenuItem.Size = new System.Drawing.Size(127, 38);
            studentsToolStripMenuItem.Text = "Students";
            studentsToolStripMenuItem.Click += studentsToolStripMenuItem_Click;
            // 
            // lecturersToolStripMenuItem
            // 
            lecturersToolStripMenuItem.Name = "lecturersToolStripMenuItem";
            lecturersToolStripMenuItem.Size = new System.Drawing.Size(130, 38);
            lecturersToolStripMenuItem.Text = "Lecturers";
            lecturersToolStripMenuItem.Click += lecturersToolStripMenuItem_Click;
            // 
            // activitiesToolStripMenuItem
            // 
            activitiesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { supervisorsToolStripMenuItem });
            activitiesToolStripMenuItem.Name = "activitiesToolStripMenuItem";
            activitiesToolStripMenuItem.Size = new System.Drawing.Size(129, 38);
            activitiesToolStripMenuItem.Text = "Activities";
            activitiesToolStripMenuItem.Click += activitiesToolStripMenuItem_Click;
            // 
            // roomsToolStripMenuItem
            // 
            roomsToolStripMenuItem.Name = "roomsToolStripMenuItem";
            roomsToolStripMenuItem.Size = new System.Drawing.Size(106, 38);
            roomsToolStripMenuItem.Text = "Rooms";
            roomsToolStripMenuItem.Click += roomsToolStripMenuItem_Click;
            // 
            // drinkSuppliesToolStripMenuItem
            // 
            drinkSuppliesToolStripMenuItem.Name = "drinkSuppliesToolStripMenuItem";
            drinkSuppliesToolStripMenuItem.Size = new System.Drawing.Size(188, 38);
            drinkSuppliesToolStripMenuItem.Text = "Drink Supplies";
            drinkSuppliesToolStripMenuItem.Click += drinkSuppliesToolStripMenuItem_Click;
            // 
            // revenueToolStripMenuItem1
            // 
            revenueToolStripMenuItem1.Name = "revenueToolStripMenuItem1";
            revenueToolStripMenuItem1.Size = new System.Drawing.Size(126, 38);
            revenueToolStripMenuItem1.Text = "Revenue";
            revenueToolStripMenuItem1.Click += revenueToolStripMenuItem1_Click;
            // 
            // vatCalculationToolStripMenuItem
            // 
            vatCalculationToolStripMenuItem.Name = "vatCalculationToolStripMenuItem";
            vatCalculationToolStripMenuItem.Size = new System.Drawing.Size(199, 38);
            vatCalculationToolStripMenuItem.Text = "VAT Calculation";
            vatCalculationToolStripMenuItem.Click += vatCalculationToolStripMenuItem_Click;
            // 
            // timetableToolStripMenuItem
            // 
            timetableToolStripMenuItem.Name = "timetableToolStripMenuItem";
            timetableToolStripMenuItem.Size = new System.Drawing.Size(140, 38);
            timetableToolStripMenuItem.Text = "Timetable";
            timetableToolStripMenuItem.Click += timetableToolStripMenuItem_Click;
            // 
            // supervisorsToolStripMenuItem
            // 
            supervisorsToolStripMenuItem.Name = "supervisorsToolStripMenuItem";
            supervisorsToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            supervisorsToolStripMenuItem.Text = "Supervisors";
            supervisorsToolStripMenuItem.Click += supervisorsToolStripMenuItem_Click_1;
            // 
            // SomerenUI
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1788, 1054);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Margin = new Padding(6);
            Name = "SomerenUI";
            Text = "Someren Application";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
        private ToolStripMenuItem vatCalculationToolStripMenuItem;
        private ToolStripMenuItem timetableToolStripMenuItem;
        private ToolStripMenuItem supervisorsToolStripMenuItem;
    }
}