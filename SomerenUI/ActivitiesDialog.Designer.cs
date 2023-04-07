namespace SomerenUI
{
    partial class ActivitiesDialog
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.AddActivityButton = new System.Windows.Forms.Button();
            this.ActivityTitle = new System.Windows.Forms.TextBox();
            this.StartTimePicker = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Title:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Start time:";
            // 
            // AddActivityButton
            // 
            this.AddActivityButton.Location = new System.Drawing.Point(21, 158);
            this.AddActivityButton.Name = "AddActivityButton";
            this.AddActivityButton.Size = new System.Drawing.Size(357, 29);
            this.AddActivityButton.TabIndex = 2;
            this.AddActivityButton.Text = "Add Activity";
            this.AddActivityButton.UseVisualStyleBackColor = true;
            this.AddActivityButton.Click += new System.EventHandler(this.AddActivityButton_Click);
            // 
            // ActivityTitle
            // 
            this.ActivityTitle.Location = new System.Drawing.Point(128, 42);
            this.ActivityTitle.Name = "ActivityTitle";
            this.ActivityTitle.Size = new System.Drawing.Size(250, 27);
            this.ActivityTitle.TabIndex = 4;
            // 
            // StartTimePicker
            // 
            this.StartTimePicker.Location = new System.Drawing.Point(128, 99);
            this.StartTimePicker.Name = "StartTimePicker";
            this.StartTimePicker.Size = new System.Drawing.Size(250, 27);
            this.StartTimePicker.TabIndex = 5;
            // 
            // ActivitiesDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(398, 214);
            this.Controls.Add(this.StartTimePicker);
            this.Controls.Add(this.ActivityTitle);
            this.Controls.Add(this.AddActivityButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ActivitiesDialog";
            this.Text = "Manage Activity";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button AddActivityButton;
        private System.Windows.Forms.TextBox ActivityTitle;
        private System.Windows.Forms.DateTimePicker StartTimePicker;
    }
}