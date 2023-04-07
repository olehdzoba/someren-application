namespace SomerenUI
{
    partial class SupervisorsControl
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
            this.pnlSupervisors = new System.Windows.Forms.Panel();
            this.RemoveButton_Supervisor = new System.Windows.Forms.Button();
            this.AddButton_Supervisors = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listViewNotSupervisor = new System.Windows.Forms.ListView();
            this.NotViserNumber = new System.Windows.Forms.ColumnHeader();
            this.LFirstName = new System.Windows.Forms.ColumnHeader();
            this.LLastName = new System.Windows.Forms.ColumnHeader();
            this.LPhoneNumber = new System.Windows.Forms.ColumnHeader();
            this.LBDate = new System.Windows.Forms.ColumnHeader();
            this.SelectionActivitylbl = new System.Windows.Forms.Label();
            this.ActivityBox = new System.Windows.Forms.ComboBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.listViewSupervisors = new System.Windows.Forms.ListView();
            this.LecturerNumber = new System.Windows.Forms.ColumnHeader();
            this.FirstName = new System.Windows.Forms.ColumnHeader();
            this.LastName = new System.Windows.Forms.ColumnHeader();
            this.PhoneNumber = new System.Windows.Forms.ColumnHeader();
            this.BDate = new System.Windows.Forms.ColumnHeader();
            this.Supervisorlbl = new System.Windows.Forms.Label();
            this.pnlSupervisors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSupervisors
            // 
            this.pnlSupervisors.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlSupervisors.Controls.Add(this.RemoveButton_Supervisor);
            this.pnlSupervisors.Controls.Add(this.AddButton_Supervisors);
            this.pnlSupervisors.Controls.Add(this.label1);
            this.pnlSupervisors.Controls.Add(this.listViewNotSupervisor);
            this.pnlSupervisors.Controls.Add(this.SelectionActivitylbl);
            this.pnlSupervisors.Controls.Add(this.ActivityBox);
            this.pnlSupervisors.Controls.Add(this.pictureBox3);
            this.pnlSupervisors.Controls.Add(this.listViewSupervisors);
            this.pnlSupervisors.Controls.Add(this.Supervisorlbl);
            this.pnlSupervisors.Location = new System.Drawing.Point(8, 11);
            this.pnlSupervisors.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlSupervisors.Name = "pnlSupervisors";
            this.pnlSupervisors.Size = new System.Drawing.Size(1070, 620);
            this.pnlSupervisors.TabIndex = 6;
            // 
            // RemoveButton_Supervisor
            // 
            this.RemoveButton_Supervisor.Enabled = false;
            this.RemoveButton_Supervisor.Location = new System.Drawing.Point(839, 323);
            this.RemoveButton_Supervisor.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.RemoveButton_Supervisor.Name = "RemoveButton_Supervisor";
            this.RemoveButton_Supervisor.Size = new System.Drawing.Size(91, 29);
            this.RemoveButton_Supervisor.TabIndex = 8;
            this.RemoveButton_Supervisor.Text = "Remove";
            this.RemoveButton_Supervisor.UseVisualStyleBackColor = true;
            this.RemoveButton_Supervisor.Click += new System.EventHandler(this.RemoveButton_Supervisor_Click);
            // 
            // AddButton_Supervisors
            // 
            this.AddButton_Supervisors.Enabled = false;
            this.AddButton_Supervisors.Location = new System.Drawing.Point(839, 288);
            this.AddButton_Supervisors.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.AddButton_Supervisors.Name = "AddButton_Supervisors";
            this.AddButton_Supervisors.Size = new System.Drawing.Size(91, 29);
            this.AddButton_Supervisors.TabIndex = 7;
            this.AddButton_Supervisors.Text = "Add";
            this.AddButton_Supervisors.UseVisualStyleBackColor = true;
            this.AddButton_Supervisors.Click += new System.EventHandler(this.AddButton_Supervisors_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(427, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 41);
            this.label1.TabIndex = 6;
            this.label1.Text = "Usual Lecturers";
            // 
            // listViewNotSupervisor
            // 
            this.listViewNotSupervisor.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.NotViserNumber,
            this.LFirstName,
            this.LLastName,
            this.LPhoneNumber,
            this.LBDate});
            this.listViewNotSupervisor.FullRowSelect = true;
            this.listViewNotSupervisor.Location = new System.Drawing.Point(427, 56);
            this.listViewNotSupervisor.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.listViewNotSupervisor.MultiSelect = false;
            this.listViewNotSupervisor.Name = "listViewNotSupervisor";
            this.listViewNotSupervisor.Size = new System.Drawing.Size(382, 408);
            this.listViewNotSupervisor.TabIndex = 5;
            this.listViewNotSupervisor.UseCompatibleStateImageBehavior = false;
            this.listViewNotSupervisor.View = System.Windows.Forms.View.Details;
            this.listViewNotSupervisor.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.listViewNotSupervisor_ItemSelectionChanged);
            this.listViewNotSupervisor.Leave += new System.EventHandler(this.listViewNotSupervisor_Leave);
            // 
            // NotViserNumber
            // 
            this.NotViserNumber.Text = "Lecturer Number";
            this.NotViserNumber.Width = 80;
            // 
            // LFirstName
            // 
            this.LFirstName.Text = "First Name";
            this.LFirstName.Width = 80;
            // 
            // LLastName
            // 
            this.LLastName.Text = "Last Name";
            this.LLastName.Width = 80;
            // 
            // LPhoneNumber
            // 
            this.LPhoneNumber.Text = "Telephone Number";
            // 
            // LBDate
            // 
            this.LBDate.Text = "Birth Date";
            this.LBDate.Width = 120;
            // 
            // SelectionActivitylbl
            // 
            this.SelectionActivitylbl.AutoSize = true;
            this.SelectionActivitylbl.Location = new System.Drawing.Point(839, 215);
            this.SelectionActivitylbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SelectionActivitylbl.Name = "SelectionActivitylbl";
            this.SelectionActivitylbl.Size = new System.Drawing.Size(132, 20);
            this.SelectionActivitylbl.TabIndex = 4;
            this.SelectionActivitylbl.Text = "Choose an activity:";
            // 
            // ActivityBox
            // 
            this.ActivityBox.FormattingEnabled = true;
            this.ActivityBox.Items.AddRange(new object[] {
            "1",
            "2"});
            this.ActivityBox.Location = new System.Drawing.Point(839, 244);
            this.ActivityBox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.ActivityBox.Name = "ActivityBox";
            this.ActivityBox.Size = new System.Drawing.Size(150, 28);
            this.ActivityBox.TabIndex = 3;
            this.ActivityBox.SelectedIndexChanged += new System.EventHandler(this.ActivityBox_SelectedIndexChanged_1);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBox3.Location = new System.Drawing.Point(920, 0);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(149, 164);
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // listViewSupervisors
            // 
            this.listViewSupervisors.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.LecturerNumber,
            this.FirstName,
            this.LastName,
            this.PhoneNumber,
            this.BDate});
            this.listViewSupervisors.FullRowSelect = true;
            this.listViewSupervisors.Location = new System.Drawing.Point(18, 56);
            this.listViewSupervisors.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.listViewSupervisors.MultiSelect = false;
            this.listViewSupervisors.Name = "listViewSupervisors";
            this.listViewSupervisors.Size = new System.Drawing.Size(382, 408);
            this.listViewSupervisors.TabIndex = 1;
            this.listViewSupervisors.UseCompatibleStateImageBehavior = false;
            this.listViewSupervisors.View = System.Windows.Forms.View.Details;
            this.listViewSupervisors.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.listViewSupervisors_ItemSelectionChanged);
            this.listViewSupervisors.Leave += new System.EventHandler(this.listViewSupervisors_Leave);
            // 
            // LecturerNumber
            // 
            this.LecturerNumber.Text = "Lecturer Number";
            this.LecturerNumber.Width = 80;
            // 
            // FirstName
            // 
            this.FirstName.Text = "First Name";
            this.FirstName.Width = 80;
            // 
            // LastName
            // 
            this.LastName.Text = "Last Name";
            this.LastName.Width = 80;
            // 
            // PhoneNumber
            // 
            this.PhoneNumber.Text = "Telephone Number";
            // 
            // BDate
            // 
            this.BDate.Text = "Birth Date";
            this.BDate.Width = 120;
            // 
            // Supervisorlbl
            // 
            this.Supervisorlbl.AutoSize = true;
            this.Supervisorlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Supervisorlbl.Location = new System.Drawing.Point(15, 9);
            this.Supervisorlbl.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Supervisorlbl.Name = "Supervisorlbl";
            this.Supervisorlbl.Size = new System.Drawing.Size(170, 41);
            this.Supervisorlbl.TabIndex = 0;
            this.Supervisorlbl.Text = "Supervisors";
            // 
            // SupervisorsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlSupervisors);
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "SupervisorsControl";
            this.Size = new System.Drawing.Size(1083, 635);
            this.pnlSupervisors.ResumeLayout(false);
            this.pnlSupervisors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSupervisors;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.ListView listViewSupervisors;
        private System.Windows.Forms.Label Supervisorlbl;
        private System.Windows.Forms.Label SelectionActivitylbl;
        private System.Windows.Forms.ComboBox ActivityBox;
        private System.Windows.Forms.ListView listViewNotSupervisor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button RemoveButton_Supervisor;
        private System.Windows.Forms.Button AddButton_Supervisors;
        private System.Windows.Forms.ColumnHeader LecturerNumber;
        private System.Windows.Forms.ColumnHeader NotViserNumber;
        private System.Windows.Forms.ColumnHeader LFirstName;
        private System.Windows.Forms.ColumnHeader LLastName;
        private System.Windows.Forms.ColumnHeader LPhoneNumber;
        private System.Windows.Forms.ColumnHeader LBDate;
        private System.Windows.Forms.ColumnHeader FirstName;
        private System.Windows.Forms.ColumnHeader LastName;
        private System.Windows.Forms.ColumnHeader PhoneNumber;
        private System.Windows.Forms.ColumnHeader BDate;
    }
}
