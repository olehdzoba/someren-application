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
            pnlParticipants = new System.Windows.Forms.Panel();
            RemoveButton_Participant = new System.Windows.Forms.Button();
            AddButton_Participants = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            listViewNotParticipant = new System.Windows.Forms.ListView();
            SelectionActivitylbl = new System.Windows.Forms.Label();
            ActivityBox = new System.Windows.Forms.ComboBox();
            pictureBox3 = new System.Windows.Forms.PictureBox();
            listViewParticipants = new System.Windows.Forms.ListView();
            Participantlbl = new System.Windows.Forms.Label();
            pnlParticipants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pnlParticipants
            // 
            pnlParticipants.BackColor = System.Drawing.SystemColors.ActiveCaption;
            pnlParticipants.Controls.Add(RemoveButton_Participant);
            pnlParticipants.Controls.Add(AddButton_Participants);
            pnlParticipants.Controls.Add(label1);
            pnlParticipants.Controls.Add(listViewNotParticipant);
            pnlParticipants.Controls.Add(SelectionActivitylbl);
            pnlParticipants.Controls.Add(ActivityBox);
            pnlParticipants.Controls.Add(pictureBox3);
            pnlParticipants.Controls.Add(listViewParticipants);
            pnlParticipants.Controls.Add(Participantlbl);
            pnlParticipants.Location = new System.Drawing.Point(7, 8);
            pnlParticipants.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pnlParticipants.Name = "pnlParticipants";
            pnlParticipants.Size = new System.Drawing.Size(936, 465);
            pnlParticipants.TabIndex = 6;
            // 
            // RemoveButton_Participant
            // 
            RemoveButton_Participant.Location = new System.Drawing.Point(734, 268);
            RemoveButton_Participant.Margin = new System.Windows.Forms.Padding(2);
            RemoveButton_Participant.Name = "RemoveButton_Participant";
            RemoveButton_Participant.Size = new System.Drawing.Size(80, 22);
            RemoveButton_Participant.TabIndex = 8;
            RemoveButton_Participant.Text = "Remove";
            RemoveButton_Participant.UseVisualStyleBackColor = true;
            // 
            // AddButton_Participants
            // 
            AddButton_Participants.Location = new System.Drawing.Point(736, 229);
            AddButton_Participants.Margin = new System.Windows.Forms.Padding(2);
            AddButton_Participants.Name = "AddButton_Participants";
            AddButton_Participants.Size = new System.Drawing.Size(80, 22);
            AddButton_Participants.TabIndex = 7;
            AddButton_Participants.Text = "Add";
            AddButton_Participants.UseVisualStyleBackColor = true;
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
            label1.Text = "Usual Students";
            // 
            // listViewNotParticipant
            // 
            listViewNotParticipant.FullRowSelect = true;
            listViewNotParticipant.Location = new System.Drawing.Point(374, 42);
            listViewNotParticipant.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            listViewNotParticipant.Name = "listViewNotParticipant";
            listViewNotParticipant.Size = new System.Drawing.Size(335, 307);
            listViewNotParticipant.TabIndex = 5;
            listViewNotParticipant.UseCompatibleStateImageBehavior = false;
            listViewNotParticipant.View = System.Windows.Forms.View.Details;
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
            // listViewParticipants
            // 
            listViewParticipants.FullRowSelect = true;
            listViewParticipants.Location = new System.Drawing.Point(16, 42);
            listViewParticipants.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            listViewParticipants.Name = "listViewParticipants";
            listViewParticipants.Size = new System.Drawing.Size(335, 307);
            listViewParticipants.TabIndex = 1;
            listViewParticipants.UseCompatibleStateImageBehavior = false;
            listViewParticipants.View = System.Windows.Forms.View.Details;
            // 
            // Participantlbl
            // 
            Participantlbl.AutoSize = true;
            Participantlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            Participantlbl.Location = new System.Drawing.Point(13, 7);
            Participantlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Participantlbl.Name = "Participantlbl";
            Participantlbl.Size = new System.Drawing.Size(136, 32);
            Participantlbl.TabIndex = 0;
            Participantlbl.Text = "Participants";
            // 
            // ParticipantsControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlParticipants);
            Margin = new System.Windows.Forms.Padding(2);
            Name = "ParticipantsControl";
            Size = new System.Drawing.Size(947, 476);
            pnlParticipants.ResumeLayout(false);
            pnlParticipants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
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
    }
}
