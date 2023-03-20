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
            this.pnlDrinks = new System.Windows.Forms.Panel();
            this.deleteDrinkButton = new System.Windows.Forms.Button();
            this.editDrinkButton = new System.Windows.Forms.Button();
            this.addDrinkButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.listViewDrinks = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlDrinks
            // 
            this.pnlDrinks.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlDrinks.Controls.Add(this.deleteDrinkButton);
            this.pnlDrinks.Controls.Add(this.editDrinkButton);
            this.pnlDrinks.Controls.Add(this.addDrinkButton);
            this.pnlDrinks.Controls.Add(this.pictureBox1);
            this.pnlDrinks.Controls.Add(this.listViewDrinks);
            this.pnlDrinks.Controls.Add(this.label1);
            this.pnlDrinks.Location = new System.Drawing.Point(8, 10);
            this.pnlDrinks.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDrinks.Name = "pnlDrinks";
            this.pnlDrinks.Size = new System.Drawing.Size(1070, 620);
            this.pnlDrinks.TabIndex = 4;
            // 
            // deleteDrinkButton
            // 
            this.deleteDrinkButton.Location = new System.Drawing.Point(799, 553);
            this.deleteDrinkButton.Name = "deleteDrinkButton";
            this.deleteDrinkButton.Size = new System.Drawing.Size(94, 29);
            this.deleteDrinkButton.TabIndex = 5;
            this.deleteDrinkButton.Text = "Delete";
            this.deleteDrinkButton.UseVisualStyleBackColor = true;
            this.deleteDrinkButton.Click += new System.EventHandler(this.deleteDrinkButton_Click);
            // 
            // editDrinkButton
            // 
            this.editDrinkButton.Location = new System.Drawing.Point(691, 553);
            this.editDrinkButton.Name = "editDrinkButton";
            this.editDrinkButton.Size = new System.Drawing.Size(94, 29);
            this.editDrinkButton.TabIndex = 4;
            this.editDrinkButton.Text = "Edit";
            this.editDrinkButton.UseVisualStyleBackColor = true;
            this.editDrinkButton.Click += new System.EventHandler(this.editDrinkButton_Click);
            // 
            // addDrinkButton
            // 
            this.addDrinkButton.Location = new System.Drawing.Point(18, 553);
            this.addDrinkButton.Name = "addDrinkButton";
            this.addDrinkButton.Size = new System.Drawing.Size(94, 29);
            this.addDrinkButton.TabIndex = 3;
            this.addDrinkButton.Text = "Add";
            this.addDrinkButton.UseVisualStyleBackColor = true;
            this.addDrinkButton.Click += new System.EventHandler(this.addDrinkButton_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBox1.Location = new System.Drawing.Point(920, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(148, 164);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // listViewDrinks
            // 
            this.listViewDrinks.Location = new System.Drawing.Point(18, 56);
            this.listViewDrinks.Margin = new System.Windows.Forms.Padding(4);
            this.listViewDrinks.Name = "listViewDrinks";
            this.listViewDrinks.Size = new System.Drawing.Size(875, 408);
            this.listViewDrinks.TabIndex = 1;
            this.listViewDrinks.UseCompatibleStateImageBehavior = false;
            this.listViewDrinks.View = System.Windows.Forms.View.Details;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(15, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Drinks";
            // 
            // DrinksControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.pnlDrinks);
            this.Name = "DrinksControl";
            this.Size = new System.Drawing.Size(1082, 634);
            this.pnlDrinks.ResumeLayout(false);
            this.pnlDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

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
