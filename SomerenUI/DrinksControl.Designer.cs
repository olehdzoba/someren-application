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
            this.pictureBoxDrinks = new System.Windows.Forms.PictureBox();
            this.listViewDrinks = new System.Windows.Forms.ListView();
            this.drinksLabel = new System.Windows.Forms.Label();
            this.pnlDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDrinks)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlDrinks
            // 
            this.pnlDrinks.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlDrinks.Controls.Add(this.deleteDrinkButton);
            this.pnlDrinks.Controls.Add(this.editDrinkButton);
            this.pnlDrinks.Controls.Add(this.addDrinkButton);
            this.pnlDrinks.Controls.Add(this.pictureBoxDrinks);
            this.pnlDrinks.Controls.Add(this.listViewDrinks);
            this.pnlDrinks.Controls.Add(this.drinksLabel);
            this.pnlDrinks.Location = new System.Drawing.Point(8, 10);
            this.pnlDrinks.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDrinks.Name = "pnlDrinks";
            this.pnlDrinks.Size = new System.Drawing.Size(1070, 620);
            this.pnlDrinks.TabIndex = 4;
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
            // pictureBoxDrinks
            // 
            this.pictureBoxDrinks.Image = global::SomerenUI.Properties.Resources.someren;
            this.pictureBoxDrinks.Location = new System.Drawing.Point(920, 0);
            this.pictureBoxDrinks.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxDrinks.Name = "pictureBoxDrinks";
            this.pictureBoxDrinks.Size = new System.Drawing.Size(148, 164);
            this.pictureBoxDrinks.TabIndex = 2;
            this.pictureBoxDrinks.TabStop = false;
            // 
            // listViewDrinks
            // 
            this.listViewDrinks.FullRowSelect = true;
            this.listViewDrinks.Location = new System.Drawing.Point(18, 56);
            this.listViewDrinks.Margin = new System.Windows.Forms.Padding(4);
            this.listViewDrinks.Name = "listViewDrinks";
            this.listViewDrinks.Size = new System.Drawing.Size(875, 408);
            this.listViewDrinks.TabIndex = 1;
            this.listViewDrinks.UseCompatibleStateImageBehavior = false;
            this.listViewDrinks.View = System.Windows.Forms.View.Details;
            // 
            // drinksLabel
            // 
            this.drinksLabel.AutoSize = true;
            this.drinksLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.drinksLabel.Location = new System.Drawing.Point(15, 9);
            this.drinksLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.drinksLabel.Name = "drinksLabel";
            this.drinksLabel.Size = new System.Drawing.Size(101, 41);
            this.drinksLabel.TabIndex = 0;
            this.drinksLabel.Text = "Drinks";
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
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDrinks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDrinks;
        private System.Windows.Forms.PictureBox pictureBoxDrinks;
        private System.Windows.Forms.ListView listViewDrinks;
        private System.Windows.Forms.Label drinksLabel;
        private System.Windows.Forms.Button deleteDrinkButton;
        private System.Windows.Forms.Button editDrinkButton;
        private System.Windows.Forms.Button addDrinkButton;
    }
}
