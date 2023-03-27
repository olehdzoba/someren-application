using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class TimetableControl : UserControl
    {
        public TimetableControl()
        {
            InitializeComponent();
        }

        public void DisplayTimetable()
        {
            daysFlowLayoutPanel.Controls.Clear();
            List<Activity> activities = GetActivities();

            TimetableDayPanel monday = new TimetableDayPanel(DayOfWeek.Monday, activities);
            TimetableDayPanel tuesday = new TimetableDayPanel(DayOfWeek.Tuesday, activities);
            TimetableDayPanel wednesday = new TimetableDayPanel(DayOfWeek.Wednesday, activities);
            TimetableDayPanel thursday = new TimetableDayPanel(DayOfWeek.Thursday, activities);
            TimetableDayPanel friday = new TimetableDayPanel(DayOfWeek.Friday, activities);

            daysFlowLayoutPanel.Controls.Add(monday);
            daysFlowLayoutPanel.Controls.Add(tuesday);
            daysFlowLayoutPanel.Controls.Add(wednesday);
            daysFlowLayoutPanel.Controls.Add(thursday);
            daysFlowLayoutPanel.Controls.Add(friday);
        }

        private List<Activity> GetActivities()
        {
            try
            {
                ActivityService activityService = new ActivityService();
                List<Activity> activities = activityService.GetActivities();
                return activities;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the activities: " + e.Message);
                return null;
            }
        }
    }
}
