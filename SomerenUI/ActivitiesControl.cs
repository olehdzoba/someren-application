using SomerenService;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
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

        private void RenderActivitiesList(List<Activity> activities)
        {

            listViewActivities.Items.Clear();

            foreach (Activity activity in activities)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    activity.ActivityId.ToString(),
                    activity.Title,
                    activity.StartTime.ToString("dd-MM-yyy HH:mm")
                });


                li.Tag = activity;
                listViewActivities.Items.Add(li);
            }
        }

        private void CreateActivity(string title, DateTime startTime)
        {
            try
            {
                ActivityService activityService = new ActivityService();

                activityService.ValidateActivityProperties(title, startTime);
                var IsCreated =  activityService.CreateActivity(title, startTime);

                if (IsCreated)
                {
                    MessageBox.Show("Activity Created Successfully");
                }
                else
                {
                    MessageBox.Show("Can not created Activity with same name or same time");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while creating a Activity: " + e.Message);
            }
        }

        private void addActivityBtn_Click(object sender, EventArgs e)
        {

            ActivityAdd activityAdd = new ActivityAdd();
            activityAdd.ShowDialog(this);

            if (!activityAdd.Submitted) return;

            CreateActivity(activityAdd.Title, activityAdd.StartTime);
            DisplayActivities();
        }
        private void UpdateActivity(int id, string title, DateTime startTime)
        {
            try
            {
                ActivityService activityService = new ActivityService();

                activityService.ValidateActivityProperties(title, startTime);
                activityService.Update(id, title, startTime);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while Updating the Activity: " + e.Message);
            }
        }
        private void editActivityBtn_Click(object sender, EventArgs e)
        {

            if (listViewActivities.SelectedItems.Count > 0)
            {
                ActivityAdd activityAdd = new ActivityAdd();
                activityAdd.SetEditButton();

                Activity activity = (Activity)listViewActivities.SelectedItems[0].Tag;
                
                activityAdd.Title = activity.Title;
                activityAdd.StartTime = activity.StartTime;

                activityAdd.ShowDialog(this);
                if (!activityAdd.Submitted) return;

                UpdateActivity(activity.ActivityId, activityAdd.Title, activityAdd.StartTime);

                DisplayActivities();
            }
            else
            {
                MessageBox.Show("No selected items to edit!");
            }
        }
        private void DeleteActivity(Activity activity)
        {
            try
            {
                var activityService = new ActivityService();
                activityService.Delete(activity);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while deleting the Activity: " + e.Message);
            }
        }
        private void deleteActivityBtn_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this activity?", "Delete Activity", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {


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
}
