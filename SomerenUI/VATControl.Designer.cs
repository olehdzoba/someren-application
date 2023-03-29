namespace SomerenUI
{
    partial class VATControl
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
            pnlDrinks = new System.Windows.Forms.Panel();
            TotalVATlbl = new System.Windows.Forms.Label();
            TotalVATHighlbl = new System.Windows.Forms.Label();
            TotalVATlowlbl = new System.Windows.Forms.Label();
            endOfQuarterBox = new System.Windows.Forms.TextBox();
            quarterRunslbl2 = new System.Windows.Forms.Label();
            quarterRunslbl = new System.Windows.Forms.Label();
            TotalVATBox = new System.Windows.Forms.TextBox();
            VAThighBox = new System.Windows.Forms.TextBox();
            VATlowBox = new System.Windows.Forms.TextBox();
            quarterBox = new System.Windows.Forms.ComboBox();
            SelectQuarterlbl = new System.Windows.Forms.Label();
            yearBox = new System.Windows.Forms.ComboBox();
            SelectYearlbl = new System.Windows.Forms.Label();
            beginOfQuarterBox = new System.Windows.Forms.TextBox();
            pictureBoxVAT = new System.Windows.Forms.PictureBox();
            VATlbl = new System.Windows.Forms.Label();
            pnlDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVAT).BeginInit();
            SuspendLayout();
            // 
            // pnlDrinks
            // 
            pnlDrinks.BackColor = System.Drawing.SystemColors.ActiveCaption;
            pnlDrinks.Controls.Add(TotalVATlbl);
            pnlDrinks.Controls.Add(TotalVATHighlbl);
            pnlDrinks.Controls.Add(TotalVATlowlbl);
            pnlDrinks.Controls.Add(endOfQuarterBox);
            pnlDrinks.Controls.Add(quarterRunslbl2);
            pnlDrinks.Controls.Add(quarterRunslbl);
            pnlDrinks.Controls.Add(TotalVATBox);
            pnlDrinks.Controls.Add(VAThighBox);
            pnlDrinks.Controls.Add(VATlowBox);
            pnlDrinks.Controls.Add(quarterBox);
            pnlDrinks.Controls.Add(SelectQuarterlbl);
            pnlDrinks.Controls.Add(yearBox);
            pnlDrinks.Controls.Add(SelectYearlbl);
            pnlDrinks.Controls.Add(beginOfQuarterBox);
            pnlDrinks.Controls.Add(pictureBoxVAT);
            pnlDrinks.Controls.Add(VATlbl);
            pnlDrinks.Location = new System.Drawing.Point(10, 11);
            pnlDrinks.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            pnlDrinks.Name = "pnlDrinks";
            pnlDrinks.Size = new System.Drawing.Size(1739, 992);
            pnlDrinks.TabIndex = 5;
            // 
            // TotalVATlbl
            // 
            TotalVATlbl.AutoSize = true;
            TotalVATlbl.Location = new System.Drawing.Point(244, 595);
            TotalVATlbl.Name = "TotalVATlbl";
            TotalVATlbl.Size = new System.Drawing.Size(297, 32);
            TotalVATlbl.TabIndex = 16;
            TotalVATlbl.Text = "Total VAT amount payable:";
            // 
            // TotalVATHighlbl
            // 
            TotalVATHighlbl.AutoSize = true;
            TotalVATHighlbl.Location = new System.Drawing.Point(244, 538);
            TotalVATHighlbl.Name = "TotalVATHighlbl";
            TotalVATHighlbl.Size = new System.Drawing.Size(481, 32);
            TotalVATHighlbl.TabIndex = 15;
            TotalVATHighlbl.Text = "Total VAT (high tariff, 21%) amount payable:";
            // 
            // TotalVATlowlbl
            // 
            TotalVATlowlbl.AutoSize = true;
            TotalVATlowlbl.Location = new System.Drawing.Point(244, 467);
            TotalVATlowlbl.Name = "TotalVATlowlbl";
            TotalVATlowlbl.Size = new System.Drawing.Size(457, 32);
            TotalVATlowlbl.TabIndex = 14;
            TotalVATlowlbl.Text = "Total VAT (low tariff, 6%) amount payable:";
            // 
            // endOfQuarterBox
            // 
            endOfQuarterBox.BackColor = System.Drawing.SystemColors.ActiveCaption;
            endOfQuarterBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            endOfQuarterBox.Location = new System.Drawing.Point(731, 381);
            endOfQuarterBox.Name = "endOfQuarterBox";
            endOfQuarterBox.ReadOnly = true;
            endOfQuarterBox.Size = new System.Drawing.Size(200, 32);
            endOfQuarterBox.TabIndex = 13;
            // 
            // quarterRunslbl2
            // 
            quarterRunslbl2.AutoSize = true;
            quarterRunslbl2.Location = new System.Drawing.Point(666, 381);
            quarterRunslbl2.Name = "quarterRunslbl2";
            quarterRunslbl2.Size = new System.Drawing.Size(41, 32);
            quarterRunslbl2.TabIndex = 12;
            quarterRunslbl2.Text = "to:";
            // 
            // quarterRunslbl
            // 
            quarterRunslbl.AutoSize = true;
            quarterRunslbl.Location = new System.Drawing.Point(244, 381);
            quarterRunslbl.Name = "quarterRunslbl";
            quarterRunslbl.Size = new System.Drawing.Size(211, 32);
            quarterRunslbl.TabIndex = 11;
            quarterRunslbl.Text = "Quarter runs from:";
            // 
            // TotalVATBox
            // 
            TotalVATBox.BackColor = System.Drawing.SystemColors.ActiveCaption;
            TotalVATBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            TotalVATBox.Location = new System.Drawing.Point(731, 605);
            TotalVATBox.Name = "TotalVATBox";
            TotalVATBox.Size = new System.Drawing.Size(200, 32);
            TotalVATBox.TabIndex = 10;
            // 
            // VAThighBox
            // 
            VAThighBox.BackColor = System.Drawing.SystemColors.ActiveCaption;
            VAThighBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            VAThighBox.Location = new System.Drawing.Point(731, 538);
            VAThighBox.Name = "VAThighBox";
            VAThighBox.Size = new System.Drawing.Size(200, 32);
            VAThighBox.TabIndex = 9;
            // 
            // VATlowBox
            // 
            VATlowBox.BackColor = System.Drawing.SystemColors.ActiveCaption;
            VATlowBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            VATlowBox.Location = new System.Drawing.Point(731, 467);
            VATlowBox.Name = "VATlowBox";
            VATlowBox.Size = new System.Drawing.Size(200, 32);
            VATlowBox.TabIndex = 8;
            // 
            // quarterBox
            // 
            quarterBox.FormattingEnabled = true;
            quarterBox.Items.AddRange(new object[] { "Quater 1", "Quater 2", "Quater 3", "Quater 4" });
            quarterBox.Location = new System.Drawing.Point(566, 238);
            quarterBox.Name = "quarterBox";
            quarterBox.Size = new System.Drawing.Size(241, 40);
            quarterBox.TabIndex = 7;
            quarterBox.SelectedIndexChanged += quarterBox_SelectedIndexChanged;
            // 
            // SelectQuarterlbl
            // 
            SelectQuarterlbl.AutoSize = true;
            SelectQuarterlbl.Location = new System.Drawing.Point(257, 246);
            SelectQuarterlbl.Name = "SelectQuarterlbl";
            SelectQuarterlbl.Size = new System.Drawing.Size(167, 32);
            SelectQuarterlbl.TabIndex = 6;
            SelectQuarterlbl.Text = "Select quarter:";
            // 
            // yearBox
            // 
            yearBox.FormattingEnabled = true;
            yearBox.Location = new System.Drawing.Point(566, 158);
            yearBox.Name = "yearBox";
            yearBox.Size = new System.Drawing.Size(241, 40);
            yearBox.TabIndex = 5;
            yearBox.SelectedIndexChanged += yearBox_SelectedIndexChanged;
            // 
            // SelectYearlbl
            // 
            SelectYearlbl.AutoSize = true;
            SelectYearlbl.Location = new System.Drawing.Point(257, 166);
            SelectYearlbl.Name = "SelectYearlbl";
            SelectYearlbl.Size = new System.Drawing.Size(135, 32);
            SelectYearlbl.TabIndex = 4;
            SelectYearlbl.Text = "Select year:";
            // 
            // beginOfQuarterBox
            // 
            beginOfQuarterBox.BackColor = System.Drawing.SystemColors.ActiveCaption;
            beginOfQuarterBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            beginOfQuarterBox.Location = new System.Drawing.Point(461, 381);
            beginOfQuarterBox.Name = "beginOfQuarterBox";
            beginOfQuarterBox.ReadOnly = true;
            beginOfQuarterBox.Size = new System.Drawing.Size(200, 32);
            beginOfQuarterBox.TabIndex = 3;
            // 
            // pictureBoxVAT
            // 
            pictureBoxVAT.Image = Properties.Resources.someren;
            pictureBoxVAT.Location = new System.Drawing.Point(1495, 0);
            pictureBoxVAT.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            pictureBoxVAT.Name = "pictureBoxVAT";
            pictureBoxVAT.Size = new System.Drawing.Size(240, 262);
            pictureBoxVAT.TabIndex = 2;
            pictureBoxVAT.TabStop = false;
            // 
            // VATlbl
            // 
            VATlbl.AutoSize = true;
            VATlbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            VATlbl.Location = new System.Drawing.Point(24, 14);
            VATlbl.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            VATlbl.Name = "VATlbl";
            VATlbl.Size = new System.Drawing.Size(108, 65);
            VATlbl.TabIndex = 0;
            VATlbl.Text = "VAT";
            // 
            // VATControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlDrinks);
            Name = "VATControl";
            Size = new System.Drawing.Size(1755, 1010);
            pnlDrinks.ResumeLayout(false);
            pnlDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVAT).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlDrinks;
        private System.Windows.Forms.PictureBox pictureBoxVAT;
        private System.Windows.Forms.Label VATlbl;
        private System.Windows.Forms.ComboBox quarterBox;
        private System.Windows.Forms.Label SelectQuarterlbl;
        private System.Windows.Forms.ComboBox yearBox;
        private System.Windows.Forms.Label SelectYearlbl;
        private System.Windows.Forms.TextBox beginOfQuarterBox;
        private System.Windows.Forms.Label TotalVATlbl;
        private System.Windows.Forms.Label TotalVATHighlbl;
        private System.Windows.Forms.Label TotalVATlowlbl;
        private System.Windows.Forms.TextBox endOfQuarterBox;
        private System.Windows.Forms.Label quarterRunslbl2;
        private System.Windows.Forms.Label quarterRunslbl;
        private System.Windows.Forms.TextBox TotalVATBox;
        private System.Windows.Forms.TextBox VAThighBox;
        private System.Windows.Forms.TextBox VATlowBox;
    }
}
