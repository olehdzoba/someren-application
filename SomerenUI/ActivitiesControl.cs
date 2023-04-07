using SomerenService;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Activity = SomerenModel.Activity;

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

        private void CreateActivity(string title, DateTime startTime)
        {
            try
            {
                ActivityService activityService = new ActivityService();

                activityService.ValidateActivityProperties(title);
                bool isCreated = activityService.CreateActivity(title, startTime);

                if (!isCreated)
                {
                    MessageBox.Show("Cannot create the activity with the same name and time");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while creating a Activity: " + e.Message);
            }
        }

        private void UpdateActivity(int id, string title, DateTime startTime)
        {
            try
            {
                ActivityService activityService = new ActivityService();

                activityService.ValidateActivityProperties(title);
                activityService.Update(id, title, startTime);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while updating the Activity: " + e.Message);
            }
        }

        private void DeleteActivity(Activity activity)
        {
            try
            {
                ActivityService activityService = new ActivityService();
                activityService.Delete(activity);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while deleting the Activity: " + e.Message);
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
                    activity.StartTime.ToString("dd-MM-yyyy HH:mm")
                });

                li.Tag = activity;
                listViewActivities.Items.Add(li);
            }
        }

        private void addActivityBtn_Click(object sender, EventArgs e)
        {

            ActivitiesDialog activitiesDialog = new ActivitiesDialog();
            activitiesDialog.ShowDialog(this);

            if (!activitiesDialog.Submitted) return;

            CreateActivity(activitiesDialog.Title, activitiesDialog.StartTime);
            DisplayActivities();
        }
        
        private void editActivityBtn_Click(object sender, EventArgs e)
        {
            if (listViewActivities.SelectedItems.Count > 0)
            {
                ActivitiesDialog activitiesDialog = new ActivitiesDialog();
                activitiesDialog.SetEditButton();

                Activity activity = (Activity)listViewActivities.SelectedItems[0].Tag;
                
                activitiesDialog.Title = activity.Title;
                activitiesDialog.StartTime = activity.StartTime;

                activitiesDialog.ShowDialog(this);
                if (!activitiesDialog.Submitted) return;

                UpdateActivity(activity.ActivityId, activitiesDialog.Title, activitiesDialog.StartTime);

                DisplayActivities();
            }
            else
            {
                MessageBox.Show("No selected items to edit!");
            }
        }
        
        private void deleteActivityBtn_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this activity?", "Delete Activity", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.No) return;

            if (listViewActivities.SelectedItems.Count > 0)
            {
                var activity = (Activity)listViewActivities.SelectedItems[0].Tag;

                DeleteActivity(activity);
                DisplayActivities();
            }
            else
            {
                MessageBox.Show("No selected items to delete!");
            }
        }
    }
}
