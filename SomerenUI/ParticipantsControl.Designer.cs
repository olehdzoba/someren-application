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
            this.buttonCheckout = new System.Windows.Forms.Button();
            this.labelAmount = new System.Windows.Forms.Label();
            this.listViewNotParticipant = new System.Windows.Forms.ListView();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader7 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader8 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader9 = new System.Windows.Forms.ColumnHeader();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBoxStudents = new System.Windows.Forms.PictureBox();
            this.listViewParticipants = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.Participantlbl = new System.Windows.Forms.Label();
            this.SelectionActivitylbl = new System.Windows.Forms.Label();
            this.ActivityBox = new System.Windows.Forms.ComboBox();
            this.AddButton_Participants = new System.Windows.Forms.Button();
            this.RemoveButton_Participant = new System.Windows.Forms.Button();
            this.pnlParticipants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxStudents)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlParticipants
            // 
            this.pnlParticipants.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlParticipants.Controls.Add(this.RemoveButton_Participant);
            this.pnlParticipants.Controls.Add(this.AddButton_Participants);
            this.pnlParticipants.Controls.Add(this.ActivityBox);
            this.pnlParticipants.Controls.Add(this.SelectionActivitylbl);
            this.pnlParticipants.Controls.Add(this.buttonCheckout);
            this.pnlParticipants.Controls.Add(this.labelAmount);
            this.pnlParticipants.Controls.Add(this.listViewNotParticipant);
            this.pnlParticipants.Controls.Add(this.label1);
            this.pnlParticipants.Controls.Add(this.pictureBoxStudents);
            this.pnlParticipants.Controls.Add(this.listViewParticipants);
            this.pnlParticipants.Controls.Add(this.Participantlbl);
            this.pnlParticipants.Location = new System.Drawing.Point(7, 9);
            this.pnlParticipants.Margin = new System.Windows.Forms.Padding(5);
            this.pnlParticipants.Name = "pnlParticipants";
            this.pnlParticipants.Size = new System.Drawing.Size(1338, 775);
            this.pnlParticipants.TabIndex = 5;
            // 
            // buttonCheckout
            // 
            this.buttonCheckout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonCheckout.Location = new System.Drawing.Point(1061, 686);
            this.buttonCheckout.Margin = new System.Windows.Forms.Padding(2);
            this.buttonCheckout.Name = "buttonCheckout";
            this.buttonCheckout.Size = new System.Drawing.Size(249, 46);
            this.buttonCheckout.TabIndex = 7;
            this.buttonCheckout.Text = "Check Out";
            this.buttonCheckout.UseVisualStyleBackColor = true;
            this.buttonCheckout.Visible = false;
            // 
            // labelAmount
            // 
            this.labelAmount.AutoSize = true;
            this.labelAmount.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelAmount.Location = new System.Drawing.Point(15, 686);
            this.labelAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAmount.Name = "labelAmount";
            this.labelAmount.Size = new System.Drawing.Size(263, 38);
            this.labelAmount.TabIndex = 6;
            this.labelAmount.Text = "Amount to be paid: ";
            this.labelAmount.Visible = false;
            // 
            // listViewNotParticipant
            // 
            this.listViewNotParticipant.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9});
            this.listViewNotParticipant.FullRowSelect = true;
            this.listViewNotParticipant.Location = new System.Drawing.Point(534, 70);
            this.listViewNotParticipant.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.listViewNotParticipant.Name = "listViewNotParticipant";
            this.listViewNotParticipant.Size = new System.Drawing.Size(477, 509);
            this.listViewNotParticipant.TabIndex = 5;
            this.listViewNotParticipant.UseCompatibleStateImageBehavior = false;
            this.listViewNotParticipant.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "DrinkID";
            this.columnHeader4.Width = 70;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Title";
            this.columnHeader5.Width = 110;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Alcoholic";
            this.columnHeader6.Width = 110;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Price";
            this.columnHeader7.Width = 110;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Stock Quantity";
            this.columnHeader8.Width = 110;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "VAT";
            this.columnHeader9.Width = 140;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(534, 15);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 48);
            this.label1.TabIndex = 4;
            this.label1.Text = "Usual Students";
            // 
            // pictureBoxStudents
            // 
            this.pictureBoxStudents.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBoxStudents.Location = new System.Drawing.Point(1150, 0);
            this.pictureBoxStudents.Margin = new System.Windows.Forms.Padding(5);
            this.pictureBoxStudents.Name = "pictureBoxStudents";
            this.pictureBoxStudents.Size = new System.Drawing.Size(185, 205);
            this.pictureBoxStudents.TabIndex = 2;
            this.pictureBoxStudents.TabStop = false;
            // 
            // listViewParticipants
            // 
            this.listViewParticipants.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listViewParticipants.FullRowSelect = true;
            this.listViewParticipants.Location = new System.Drawing.Point(23, 70);
            this.listViewParticipants.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.listViewParticipants.Name = "listViewParticipants";
            this.listViewParticipants.Size = new System.Drawing.Size(477, 509);
            this.listViewParticipants.TabIndex = 1;
            this.listViewParticipants.UseCompatibleStateImageBehavior = false;
            this.listViewParticipants.View = System.Windows.Forms.View.Details;
            this.listViewParticipants.SelectedIndexChanged += new System.EventHandler(this.listViewStudents_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Student number";
            this.columnHeader1.Width = 180;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "First name";
            this.columnHeader2.Width = 180;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Last name";
            this.columnHeader3.Width = 180;
            // 
            // Participantlbl
            // 
            this.Participantlbl.AutoSize = true;
            this.Participantlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Participantlbl.Location = new System.Drawing.Point(19, 12);
            this.Participantlbl.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Participantlbl.Name = "Participantlbl";
            this.Participantlbl.Size = new System.Drawing.Size(203, 48);
            this.Participantlbl.TabIndex = 0;
            this.Participantlbl.Text = "Participants";
            // 
            // SelectionActivitylbl
            // 
            this.SelectionActivitylbl.AutoSize = true;
            this.SelectionActivitylbl.Location = new System.Drawing.Point(1049, 260);
            this.SelectionActivitylbl.Name = "SelectionActivitylbl";
            this.SelectionActivitylbl.Size = new System.Drawing.Size(160, 25);
            this.SelectionActivitylbl.TabIndex = 4;
            this.SelectionActivitylbl.Text = "Choose an activity:";
            // 
            // ActivityBox
            // 
            this.ActivityBox.FormattingEnabled = true;
            this.ActivityBox.Location = new System.Drawing.Point(1049, 305);
            this.ActivityBox.Name = "ActivityBox";
            this.ActivityBox.Size = new System.Drawing.Size(187, 33);
            this.ActivityBox.TabIndex = 3;
            // 
            // AddButton_Participants
            // 
            this.AddButton_Participants.Location = new System.Drawing.Point(1051, 382);
            this.AddButton_Participants.Name = "AddButton_Participants";
            this.AddButton_Participants.Size = new System.Drawing.Size(114, 37);
            this.AddButton_Participants.TabIndex = 7;
            this.AddButton_Participants.Text = "Add";
            this.AddButton_Participants.UseVisualStyleBackColor = true;
            // 
            // RemoveButton_Participant
            // 
            this.RemoveButton_Participant.Location = new System.Drawing.Point(1049, 447);
            this.RemoveButton_Participant.Name = "RemoveButton_Participant";
            this.RemoveButton_Participant.Size = new System.Drawing.Size(114, 37);
            this.RemoveButton_Participant.TabIndex = 8;
            this.RemoveButton_Participant.Text = "Remove";
            this.RemoveButton_Participant.UseVisualStyleBackColor = true;
            // 
            // ParticipantsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlParticipants);
            this.Name = "ParticipantsControl";
            this.Size = new System.Drawing.Size(1353, 793);
            this.pnlParticipants.ResumeLayout(false);
            this.pnlParticipants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxStudents)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlParticipants;
        private System.Windows.Forms.Button buttonCheckout;
        private System.Windows.Forms.Label labelAmount;
        private System.Windows.Forms.ListView listViewNotParticipant;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBoxStudents;
        private System.Windows.Forms.ListView listViewParticipants;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Label Participantlbl;
        private System.Windows.Forms.Button RemoveButton_Participant;
        private System.Windows.Forms.Button AddButton_Participants;
        private System.Windows.Forms.ComboBox ActivityBox;
        private System.Windows.Forms.Label SelectionActivitylbl;
    }
}
