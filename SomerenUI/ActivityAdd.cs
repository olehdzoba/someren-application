using System;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class ActivityAdd : Form
    {
        public ActivityAdd()
        {
            InitializeComponent();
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
            AddActivityButton.Text = "Edit Activity";
        }
    }
}
