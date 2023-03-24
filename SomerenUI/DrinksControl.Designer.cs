namespace SomerenUI
{
    partial class DrinksControl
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
            deleteDrinkButton = new System.Windows.Forms.Button();
            editDrinkButton = new System.Windows.Forms.Button();
            addDrinkButton = new System.Windows.Forms.Button();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            listViewDrinks = new System.Windows.Forms.ListView();
            label1 = new System.Windows.Forms.Label();
            pnlDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlDrinks
            // 
            pnlDrinks.BackColor = System.Drawing.SystemColors.ActiveCaption;
            pnlDrinks.Controls.Add(deleteDrinkButton);
            pnlDrinks.Controls.Add(editDrinkButton);
            pnlDrinks.Controls.Add(addDrinkButton);
            pnlDrinks.Controls.Add(pictureBox1);
            pnlDrinks.Controls.Add(listViewDrinks);
            pnlDrinks.Controls.Add(label1);
            pnlDrinks.Location = new System.Drawing.Point(13, 16);
            pnlDrinks.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            pnlDrinks.Name = "pnlDrinks";
            pnlDrinks.Size = new System.Drawing.Size(1739, 992);
            pnlDrinks.TabIndex = 4;
            pnlDrinks.Paint += pnlDrinks_Paint;
            // 
            // deleteDrinkButton
            // 
            deleteDrinkButton.Location = new System.Drawing.Point(1298, 885);
            deleteDrinkButton.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            deleteDrinkButton.Name = "deleteDrinkButton";
            deleteDrinkButton.Size = new System.Drawing.Size(153, 46);
            deleteDrinkButton.TabIndex = 5;
            deleteDrinkButton.Text = "Delete";
            deleteDrinkButton.UseVisualStyleBackColor = true;
            deleteDrinkButton.Click += deleteDrinkButton_Click;
            // 
            // editDrinkButton
            // 
            editDrinkButton.Location = new System.Drawing.Point(1123, 885);
            editDrinkButton.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            editDrinkButton.Name = "editDrinkButton";
            editDrinkButton.Size = new System.Drawing.Size(153, 46);
            editDrinkButton.TabIndex = 4;
            editDrinkButton.Text = "Edit";
            editDrinkButton.UseVisualStyleBackColor = true;
            editDrinkButton.Click += editDrinkButton_Click;
            // 
            // addDrinkButton
            // 
            addDrinkButton.Location = new System.Drawing.Point(29, 885);
            addDrinkButton.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            addDrinkButton.Name = "addDrinkButton";
            addDrinkButton.Size = new System.Drawing.Size(153, 46);
            addDrinkButton.TabIndex = 3;
            addDrinkButton.Text = "Add";
            addDrinkButton.UseVisualStyleBackColor = true;
            addDrinkButton.Click += addDrinkButton_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.someren;
            pictureBox1.Location = new System.Drawing.Point(1495, 0);
            pictureBox1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(240, 262);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // listViewDrinks
            // 
            listViewDrinks.Location = new System.Drawing.Point(29, 90);
            listViewDrinks.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            listViewDrinks.Name = "listViewDrinks";
            listViewDrinks.Size = new System.Drawing.Size(1419, 650);
            listViewDrinks.TabIndex = 1;
            listViewDrinks.UseCompatibleStateImageBehavior = false;
            listViewDrinks.View = System.Windows.Forms.View.Details;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label1.Location = new System.Drawing.Point(24, 14);
            label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(162, 65);
            label1.TabIndex = 0;
            label1.Text = "Drinks";
            // 
            // DrinksControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(pnlDrinks);
            Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            Name = "DrinksControl";
            Size = new System.Drawing.Size(1758, 1014);
            pnlDrinks.ResumeLayout(false);
            pnlDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlDrinks;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ListView listViewDrinks;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button deleteDrinkButton;
        private System.Windows.Forms.Button editDrinkButton;
        private System.Windows.Forms.Button addDrinkButton;
    }
}
