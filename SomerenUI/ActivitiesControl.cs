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
            try
            {
                List<Activity> activities = GetActivities();
                RenderActivitiesList(activities);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the activities: " + e.Message);
            }
        }

        private List<Activity> GetActivities()
        {
            ActivityService activityService = new ActivityService();
            List<Activity> activities = activityService.GetActivities();
            return activities;
        }

        private void RenderActivitiesList(List<Activity> activities)
        {

            listViewActivities.Clear();

            listViewActivities.View = View.Details;
            listViewActivities.Columns.Add("Activity ID", 150);
            listViewActivities.Columns.Add("Title", 200);
            listViewActivities.Columns.Add("Start Time", 200);

            foreach (Activity activity in activities)
            {
                ListViewItem li = new ListViewItem(activity.ActivityID.ToString());


                li.SubItems.Add(activity.Title);
                li.SubItems.Add(activity.StartTime.ToString());

                li.Tag = activity;
                listViewActivities.Items.Add(li);
            }
        }

        private void listViewActivities_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
