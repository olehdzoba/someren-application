using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenService
{
    public class TimetableService
    {
        public DateTime ValidateInputDate(DateTime start, DateTime end, DateTime input)
        {
            if (input < start)
            {
                return start;
            }
            else if (input > end)
            {
                return end;
            }
            else
            {
                return input;
            }
        }

        public int CountWeeksBetween(DateTime start, DateTime end)
        {
            TimeSpan timeSpan = end - start;
            int totalWeeks = (int)Math.Floor(timeSpan.Days / 7f);
            return totalWeeks;
        }

        public int GetWeekNumber(DateTime date)
        {
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        public DateTime GetWeekStart(DateTime date)
        {
            DateTime monday = date.AddDays(-(int)date.DayOfWeek + (int)DayOfWeek.Monday);
            return monday;
        }

        public List<DateTime> GetWeekDays(DateTime date)
        {
            List<DateTime> weekdays = new List<DateTime>();

            DateTime monday = GetWeekStart(date);

            weekdays.Add(monday); // Monday
            weekdays.Add(monday.AddDays(1)); // Tuesday
            weekdays.Add(monday.AddDays(2)); // Wednesday
            weekdays.Add(monday.AddDays(3)); // Thursday
            weekdays.Add(monday.AddDays(4)); // Friday

            return weekdays;
        }
    }
}
