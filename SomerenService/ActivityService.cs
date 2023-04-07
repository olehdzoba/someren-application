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

        public bool CreateActivity(string title, DateTime startTime)
        {
            Activity activity = new Activity()
            {
                Title = title,
                StartTime = startTime,
            };
           return  activityDao.Create(activity);
        }

        public void Update(int activityid, string title, DateTime startdate)
        {
            activityDao.Update(activityid, title, startdate);
        }

        public void Delete(Activity activity)
        {
            activityDao.Delete(activity);
        }

        public void ValidateActivityProperties(string title, DateTime startDate)
        {
            if (string.IsNullOrEmpty(title))
                throw new Exception("Title cannot be empty");
            
            if (string.IsNullOrEmpty(startDate.ToString()))
                throw new Exception("Start Date cannot be empty");
        }
    }
}
