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
        
        public ActivityService() {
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
    }
}
