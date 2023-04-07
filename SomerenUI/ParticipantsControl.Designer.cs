namespace SomerenUI
{
    partial class ParticipantsControl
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
            this.pnlParticipants = new System.Windows.Forms.Panel();
            this.RemoveButton_Participant = new System.Windows.Forms.Button();
            this.AddButton_Participants = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listViewNotParticipant = new System.Windows.Forms.ListView();
            this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader9 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader10 = new System.Windows.Forms.ColumnHeader();
            this.SelectionActivitylbl = new System.Windows.Forms.Label();
            this.ActivityBox = new System.Windows.Forms.ComboBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.listViewParticipants = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
            this.Participantlbl = new System.Windows.Forms.Label();
            this.pnlParticipants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlParticipants
            // 
            this.pnlParticipants.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlParticipants.Controls.Add(this.RemoveButton_Participant);
            this.pnlParticipants.Controls.Add(this.AddButton_Participants);
            this.pnlParticipants.Controls.Add(this.label1);
            this.pnlParticipants.Controls.Add(this.listViewNotParticipant);
            this.pnlParticipants.Controls.Add(this.SelectionActivitylbl);
            this.pnlParticipants.Controls.Add(this.ActivityBox);
            this.pnlParticipants.Controls.Add(this.pictureBox3);
            this.pnlParticipants.Controls.Add(this.listViewParticipants);
            this.pnlParticipants.Controls.Add(this.Participantlbl);
            this.pnlParticipants.Location = new System.Drawing.Point(8, 10);
            this.pnlParticipants.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlParticipants.Name = "pnlParticipants";
            this.pnlParticipants.Size = new System.Drawing.Size(1070, 620);
            this.pnlParticipants.TabIndex = 6;
            // 
            // RemoveButton_Participant
            // 
            this.RemoveButton_Participant.Enabled = false;
            this.RemoveButton_Participant.Location = new System.Drawing.Point(839, 323);
            this.RemoveButton_Participant.Margin = new System.Windows.Forms.Padding(2);
            this.RemoveButton_Participant.Name = "RemoveButton_Participant";
            this.RemoveButton_Participant.Size = new System.Drawing.Size(91, 30);
            this.RemoveButton_Participant.TabIndex = 8;
            this.RemoveButton_Participant.Text = "Remove";
            this.RemoveButton_Participant.UseVisualStyleBackColor = true;
            this.RemoveButton_Participant.Click += new System.EventHandler(this.RemoveButton_Participant_Click_1);
            // 
            // AddButton_Participants
            // 
            this.AddButton_Participants.Enabled = false;
            this.AddButton_Participants.Location = new System.Drawing.Point(839, 289);
            this.AddButton_Participants.Margin = new System.Windows.Forms.Padding(2);
            this.AddButton_Participants.Name = "AddButton_Participants";
            this.AddButton_Participants.Size = new System.Drawing.Size(91, 30);
            this.AddButton_Participants.TabIndex = 7;
            this.AddButton_Participants.Text = "Add";
            this.AddButton_Participants.UseVisualStyleBackColor = true;
            this.AddButton_Participants.Click += new System.EventHandler(this.AddButton_Participants_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(427, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(350, 41);
            this.label1.TabIndex = 6;
            this.label1.Text = "Non-Participant Students";
            // 
            // listViewNotParticipant
            // 
            this.listViewNotParticipant.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10});
            this.listViewNotParticipant.FullRowSelect = true;
            this.listViewNotParticipant.Location = new System.Drawing.Point(427, 56);
            this.listViewNotParticipant.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.listViewNotParticipant.MultiSelect = false;
            this.listViewNotParticipant.Name = "listViewNotParticipant";
            this.listViewNotParticipant.Size = new System.Drawing.Size(382, 408);
            this.listViewNotParticipant.TabIndex = 5;
            this.listViewNotParticipant.UseCompatibleStateImageBehavior = false;
            this.listViewNotParticipant.View = System.Windows.Forms.View.Details;
            this.listViewNotParticipant.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.listViewNotParticipant_ItemSelectionChanged);
            this.listViewNotParticipant.Leave += new System.EventHandler(this.listViewNotParticipant_Leave);
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Student Number";
            this.columnHeader6.Width = 120;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "First Name";
            this.columnHeader7.Width = 120;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Last Name";
            this.columnHeader8.Width = 120;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Telephone Numebr";
            this.columnHeader9.Width = 120;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Class";
            this.columnHeader10.Width = 120;
            // 
            // SelectionActivitylbl
            // 
            this.SelectionActivitylbl.AutoSize = true;
            this.SelectionActivitylbl.Location = new System.Drawing.Point(839, 216);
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
            // listViewParticipants
            // 
            this.listViewParticipants.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.listViewParticipants.FullRowSelect = true;
            this.listViewParticipants.Location = new System.Drawing.Point(18, 56);
            this.listViewParticipants.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.listViewParticipants.MultiSelect = false;
            this.listViewParticipants.Name = "listViewParticipants";
            this.listViewParticipants.Size = new System.Drawing.Size(382, 408);
            this.listViewParticipants.TabIndex = 1;
            this.listViewParticipants.UseCompatibleStateImageBehavior = false;
            this.listViewParticipants.View = System.Windows.Forms.View.Details;
            this.listViewParticipants.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.listViewParticipants_ItemSelectionChanged);
            this.listViewParticipants.Leave += new System.EventHandler(this.listViewParticipants_Leave);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Student Number";
            this.columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "First Name";
            this.columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Last Name ";
            this.columnHeader3.Width = 120;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Telephone Numebr";
            this.columnHeader4.Width = 120;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Class";
            this.columnHeader5.Width = 120;
            // 
            // Participantlbl
            // 
            this.Participantlbl.AutoSize = true;
            this.Participantlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Participantlbl.Location = new System.Drawing.Point(15, 10);
            this.Participantlbl.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Participantlbl.Name = "Participantlbl";
            this.Participantlbl.Size = new System.Drawing.Size(281, 41);
            this.Participantlbl.TabIndex = 0;
            this.Participantlbl.Text = "Participant Students";
            // 
            // ParticipantsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlParticipants);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ParticipantsControl";
            this.Size = new System.Drawing.Size(1083, 634);
            this.pnlParticipants.ResumeLayout(false);
            this.pnlParticipants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlParticipants;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.ListView listViewParticipants;
        private System.Windows.Forms.Label Participantlbl;
        private System.Windows.Forms.Label SelectionActivitylbl;
        private System.Windows.Forms.ComboBox ActivityBox;
        private System.Windows.Forms.ListView listViewNotParticipant;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button RemoveButton_Participant;
        private System.Windows.Forms.Button AddButton_Participants;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
    }
}
