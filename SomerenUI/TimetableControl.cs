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

            Panel monday = CreateDayPanel(DayOfWeek.Monday, activities);
            Panel tuesday = CreateDayPanel(DayOfWeek.Tuesday, activities);
            Panel wednesday = CreateDayPanel(DayOfWeek.Wednesday, activities);
            Panel thursday = CreateDayPanel(DayOfWeek.Thursday, activities);
            Panel friday = CreateDayPanel(DayOfWeek.Friday, activities);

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

        private Panel CreateDayPanel(DayOfWeek day, List<Activity> activities)
        {
            Panel dayPanel = new Panel();

            dayPanel.Dock = DockStyle.Top;
            dayPanel.Width = 400;
            dayPanel.Height = (int)(daysFlowLayoutPanel.Height * 0.7);
            dayPanel.Margin = new Padding(0, 0, 10, 0);

            TableLayoutPanel tableLayout = new TableLayoutPanel();
            tableLayout.Dock = DockStyle.Fill;

            Label dayLabel = CreateDayLabel(day);
            ListView dayView = CreateDayView(day, activities);

            tableLayout.Controls.Add(dayLabel, 0, 0);
            tableLayout.Controls.Add(dayView, 0, 1);

            dayPanel.Controls.Add(tableLayout);

            return dayPanel;
        }

        private Label CreateDayLabel(DayOfWeek day)
        {
            Label dayLabel = new Label();

            dayLabel.Text = day.ToString();
            dayLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            return dayLabel;
        }

        private ListView CreateDayView(DayOfWeek day, List<Activity> activities)
        {
            ListView dayView = new ListView();

            dayView.Dock = DockStyle.Fill;
            dayView.Top = 30;


            List<ListViewItem> items = new List<ListViewItem>();
            foreach (Activity activity in activities)
            {
                if (activity.StartTime.DayOfWeek == day)
                {
                    ListViewItem li = new ListViewItem(activity.Title);
                    li.SubItems.Add(activity.StartTime.ToString("dd-MM-yyyy HH:mm"));

                    li.Tag = activity;
                    items.Add(li);
                }
            }

            dayView.View = View.Details;

            if (items.Count > 0)
            {

                dayView.Columns.Add("Title", 140);
                dayView.Columns.Add("Start Time", 140);

                foreach (ListViewItem li in items)
                {
                    dayView.Items.Add(li);
                }
            }
            else
            {
                dayView.Columns.Add("", 300);
                dayView.Items.Add("No activities for " + day.ToString());
            }

            return dayView;
        }

    }
}
