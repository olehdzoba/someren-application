namespace SomerenUI
{
    partial class TimetableDayPanel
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
            this.dayLabel = new System.Windows.Forms.Label();
            this.activitiesListView = new System.Windows.Forms.ListView();
            this.activityTitle = new System.Windows.Forms.ColumnHeader();
            this.activityTime = new System.Windows.Forms.ColumnHeader();
            this.activitySupervisor = new System.Windows.Forms.ColumnHeader();
            this.pnlDay = new System.Windows.Forms.Panel();
            this.pnlNoActivities = new System.Windows.Forms.Panel();
            this.noActivitiesLabel = new System.Windows.Forms.Label();
            this.pnlDay.SuspendLayout();
            this.pnlNoActivities.SuspendLayout();
            this.SuspendLayout();
            // 
            // dayLabel
            // 
            this.dayLabel.AutoSize = true;
            this.dayLabel.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.dayLabel.Location = new System.Drawing.Point(21, 10);
            this.dayLabel.Name = "dayLabel";
            this.dayLabel.Size = new System.Drawing.Size(0, 25);
            this.dayLabel.TabIndex = 0;
            // 
            // activitiesListView
            // 
            this.activitiesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.activityTitle,
            this.activityTime,
            this.activitySupervisor});
            this.activitiesListView.HideSelection = true;
            this.activitiesListView.Location = new System.Drawing.Point(17, 44);
            this.activitiesListView.MultiSelect = false;
            this.activitiesListView.Name = "activitiesListView";
            this.activitiesListView.Size = new System.Drawing.Size(577, 355);
            this.activitiesListView.TabIndex = 1;
            this.activitiesListView.UseCompatibleStateImageBehavior = false;
            this.activitiesListView.View = System.Windows.Forms.View.Details;
            // 
            // activityTitle
            // 
            this.activityTitle.Text = "Activity";
            this.activityTitle.Width = 200;
            // 
            // activityTime
            // 
            this.activityTime.Text = "Start Time";
            this.activityTime.Width = 140;
            // 
            // activitySupervisor
            // 
            this.activitySupervisor.Text = "Supervisor";
            this.activitySupervisor.Width = 140;
            // 
            // pnlDay
            // 
            this.pnlDay.Controls.Add(this.dayLabel);
            this.pnlDay.Controls.Add(this.activitiesListView);
            this.pnlDay.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDay.Location = new System.Drawing.Point(0, 0);
            this.pnlDay.Name = "pnlDay";
            this.pnlDay.Size = new System.Drawing.Size(605, 414);
            this.pnlDay.TabIndex = 2;
            // 
            // pnlNoActivities
            // 
            this.pnlNoActivities.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnlNoActivities.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNoActivities.Controls.Add(this.noActivitiesLabel);
            this.pnlNoActivities.Location = new System.Drawing.Point(17, 41);
            this.pnlNoActivities.Name = "pnlNoActivities";
            this.pnlNoActivities.Size = new System.Drawing.Size(577, 358);
            this.pnlNoActivities.TabIndex = 2;
            // 
            // noActivitiesLabel
            // 
            this.noActivitiesLabel.AutoSize = true;
            this.noActivitiesLabel.Location = new System.Drawing.Point(14, 26);
            this.noActivitiesLabel.Name = "noActivitiesLabel";
            this.noActivitiesLabel.Size = new System.Drawing.Size(134, 20);
            this.noActivitiesLabel.TabIndex = 0;
            this.noActivitiesLabel.Text = "No activities found";
            // 
            // TimetableDayPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlNoActivities);
            this.Controls.Add(this.pnlDay);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.Name = "TimetableDayPanel";
            this.Size = new System.Drawing.Size(605, 413);
            this.pnlDay.ResumeLayout(false);
            this.pnlDay.PerformLayout();
            this.pnlNoActivities.ResumeLayout(false);
            this.pnlNoActivities.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label dayLabel;
        private System.Windows.Forms.ListView activitiesListView;
        private System.Windows.Forms.ColumnHeader activityTitle;
        private System.Windows.Forms.ColumnHeader activityTime;
        private System.Windows.Forms.ColumnHeader activitySupervisor;
        private System.Windows.Forms.Panel pnlDay;
        private System.Windows.Forms.Panel pnlNoActivities;
        private System.Windows.Forms.Label noActivitiesLabel;
    }
}
