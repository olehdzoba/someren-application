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
            pnlSupervisors = new System.Windows.Forms.Panel();
            RemoveButton_Supervisor = new System.Windows.Forms.Button();
            AddButton_Supervisors = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            listViewNotSupervisor = new System.Windows.Forms.ListView();
            NotViserNumber = new System.Windows.Forms.ColumnHeader();
            LFirstName = new System.Windows.Forms.ColumnHeader();
            LLastName = new System.Windows.Forms.ColumnHeader();
            LPhoneNumber = new System.Windows.Forms.ColumnHeader();
            LBDate = new System.Windows.Forms.ColumnHeader();
            SelectionActivitylbl = new System.Windows.Forms.Label();
            ActivityBox = new System.Windows.Forms.ComboBox();
            pictureBox3 = new System.Windows.Forms.PictureBox();
            listViewSupervisors = new System.Windows.Forms.ListView();
            LecturerNumber = new System.Windows.Forms.ColumnHeader();
            FirstName = new System.Windows.Forms.ColumnHeader();
            LastName = new System.Windows.Forms.ColumnHeader();
            PhoneNumber = new System.Windows.Forms.ColumnHeader();
            BDate = new System.Windows.Forms.ColumnHeader();
            Supervisorlbl = new System.Windows.Forms.Label();
            pnlSupervisors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pnlSupervisors
            // 
            pnlSupervisors.BackColor = System.Drawing.SystemColors.ActiveCaption;
            pnlSupervisors.Controls.Add(RemoveButton_Supervisor);
            pnlSupervisors.Controls.Add(AddButton_Supervisors);
            pnlSupervisors.Controls.Add(label1);
            pnlSupervisors.Controls.Add(listViewNotSupervisor);
            pnlSupervisors.Controls.Add(SelectionActivitylbl);
            pnlSupervisors.Controls.Add(ActivityBox);
            pnlSupervisors.Controls.Add(pictureBox3);
            pnlSupervisors.Controls.Add(listViewSupervisors);
            pnlSupervisors.Controls.Add(Supervisorlbl);
            pnlSupervisors.Location = new System.Drawing.Point(7, 8);
            pnlSupervisors.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pnlSupervisors.Name = "pnlSupervisors";
            pnlSupervisors.Size = new System.Drawing.Size(936, 465);
            pnlSupervisors.TabIndex = 6;
            // 
            // RemoveButton_Supervisor
            // 
            RemoveButton_Supervisor.Location = new System.Drawing.Point(734, 268);
            RemoveButton_Supervisor.Margin = new System.Windows.Forms.Padding(2);
            RemoveButton_Supervisor.Name = "RemoveButton_Supervisor";
            RemoveButton_Supervisor.Size = new System.Drawing.Size(80, 22);
            RemoveButton_Supervisor.TabIndex = 8;
            RemoveButton_Supervisor.Text = "Remove";
            RemoveButton_Supervisor.UseVisualStyleBackColor = true;
            RemoveButton_Supervisor.Click += RemoveButton_Supervisor_Click;
            // 
            // AddButton_Supervisors
            // 
            AddButton_Supervisors.Location = new System.Drawing.Point(736, 229);
            AddButton_Supervisors.Margin = new System.Windows.Forms.Padding(2);
            AddButton_Supervisors.Name = "AddButton_Supervisors";
            AddButton_Supervisors.Size = new System.Drawing.Size(80, 22);
            AddButton_Supervisors.TabIndex = 7;
            AddButton_Supervisors.Text = "Add";
            AddButton_Supervisors.UseVisualStyleBackColor = true;
            AddButton_Supervisors.Click += AddButton_Supervisors_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label1.Location = new System.Drawing.Point(374, 9);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(175, 32);
            label1.TabIndex = 6;
            label1.Text = "Usual Lecturers";
            // 
            // listViewNotSupervisor
            // 
            listViewNotSupervisor.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { NotViserNumber, LFirstName, LLastName, LPhoneNumber, LBDate });
            listViewNotSupervisor.FullRowSelect = true;
            listViewNotSupervisor.Location = new System.Drawing.Point(374, 42);
            listViewNotSupervisor.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            listViewNotSupervisor.Name = "listViewNotSupervisor";
            listViewNotSupervisor.Size = new System.Drawing.Size(335, 307);
            listViewNotSupervisor.TabIndex = 5;
            listViewNotSupervisor.UseCompatibleStateImageBehavior = false;
            listViewNotSupervisor.View = System.Windows.Forms.View.Details;
            // 
            // NotViserNumber
            // 
            NotViserNumber.Text = "Lecturer Number";
            NotViserNumber.Width = 80;
            // 
            // LFirstName
            // 
            LFirstName.Text = "First Name";
            LFirstName.Width = 80;
            // 
            // LLastName
            // 
            LLastName.Text = "Last Name";
            LLastName.Width = 80;
            // 
            // LPhoneNumber
            // 
            LPhoneNumber.Text = "Telephone Number";
            // 
            // LBDate
            // 
            LBDate.Text = "Birth Date";
            LBDate.Width = 120;
            // 
            // SelectionActivitylbl
            // 
            SelectionActivitylbl.AutoSize = true;
            SelectionActivitylbl.Location = new System.Drawing.Point(734, 156);
            SelectionActivitylbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            SelectionActivitylbl.Name = "SelectionActivitylbl";
            SelectionActivitylbl.Size = new System.Drawing.Size(107, 15);
            SelectionActivitylbl.TabIndex = 4;
            SelectionActivitylbl.Text = "Choose an activity:";
            // 
            // ActivityBox
            // 
            ActivityBox.FormattingEnabled = true;
            ActivityBox.Items.AddRange(new object[] { "1", "2" });
            ActivityBox.Location = new System.Drawing.Point(734, 183);
            ActivityBox.Margin = new System.Windows.Forms.Padding(2);
            ActivityBox.Name = "ActivityBox";
            ActivityBox.Size = new System.Drawing.Size(132, 23);
            ActivityBox.TabIndex = 3;
            ActivityBox.SelectedIndexChanged += ActivityBox_SelectedIndexChanged_1;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.someren;
            pictureBox3.Location = new System.Drawing.Point(805, 0);
            pictureBox3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new System.Drawing.Size(130, 123);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // listViewSupervisors
            // 
            listViewSupervisors.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { LecturerNumber, FirstName, LastName, PhoneNumber, BDate });
            listViewSupervisors.FullRowSelect = true;
            listViewSupervisors.Location = new System.Drawing.Point(16, 42);
            listViewSupervisors.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            listViewSupervisors.Name = "listViewSupervisors";
            listViewSupervisors.Size = new System.Drawing.Size(335, 307);
            listViewSupervisors.TabIndex = 1;
            listViewSupervisors.UseCompatibleStateImageBehavior = false;
            listViewSupervisors.View = System.Windows.Forms.View.Details;
            // 
            // LecturerNumber
            // 
            LecturerNumber.Text = "Lecturer Number";
            LecturerNumber.Width = 80;
            // 
            // FirstName
            // 
            FirstName.Text = "First Name";
            FirstName.Width = 80;
            // 
            // LastName
            // 
            LastName.Text = "Last Name";
            LastName.Width = 80;
            // 
            // PhoneNumber
            // 
            PhoneNumber.Text = "Telephone Number";
            // 
            // BDate
            // 
            BDate.Text = "Birth Date";
            BDate.Width = 120;
            // 
            // Supervisorlbl
            // 
            Supervisorlbl.AutoSize = true;
            Supervisorlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            Supervisorlbl.Location = new System.Drawing.Point(13, 7);
            Supervisorlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Supervisorlbl.Name = "Supervisorlbl";
            Supervisorlbl.Size = new System.Drawing.Size(136, 32);
            Supervisorlbl.TabIndex = 0;
            Supervisorlbl.Text = "Supervisors";
            // 
            // SupervisorsControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlSupervisors);
            Margin = new System.Windows.Forms.Padding(2);
            Name = "SupervisorsControl";
            Size = new System.Drawing.Size(947, 476);
            pnlSupervisors.ResumeLayout(false);
            pnlSupervisors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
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
