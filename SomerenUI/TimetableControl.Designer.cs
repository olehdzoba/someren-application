namespace SomerenUI
{
    partial class TimetableControl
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
            this.pnlTimetable = new System.Windows.Forms.Panel();
            this.nextWeekButton = new System.Windows.Forms.Button();
            this.previousWeekButton = new System.Windows.Forms.Button();
            this.daysFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBoxTimetable = new System.Windows.Forms.PictureBox();
            this.timetableLabel = new System.Windows.Forms.Label();
            this.pnlTimetable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTimetable)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTimetable
            // 
            this.pnlTimetable.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlTimetable.Controls.Add(this.nextWeekButton);
            this.pnlTimetable.Controls.Add(this.previousWeekButton);
            this.pnlTimetable.Controls.Add(this.daysFlowLayoutPanel);
            this.pnlTimetable.Controls.Add(this.pictureBoxTimetable);
            this.pnlTimetable.Controls.Add(this.timetableLabel);
            this.pnlTimetable.Location = new System.Drawing.Point(5, 5);
            this.pnlTimetable.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTimetable.Name = "pnlTimetable";
            this.pnlTimetable.Size = new System.Drawing.Size(1070, 620);
            this.pnlTimetable.TabIndex = 6;
            // 
            // nextWeekButton
            // 
            this.nextWeekButton.Location = new System.Drawing.Point(732, 566);
            this.nextWeekButton.Name = "nextWeekButton";
            this.nextWeekButton.Size = new System.Drawing.Size(163, 29);
            this.nextWeekButton.TabIndex = 5;
            this.nextWeekButton.Text = "Next week >>";
            this.nextWeekButton.UseVisualStyleBackColor = true;
            this.nextWeekButton.Click += new System.EventHandler(this.nextWeekButton_Click);
            // 
            // previousWeekButton
            // 
            this.previousWeekButton.Location = new System.Drawing.Point(15, 566);
            this.previousWeekButton.Name = "previousWeekButton";
            this.previousWeekButton.Size = new System.Drawing.Size(163, 29);
            this.previousWeekButton.TabIndex = 4;
            this.previousWeekButton.Text = "<< Previous week";
            this.previousWeekButton.UseVisualStyleBackColor = true;
            this.previousWeekButton.Click += new System.EventHandler(this.previousWeekButton_Click);
            // 
            // daysFlowLayoutPanel
            // 
            this.daysFlowLayoutPanel.AutoScroll = true;
            this.daysFlowLayoutPanel.BackColor = System.Drawing.SystemColors.Control;
            this.daysFlowLayoutPanel.Location = new System.Drawing.Point(15, 67);
            this.daysFlowLayoutPanel.Name = "daysFlowLayoutPanel";
            this.daysFlowLayoutPanel.Padding = new System.Windows.Forms.Padding(15);
            this.daysFlowLayoutPanel.Size = new System.Drawing.Size(880, 470);
            this.daysFlowLayoutPanel.TabIndex = 3;
            this.daysFlowLayoutPanel.WrapContents = false;
            // 
            // pictureBoxTimetable
            // 
            this.pictureBoxTimetable.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBoxTimetable.Location = new System.Drawing.Point(920, 0);
            this.pictureBoxTimetable.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxTimetable.Name = "pictureBoxTimetable";
            this.pictureBoxTimetable.Size = new System.Drawing.Size(148, 164);
            this.pictureBoxTimetable.TabIndex = 2;
            this.pictureBoxTimetable.TabStop = false;
            // 
            // timetableLabel
            // 
            this.timetableLabel.AutoSize = true;
            this.timetableLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.timetableLabel.Location = new System.Drawing.Point(15, 9);
            this.timetableLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.timetableLabel.Name = "timetableLabel";
            this.timetableLabel.Size = new System.Drawing.Size(149, 41);
            this.timetableLabel.TabIndex = 0;
            this.timetableLabel.Text = "Timetable";
            // 
            // TimetableControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlTimetable);
            this.Name = "TimetableControl";
            this.Size = new System.Drawing.Size(1079, 629);
            this.pnlTimetable.ResumeLayout(false);
            this.pnlTimetable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTimetable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTimetable;
        private System.Windows.Forms.PictureBox pictureBoxTimetable;
        private System.Windows.Forms.Label timetableLabel;
        private System.Windows.Forms.FlowLayoutPanel daysFlowLayoutPanel;
        private System.Windows.Forms.Button nextWeekButton;
        private System.Windows.Forms.Button previousWeekButton;
    }
}
