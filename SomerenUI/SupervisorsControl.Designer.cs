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
            this.SelectionActivitylbl = new System.Windows.Forms.Label();
            this.ActivityBox = new System.Windows.Forms.ComboBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.listViewSupervisors = new System.Windows.Forms.ListView();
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
            this.pnlSupervisors.Location = new System.Drawing.Point(8, 10);
            this.pnlSupervisors.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSupervisors.Name = "pnlSupervisors";
            this.pnlSupervisors.Size = new System.Drawing.Size(1070, 620);
            this.pnlSupervisors.TabIndex = 6;
            // 
            // RemoveButton_Supervisor
            // 
            this.RemoveButton_Supervisor.Location = new System.Drawing.Point(839, 358);
            this.RemoveButton_Supervisor.Margin = new System.Windows.Forms.Padding(2);
            this.RemoveButton_Supervisor.Name = "RemoveButton_Supervisor";
            this.RemoveButton_Supervisor.Size = new System.Drawing.Size(92, 29);
            this.RemoveButton_Supervisor.TabIndex = 8;
            this.RemoveButton_Supervisor.Text = "Remove";
            this.RemoveButton_Supervisor.UseVisualStyleBackColor = true;
            this.RemoveButton_Supervisor.Click += new System.EventHandler(this.RemoveButton_Supervisor_Click);
            // 
            // AddButton_Supervisors
            // 
            this.AddButton_Supervisors.Location = new System.Drawing.Point(841, 305);
            this.AddButton_Supervisors.Margin = new System.Windows.Forms.Padding(2);
            this.AddButton_Supervisors.Name = "AddButton_Supervisors";
            this.AddButton_Supervisors.Size = new System.Drawing.Size(92, 29);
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
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 41);
            this.label1.TabIndex = 6;
            this.label1.Text = "Usual Lecturers";
            // 
            // listViewNotSupervisor
            // 
            this.listViewNotSupervisor.FullRowSelect = true;
            this.listViewNotSupervisor.Location = new System.Drawing.Point(427, 56);
            this.listViewNotSupervisor.Margin = new System.Windows.Forms.Padding(4);
            this.listViewNotSupervisor.Name = "listViewNotSupervisor";
            this.listViewNotSupervisor.Size = new System.Drawing.Size(382, 408);
            this.listViewNotSupervisor.TabIndex = 5;
            this.listViewNotSupervisor.UseCompatibleStateImageBehavior = false;
            this.listViewNotSupervisor.View = System.Windows.Forms.View.Details;
            // 
            // SelectionActivitylbl
            // 
            this.SelectionActivitylbl.AutoSize = true;
            this.SelectionActivitylbl.Location = new System.Drawing.Point(839, 208);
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
            this.ActivityBox.Margin = new System.Windows.Forms.Padding(2);
            this.ActivityBox.Name = "ActivityBox";
            this.ActivityBox.Size = new System.Drawing.Size(150, 28);
            this.ActivityBox.TabIndex = 3;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBox3.Location = new System.Drawing.Point(920, 0);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(148, 164);
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // listViewSupervisors
            // 
            this.listViewSupervisors.FullRowSelect = true;
            this.listViewSupervisors.Location = new System.Drawing.Point(18, 56);
            this.listViewSupervisors.Margin = new System.Windows.Forms.Padding(4);
            this.listViewSupervisors.Name = "listViewSupervisors";
            this.listViewSupervisors.Size = new System.Drawing.Size(382, 408);
            this.listViewSupervisors.TabIndex = 1;
            this.listViewSupervisors.UseCompatibleStateImageBehavior = false;
            this.listViewSupervisors.View = System.Windows.Forms.View.Details;
            // 
            // Supervisorlbl
            // 
            this.Supervisorlbl.AutoSize = true;
            this.Supervisorlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Supervisorlbl.Location = new System.Drawing.Point(15, 9);
            this.Supervisorlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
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
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "SupervisorsControl";
            this.Size = new System.Drawing.Size(1082, 634);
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
    }
}
