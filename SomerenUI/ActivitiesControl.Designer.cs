namespace SomerenUI
{
    partial class ActivitiesControl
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
            pnlActivities = new System.Windows.Forms.Panel();
            deleteActivityBtn = new System.Windows.Forms.Button();
            editActivityBtn = new System.Windows.Forms.Button();
            addActivityBtn = new System.Windows.Forms.Button();
            pictureBox2 = new System.Windows.Forms.PictureBox();
            listViewActivities = new System.Windows.Forms.ListView();
            activityIdHeader = new System.Windows.Forms.ColumnHeader();
            activityTitleHeader = new System.Windows.Forms.ColumnHeader();
            activityStartTimeHeader = new System.Windows.Forms.ColumnHeader();
            label2 = new System.Windows.Forms.Label();
            pnlActivities.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pnlActivities
            // 
            pnlActivities.BackColor = System.Drawing.SystemColors.ActiveCaption;
            pnlActivities.Controls.Add(deleteActivityBtn);
            pnlActivities.Controls.Add(editActivityBtn);
            pnlActivities.Controls.Add(addActivityBtn);
            pnlActivities.Controls.Add(pictureBox2);
            pnlActivities.Controls.Add(listViewActivities);
            pnlActivities.Controls.Add(label2);
            pnlActivities.Location = new System.Drawing.Point(12, 17);
            pnlActivities.Margin = new System.Windows.Forms.Padding(4);
            pnlActivities.Name = "pnlActivities";
            pnlActivities.Size = new System.Drawing.Size(1070, 620);
            pnlActivities.TabIndex = 4;
            // 
            // deleteActivityBtn
            // 
            deleteActivityBtn.Location = new System.Drawing.Point(848, 517);
            deleteActivityBtn.Name = "deleteActivityBtn";
            deleteActivityBtn.Size = new System.Drawing.Size(94, 29);
            deleteActivityBtn.TabIndex = 5;
            deleteActivityBtn.Text = "Delete";
            deleteActivityBtn.UseVisualStyleBackColor = true;
            deleteActivityBtn.Click += deleteActivityBtn_Click;
            // 
            // editActivityBtn
            // 
            editActivityBtn.Location = new System.Drawing.Point(665, 517);
            editActivityBtn.Name = "editActivityBtn";
            editActivityBtn.Size = new System.Drawing.Size(94, 29);
            editActivityBtn.TabIndex = 4;
            editActivityBtn.Text = "Edit";
            editActivityBtn.UseVisualStyleBackColor = true;
            editActivityBtn.Click += editActivityBtn_Click;
            // 
            // addActivityBtn
            // 
            addActivityBtn.Location = new System.Drawing.Point(41, 517);
            addActivityBtn.Name = "addActivityBtn";
            addActivityBtn.Size = new System.Drawing.Size(94, 29);
            addActivityBtn.TabIndex = 3;
            addActivityBtn.Text = "Add";
            addActivityBtn.UseVisualStyleBackColor = true;
            addActivityBtn.Click += addActivityBtn_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.someren;
            pictureBox2.Location = new System.Drawing.Point(920, 0);
            pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new System.Drawing.Size(148, 164);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // listViewActivities
            // 
            listViewActivities.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { activityIdHeader, activityTitleHeader, activityStartTimeHeader });
            listViewActivities.FullRowSelect = true;
            listViewActivities.Location = new System.Drawing.Point(18, 56);
            listViewActivities.Margin = new System.Windows.Forms.Padding(4);
            listViewActivities.Name = "listViewActivities";
            listViewActivities.Size = new System.Drawing.Size(875, 408);
            listViewActivities.TabIndex = 1;
            listViewActivities.UseCompatibleStateImageBehavior = false;
            listViewActivities.View = System.Windows.Forms.View.Details;
            // 
            // activityIdHeader
            // 
            activityIdHeader.Text = "Activity Id";
            activityIdHeader.Width = 100;
            // 
            // activityTitleHeader
            // 
            activityTitleHeader.Text = "Title";
            activityTitleHeader.Width = 160;
            // 
            // activityStartTimeHeader
            // 
            activityStartTimeHeader.Text = "Start Time";
            activityStartTimeHeader.Width = 140;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label2.Location = new System.Drawing.Point(15, 9);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(135, 41);
            label2.TabIndex = 0;
            label2.Text = "Activities";
            // 
            // ActivitiesControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlActivities);
            Name = "ActivitiesControl";
            Size = new System.Drawing.Size(1086, 641);
            pnlActivities.ResumeLayout(false);
            pnlActivities.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlActivities;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ListView listViewActivities;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ColumnHeader activityIdHeader;
        private System.Windows.Forms.ColumnHeader activityTitleHeader;
        private System.Windows.Forms.ColumnHeader activityStartTimeHeader;
        private System.Windows.Forms.Button deleteActivityBtn;
        private System.Windows.Forms.Button editActivityBtn;
        private System.Windows.Forms.Button addActivityBtn;
    }
}
