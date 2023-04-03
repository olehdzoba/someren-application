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
            label1 = new System.Windows.Forms.Label();
            listViewNotSupervisor = new System.Windows.Forms.ListView();
            SelectionActivitylbl = new System.Windows.Forms.Label();
            ActivityBox = new System.Windows.Forms.ComboBox();
            pictureBox3 = new System.Windows.Forms.PictureBox();
            listViewSupervisors = new System.Windows.Forms.ListView();
            Supervisorlbl = new System.Windows.Forms.Label();
            AddButton_Supervisors = new System.Windows.Forms.Button();
            RemoveButton_Supervisor = new System.Windows.Forms.Button();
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
            pnlSupervisors.Location = new System.Drawing.Point(13, 16);
            pnlSupervisors.Margin = new System.Windows.Forms.Padding(6);
            pnlSupervisors.Name = "pnlSupervisors";
            pnlSupervisors.Size = new System.Drawing.Size(1739, 992);
            pnlSupervisors.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label1.Location = new System.Drawing.Point(694, 19);
            label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(349, 65);
            label1.TabIndex = 6;
            label1.Text = "Usual Lecturers";
            // 
            // listViewNotSupervisor
            // 
            listViewNotSupervisor.Location = new System.Drawing.Point(694, 90);
            listViewNotSupervisor.Margin = new System.Windows.Forms.Padding(6);
            listViewNotSupervisor.Name = "listViewNotSupervisor";
            listViewNotSupervisor.Size = new System.Drawing.Size(618, 650);
            listViewNotSupervisor.TabIndex = 5;
            listViewNotSupervisor.UseCompatibleStateImageBehavior = false;
            listViewNotSupervisor.View = System.Windows.Forms.View.Details;
            // 
            // SelectionActivitylbl
            // 
            SelectionActivitylbl.AutoSize = true;
            SelectionActivitylbl.Location = new System.Drawing.Point(1364, 332);
            SelectionActivitylbl.Name = "SelectionActivitylbl";
            SelectionActivitylbl.Size = new System.Drawing.Size(214, 32);
            SelectionActivitylbl.TabIndex = 4;
            SelectionActivitylbl.Text = "Choose an activity:";
            // 
            // ActivityBox
            // 
            ActivityBox.FormattingEnabled = true;
            ActivityBox.Items.AddRange(new object[] { "1", "2" });
            ActivityBox.Location = new System.Drawing.Point(1364, 390);
            ActivityBox.Name = "ActivityBox";
            ActivityBox.Size = new System.Drawing.Size(242, 40);
            ActivityBox.TabIndex = 3;
            ActivityBox.SelectedIndexChanged += ActivityBox_SelectedIndexChanged;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.someren;
            pictureBox3.Location = new System.Drawing.Point(1495, 0);
            pictureBox3.Margin = new System.Windows.Forms.Padding(6);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new System.Drawing.Size(240, 262);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // listViewSupervisors
            // 
            listViewSupervisors.Location = new System.Drawing.Point(29, 90);
            listViewSupervisors.Margin = new System.Windows.Forms.Padding(6);
            listViewSupervisors.Name = "listViewSupervisors";
            listViewSupervisors.Size = new System.Drawing.Size(618, 650);
            listViewSupervisors.TabIndex = 1;
            listViewSupervisors.UseCompatibleStateImageBehavior = false;
            listViewSupervisors.View = System.Windows.Forms.View.Details;
            // 
            // Supervisorlbl
            // 
            Supervisorlbl.AutoSize = true;
            Supervisorlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            Supervisorlbl.Location = new System.Drawing.Point(24, 14);
            Supervisorlbl.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            Supervisorlbl.Name = "Supervisorlbl";
            Supervisorlbl.Size = new System.Drawing.Size(271, 65);
            Supervisorlbl.TabIndex = 0;
            Supervisorlbl.Text = "Supervisors";
            // 
            // AddButton_Supervisors
            // 
            AddButton_Supervisors.Location = new System.Drawing.Point(1366, 488);
            AddButton_Supervisors.Name = "AddButton_Supervisors";
            AddButton_Supervisors.Size = new System.Drawing.Size(150, 46);
            AddButton_Supervisors.TabIndex = 7;
            AddButton_Supervisors.Text = "Add";
            AddButton_Supervisors.UseVisualStyleBackColor = true;
            // 
            // RemoveButton_Supervisor
            // 
            RemoveButton_Supervisor.Location = new System.Drawing.Point(1364, 573);
            RemoveButton_Supervisor.Name = "RemoveButton_Supervisor";
            RemoveButton_Supervisor.Size = new System.Drawing.Size(150, 46);
            RemoveButton_Supervisor.TabIndex = 8;
            RemoveButton_Supervisor.Text = "Remove";
            RemoveButton_Supervisor.UseVisualStyleBackColor = true;
            // 
            // SupervisorsControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlSupervisors);
            Name = "SupervisorsControl";
            Size = new System.Drawing.Size(1758, 1014);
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
    }
}
