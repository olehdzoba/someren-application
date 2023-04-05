using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class TimetableControl : UserControl
    {
        private int weekOffset = 0;
        TimetableDayPanel monday;
        TimetableDayPanel tuesday;
        TimetableDayPanel wednesday;
        TimetableDayPanel thursday;
        TimetableDayPanel friday;

        public TimetableControl()
        {
            InitializeComponent();
            InitializeTimetable();
        }

        public void DisplayTimetable()
        {
            ClearTimetable();

            List<Activity> activities = GetActivities();
            TimetableService timetableService = new TimetableService();

            DateTime lastActivityTime = activities[activities.Count - 1].StartTime;
            int displayedWeek = timetableService.GetWeekNumber(lastActivityTime) + weekOffset;
            DateTime displayedDate = timetableService.GetDateWithOffset(lastActivityTime, weekOffset);

            UpdateTimetableDates(displayedDate);

            foreach (Activity activity in activities)
            {
                if (timetableService.GetWeekNumber(activity.StartTime) == displayedWeek)
                {
                    FillTimetableActivity(activity);
                }
            }
        }

        private void InitializeTimetable()
        {
            monday = new TimetableDayPanel(DayOfWeek.Monday);
            tuesday = new TimetableDayPanel(DayOfWeek.Tuesday);
            wednesday = new TimetableDayPanel(DayOfWeek.Wednesday);
            thursday = new TimetableDayPanel(DayOfWeek.Thursday);
            friday = new TimetableDayPanel(DayOfWeek.Friday);

            daysFlowLayoutPanel.Controls.Add(monday);
            daysFlowLayoutPanel.Controls.Add(tuesday);
            daysFlowLayoutPanel.Controls.Add(wednesday);
            daysFlowLayoutPanel.Controls.Add(thursday);
            daysFlowLayoutPanel.Controls.Add(friday);
        }

        private void ClearTimetable()
        {
            monday.ClearActivities();
            tuesday.ClearActivities();
            wednesday.ClearActivities();
            thursday.ClearActivities();
            friday.ClearActivities();
        }

        private void FillTimetableActivity(Activity activity)
        {
            switch (activity.StartTime.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    monday.AddActivity(activity);
                    break;
                case DayOfWeek.Tuesday:
                    tuesday.AddActivity(activity);
                    break;
                case DayOfWeek.Wednesday:
                    wednesday.AddActivity(activity);
                    break;
                case DayOfWeek.Thursday:
                    thursday.AddActivity(activity);
                    break;
                case DayOfWeek.Friday:
                    friday.AddActivity(activity);
                    break;
            }
        }

        private void UpdateTimetableDates(DateTime date)
        {
            TimetableService timetableService = new TimetableService();
            List<DateTime> weekdays = timetableService.GetWeekDays(date);

            foreach (DateTime weekday in weekdays)
            {
                switch (weekday.DayOfWeek)
                {
                    case DayOfWeek.Monday:
                        monday.SetDate(weekday);
                        break;
                    case DayOfWeek.Tuesday:
                        tuesday.SetDate(weekday);
                        break;
                    case DayOfWeek.Wednesday:
                        wednesday.SetDate(weekday);
                        break;
                    case DayOfWeek.Thursday:
                        thursday.SetDate(weekday);
                        break;
                    case DayOfWeek.Friday:
                        friday.SetDate(weekday);
                        break;
                }
            }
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

        private void previousWeekButton_Click(object sender, EventArgs e)
        {
            weekOffset -= 1;
            DisplayTimetable();
        }

        private void nextWeekButton_Click(object sender, EventArgs e)
        {
            weekOffset += 1;
            DisplayTimetable();
        }
    }
}
