using SomerenService;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class ActivitiesControl : UserControl
    {
        public ActivitiesControl()
        {
            InitializeComponent();
        }

        public void DisplayActivities()
        {
            List<Activity> activities = GetActivities();
            if (activities != null) RenderActivitiesList(activities);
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

        private void RenderActivitiesList(List<Activity> activities)
        {

            listViewActivities.Items.Clear();

            foreach (Activity activity in activities)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    activity.ActivityId.ToString(),
                    activity.Title,
                    activity.StartTime.ToString("dd-MM-yyy HH:ss")
                });


                li.Tag = activity;
                listViewActivities.Items.Add(li);
            }
        }
    }
}
