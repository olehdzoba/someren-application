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
            this.pnlActivities = new System.Windows.Forms.Panel();
            this.deleteActivityBtn = new System.Windows.Forms.Button();
            this.editActivityBtn = new System.Windows.Forms.Button();
            this.addActivityBtn = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.listViewActivities = new System.Windows.Forms.ListView();
            this.activityIdHeader = new System.Windows.Forms.ColumnHeader();
            this.activityTitleHeader = new System.Windows.Forms.ColumnHeader();
            this.activityStartTimeHeader = new System.Windows.Forms.ColumnHeader();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlActivities.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlActivities
            // 
            this.pnlActivities.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlActivities.Controls.Add(this.deleteActivityBtn);
            this.pnlActivities.Controls.Add(this.editActivityBtn);
            this.pnlActivities.Controls.Add(this.addActivityBtn);
            this.pnlActivities.Controls.Add(this.pictureBox2);
            this.pnlActivities.Controls.Add(this.listViewActivities);
            this.pnlActivities.Controls.Add(this.label2);
            this.pnlActivities.Location = new System.Drawing.Point(12, 17);
            this.pnlActivities.Margin = new System.Windows.Forms.Padding(4);
            this.pnlActivities.Name = "pnlActivities";
            this.pnlActivities.Size = new System.Drawing.Size(1070, 620);
            this.pnlActivities.TabIndex = 4;
            // 
            // deleteActivityBtn
            // 
            this.deleteActivityBtn.Location = new System.Drawing.Point(799, 517);
            this.deleteActivityBtn.Name = "deleteActivityBtn";
            this.deleteActivityBtn.Size = new System.Drawing.Size(94, 29);
            this.deleteActivityBtn.TabIndex = 5;
            this.deleteActivityBtn.Text = "Delete";
            this.deleteActivityBtn.UseVisualStyleBackColor = true;
            this.deleteActivityBtn.Click += new System.EventHandler(this.deleteActivityBtn_Click);
            // 
            // editActivityBtn
            // 
            this.editActivityBtn.Location = new System.Drawing.Point(699, 517);
            this.editActivityBtn.Name = "editActivityBtn";
            this.editActivityBtn.Size = new System.Drawing.Size(94, 29);
            this.editActivityBtn.TabIndex = 4;
            this.editActivityBtn.Text = "Edit";
            this.editActivityBtn.UseVisualStyleBackColor = true;
            this.editActivityBtn.Click += new System.EventHandler(this.editActivityBtn_Click);
            // 
            // addActivityBtn
            // 
            this.addActivityBtn.Location = new System.Drawing.Point(18, 517);
            this.addActivityBtn.Name = "addActivityBtn";
            this.addActivityBtn.Size = new System.Drawing.Size(94, 29);
            this.addActivityBtn.TabIndex = 3;
            this.addActivityBtn.Text = "Add";
            this.addActivityBtn.UseVisualStyleBackColor = true;
            this.addActivityBtn.Click += new System.EventHandler(this.addActivityBtn_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBox2.Location = new System.Drawing.Point(920, 0);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(148, 164);
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // listViewActivities
            // 
            this.listViewActivities.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.activityIdHeader,
            this.activityTitleHeader,
            this.activityStartTimeHeader});
            this.listViewActivities.FullRowSelect = true;
            this.listViewActivities.Location = new System.Drawing.Point(18, 56);
            this.listViewActivities.Margin = new System.Windows.Forms.Padding(4);
            this.listViewActivities.MultiSelect = false;
            this.listViewActivities.Name = "listViewActivities";
            this.listViewActivities.Size = new System.Drawing.Size(875, 408);
            this.listViewActivities.TabIndex = 1;
            this.listViewActivities.UseCompatibleStateImageBehavior = false;
            this.listViewActivities.View = System.Windows.Forms.View.Details;
            // 
            // activityIdHeader
            // 
            this.activityIdHeader.Text = "Activity Id";
            this.activityIdHeader.Width = 100;
            // 
            // activityTitleHeader
            // 
            this.activityTitleHeader.Text = "Title";
            this.activityTitleHeader.Width = 160;
            // 
            // activityStartTimeHeader
            // 
            this.activityStartTimeHeader.Text = "Start Time";
            this.activityStartTimeHeader.Width = 140;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(15, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 41);
            this.label2.TabIndex = 0;
            this.label2.Text = "Activities";
            // 
            // ActivitiesControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlActivities);
            this.Name = "ActivitiesControl";
            this.Size = new System.Drawing.Size(1086, 641);
            this.pnlActivities.ResumeLayout(false);
            this.pnlActivities.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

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
