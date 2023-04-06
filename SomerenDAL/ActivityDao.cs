using SomerenModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SomerenDAL
{
    public class ActivityDao : BaseDao
    {
        public List<Activity> GetAll()
        {
            string query = "SELECT ActivityId, Title, StartTime FROM Activities ORDER BY StartTime";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }

        public DateTime GetLastTime()
        {
            string query = "SELECT TOP 1 StartTime FROM Activities ORDER BY StartTime DESC";
            return (DateTime)ExecuteSelectQuery(query, new SqlParameter[0]).Rows[0]["StartTime"];
        }

        public DateTime GetFirstTime()
        {
            string query = "SELECT TOP 1 StartTime FROM Activities ORDER BY StartTime ASC";
            return (DateTime)ExecuteSelectQuery(query, new SqlParameter[0]).Rows[0]["StartTime"];
        }

        private List<Activity> ReadTables(DataTable dataTable)
        {
            List<Activity> activities = new List<Activity>();

            foreach (DataRow dr in dataTable.Rows)
            {
                Activity activity = new Activity()
                {
                    ActivityId = (int)dr["ActivityId"],
                    Title = (string)dr["Title"],
                    StartTime = (DateTime)dr["StartTime"],
                };

                activities.Add(activity);
            }

            return activities;
        }

        public void Create(Activity activity)
        {
            string query = @"INSERT INTO Activity (Title, StartTime)
                                VALUES (@Title, @StartTime)";
            var sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@Id", activity.ActivityId),
                new SqlParameter("@Title",activity.Title),
                new SqlParameter("@StartTime", activity.StartTime),
            };

            ExecuteEditQuery(query, sqlParameters);
        }
        public void Update(int activityid, string title, DateTime startdate)
        {
            string query = @"UPDATE Activity 
                                SET Title = @Title,StartTime = @StartTime
                                WHERE ActivityId = @Id";


            var sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@Id", activityid),
                new SqlParameter("@Title", title),
                new SqlParameter("@StartTime", startdate),
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void Delete(Activity activity)
        {
            string query = "DELETE FROM Activity WHERE ActivityId = @Id";
            SqlParameter[] sqlParameters = new SqlParameter[] { new SqlParameter("@Id", activity.ActivityId) };
            ExecuteEditQuery(query, sqlParameters);
        }
    }
}
