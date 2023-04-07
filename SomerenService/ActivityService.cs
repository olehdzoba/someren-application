using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenService
{
    public class ActivityService
    {
        private ActivityDao activityDao;
        public ActivityService()
        {
            activityDao = new ActivityDao();
        }

        public List<Activity> GetActivities()
        {
            List<Activity> activities = activityDao.GetAll();
            return activities;
        }

        public DateTime GetLastActivityTime()
        {
            return activityDao.GetLastTime();
        }

        public DateTime GetFirstActivityTime()
        {
            return activityDao.GetFirstTime();
        }

        public void CreateActivity(string title, DateTime startTime)
        {
            Activity activity = new Activity()
            {
                Title = title,
                StartTime = startTime,
            };

           activityDao.Create(activity);
        }

        public void Update(int activityid, string title, DateTime startdate)
        {
            activityDao.Update(activityid, title, startdate);
        }

        public void Delete(Activity activity)
        {
            activityDao.Delete(activity);
        }

        public void ValidateActivityProperties(string title, DateTime startTime)
        {
            if (string.IsNullOrEmpty(title))
                throw new Exception("Title cannot be empty");

            List<Activity> activities = GetActivities();
            foreach (Activity activity in activities)
            {
                // dates are converted to string to ignore seconds
                if (activity.Title == title && 
                    activity.StartTime.ToString("dd-MM-yyyy HH:mm") == startTime.ToString("dd-MM-yyyy HH:mm"))
                {
                    throw new Exception("Activity has the same title and start time as another one");
                }
            }
        }
    }
}
