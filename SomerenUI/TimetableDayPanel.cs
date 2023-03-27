using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SomerenModel;
using SomerenService;

namespace SomerenUI
{
    public partial class TimetableDayPanel : UserControl
    {
        public TimetableDayPanel(DayOfWeek day, List<Activity> activities)
        {
            InitializeComponent();
            SetLabel(day);
            SetActivities(day, activities);
        }

        private void SetLabel(DayOfWeek day)
        {
            dayLabel.Text = day.ToString();
        }

        private void SetActivities(DayOfWeek day, List<Activity> activities)
        {
            List<ListViewItem> items = new List<ListViewItem>();
            foreach (Activity activity in activities)
            {
                if (activity.StartTime.DayOfWeek == day)
                {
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
                    items.Add(li);
                }
            }

            if (items.Count > 0)
            {
                foreach (ListViewItem li in items)
                {
                    activitiesListView.Items.Add(li);
                }
            }
            else
            {
                ShowNoActivities();
            }
        }

        private void ShowNoActivities()
        {
            pnlNoActivities.BringToFront();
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
