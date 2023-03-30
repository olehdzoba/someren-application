using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SomerenModel;
using SomerenService;

namespace SomerenUI
{
    public partial class TimetableDayPanel : UserControl
    {
        private DayOfWeek day;
        public TimetableDayPanel(DayOfWeek day)
        {
            InitializeComponent();
            this.day = day;
            dayLabel.Text = day.ToString();
        }

        public void AddActivity(Activity activity)
        {
            if (activitiesListView.Items.Count == 0)
            {
                pnlDay.BringToFront();   
            }

            List<Lecturer> supervisors = GetActivitySupervisor(activity);
            string supervisorsField;
            
            if (supervisors == null)
            {
                supervisorsField = "ERROR";
            }
            else if (supervisors.Count == 0)
            {
                supervisorsField = "Unsupervised";
            }
            else
            {
                supervisorsField = string.Join(", ", supervisors.Select(supervisor => supervisor.FullName));
            }

            ListViewItem li = new ListViewItem(new string[]
            {
                activity.Title,
                activity.StartTime.ToString("dd-MM-yyyy HH:mm"),
                supervisorsField
            });

            li.Tag = activity;

            activitiesListView.Items.Add(li);
        }

        public void ClearActivities()
        {
            activitiesListView.Items.Clear();
            pnlNoActivities.BringToFront();
        }

        public void SetDate(DateTime date)
        {
            dayLabel.Text = $"{date.DayOfWeek} ({date.ToString("dd-MM-yyyy")})";
        }

        private List<Lecturer> GetActivitySupervisor(Activity activity)
        {
            try
            {
                LecturerService lecturerService = new LecturerService();
                return lecturerService.GetSupervisors(activity);
            } catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the supervisors: " + e.Message);
                return null;
            }
        }
    }
}
