namespace SomerenUI
{
    partial class ActivityAdd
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
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            AddActivityButton = new System.Windows.Forms.Button();
            ActivityTitle = new System.Windows.Forms.TextBox();
            StartTimePicker = new System.Windows.Forms.DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(21, 49);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(38, 20);
            label1.TabIndex = 0;
            label1.Text = "Title";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(21, 99);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(76, 20);
            label2.TabIndex = 1;
            label2.Text = "Start Date";
            // 
            // AddActivityButton
            // 
            AddActivityButton.Location = new System.Drawing.Point(157, 204);
            AddActivityButton.Name = "AddActivityButton";
            AddActivityButton.Size = new System.Drawing.Size(151, 29);
            AddActivityButton.TabIndex = 2;
            AddActivityButton.Text = "Add Activity";
            AddActivityButton.UseVisualStyleBackColor = true;
            AddActivityButton.Click += AddActivityButton_Click;
            // 
            // ActivityTitle
            // 
            ActivityTitle.Location = new System.Drawing.Point(183, 42);
            ActivityTitle.Name = "ActivityTitle";
            ActivityTitle.Size = new System.Drawing.Size(125, 27);
            ActivityTitle.TabIndex = 4;
            // 
            // StartTimePicker
            // 
            StartTimePicker.Location = new System.Drawing.Point(183, 99);
            StartTimePicker.Name = "StartTimePicker";
            StartTimePicker.Size = new System.Drawing.Size(250, 27);
            StartTimePicker.TabIndex = 5;
            // 
            // ActivityAdd
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(489, 450);
            Controls.Add(StartTimePicker);
            Controls.Add(ActivityTitle);
            Controls.Add(AddActivityButton);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ActivityAdd";
            Text = "ActivityAdd";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button AddActivityButton;
        private System.Windows.Forms.TextBox ActivityTitle;
        private System.Windows.Forms.DateTimePicker StartTimePicker;
    }
}