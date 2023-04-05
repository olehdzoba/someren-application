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
        private bool activitiesShown = false;

        public TimetableDayPanel(DayOfWeek day)
        {
            InitializeComponent();
            this.day = day;
            dayLabel.Text = day.ToString();
        }

        public void AddActivity(Activity activity)
        {
            List<Lecturer> supervisors = GetActivitySupervisor(activity);

            ListViewItem li = new ListViewItem(new string[]
            {
                activity.Title,
                activity.StartTime.ToString("dd-MM-yyyy HH:mm"),
                supervisors.Count == 0 ? 
                    "Unsupervised" : string.Join(", ", supervisors.Select(supervisor => supervisor.FullName))
            });

            li.Tag = activity;

            activitiesListView.Items.Add(li);

            Refresh();

            if (!activitiesShown)
            {
                pnlDay.BringToFront();
                activitiesShown = true;
            }
        }

        public void ClearActivities()
        {
            pnlNoActivities.BringToFront();
            activitiesShown = false;

            activitiesListView.Items.Clear();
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
