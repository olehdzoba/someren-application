using System;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class ActivitiesDialog : Form
    {
        public ActivitiesDialog()
        {
            InitializeComponent();
            StartTimePicker.Format = DateTimePickerFormat.Custom;
            StartTimePicker.CustomFormat = "dd-MM-yyyy HH:mm";
        }
        public bool Submitted { get; set; }

        public string Title
        {
            get
            {
                return ActivityTitle.Text;
            }
            set
            {
                ActivityTitle.Text = value;
            }
        }
        public DateTime StartTime
        {
            get
            {
                return StartTimePicker.Value;
            }
            set
            {
                StartTimePicker.Value = value;
            }
        }

        private void AddActivityButton_Click(object sender, EventArgs e)
        {
            Submitted = true;
            Close();
        }
        public void SetEditButton()
        {
            AddActivityButton.Text = "Edit activity";
        }
    }
}
