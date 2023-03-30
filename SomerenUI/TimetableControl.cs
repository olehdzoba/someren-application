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

            int lastActivityWeek = GetWeekNumber(activities[activities.Count - 1].StartTime);
            int displayedWeek = lastActivityWeek + weekOffset;
            DateTime displayedWeekStart = GetWeekStart(activities[activities.Count - 1].StartTime.AddDays(weekOffset * 7));

            foreach (Activity activity in activities)
            {
                if (GetWeekNumber(activity.StartTime) == displayedWeek)
                {
                    FillTimetableActivity(activity);
                }
            }

            UpdateTimetableDates(displayedWeekStart);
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
            List<DateTime> weekdays = GetWeekDays(date);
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

        private int GetWeekNumber(DateTime date)
        {
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }
        public static DateTime GetWeekStart(DateTime date)
        {
            // Calculate the Monday of the week
            DateTime monday = date.AddDays(-(int)date.DayOfWeek + (int)DayOfWeek.Monday);

            return monday;
        }

        public static List<DateTime> GetWeekDays(DateTime date)
        {
            List<DateTime> weekdays = new List<DateTime>();

            // Calculate the Monday of the week
            DateTime monday = date.AddDays(-(int)date.DayOfWeek + (int)DayOfWeek.Monday);

            // Add the dates for all weekdays of the week
            weekdays.Add(monday); // Monday
            weekdays.Add(monday.AddDays(1)); // Tuesday
            weekdays.Add(monday.AddDays(2)); // Wednesday
            weekdays.Add(monday.AddDays(3)); // Thursday
            weekdays.Add(monday.AddDays(4)); // Friday

            return weekdays;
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
