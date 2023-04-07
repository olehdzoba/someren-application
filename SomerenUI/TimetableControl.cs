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
        private DateTime initialTimetableDate;
        private DateTime previousSelectedDate;

        private TimetableDayPanel monday;
        private TimetableDayPanel tuesday;
        private TimetableDayPanel wednesday;
        private TimetableDayPanel thursday;
        private TimetableDayPanel friday;

        private TimetableService timetableService;
        private ActivityService activityService;

        public TimetableControl()
        {
            InitializeComponent();
            InitializeTimetable();

            timetableService = new TimetableService();
            activityService = new ActivityService();

            DateTime firstActivityTime = activityService.GetFirstActivityTime();
            DateTime lastActivityTime = activityService.GetLastActivityTime();

            initialTimetableDate = timetableService.ValidateInputDate(firstActivityTime, lastActivityTime, DateTime.Now);

            timetableDatePicker.MinDate = firstActivityTime;
            timetableDatePicker.MaxDate = lastActivityTime;
            
            timetableDatePicker.Value = initialTimetableDate;
            previousSelectedDate = timetableDatePicker.Value;
        }

        public void DisplayTimetable()
        {
            DisableControls();
            ClearTimetable();

            List<Activity> activities = GetActivities();

            int displayedWeek = timetableService.GetWeekNumber(initialTimetableDate) + weekOffset;
            DateTime displayedDate = initialTimetableDate.AddDays(7 * weekOffset);

            UpdateTimetableWeek(displayedWeek);
            UpdateTimetableDates(displayedDate);

            Refresh();

            foreach (Activity activity in activities)
            {
                if (timetableService.GetWeekNumber(activity.StartTime) == displayedWeek)
                {
                    FillTimetableActivity(activity);
                }
            }

            DisplayDays();
            EnableControls();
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

        private void DisableControls()
        {
            previousWeekButton.Enabled = false;
            timetableDatePicker.Enabled = false;
            nextWeekButton.Enabled = false;
        }

        private void EnableControls()
        {
            previousWeekButton.Enabled = true;
            timetableDatePicker.Enabled = true;
            nextWeekButton.Enabled = true;
        }

        private void DisplayDays()
        {
            monday.DisplayActivities();
            tuesday.DisplayActivities();
            wednesday.DisplayActivities();
            thursday.DisplayActivities();
            friday.DisplayActivities();
            Refresh();
        }

        private void ClearTimetable()
        {
            monday.ClearActivities();
            tuesday.ClearActivities();
            wednesday.ClearActivities();
            thursday.ClearActivities();
            friday.ClearActivities();
            Refresh();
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

        private void UpdateTimetableWeek(int weekNumber)
        {
            weekLabel.Text = $"Showing timetable for week {weekNumber}";
        }

        private void UpdateTimetableDates(DateTime date)
        {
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

        private void timetableDatePicker_CloseUp(object sender, EventArgs e)
        {
            if (previousSelectedDate == timetableDatePicker.Value) return;

            previousSelectedDate = timetableDatePicker.Value;
            weekOffset = timetableService.CountWeeksBetween(initialTimetableDate, timetableDatePicker.Value);

            DisplayTimetable();
        }
    }
}
