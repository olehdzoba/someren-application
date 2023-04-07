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

        public bool Create(Activity activity)
        {
            string query = @"INSERT INTO Activities (Title, StartTime)
                                VALUES (@Title, @StartTime)";
            string validation = @"SELECT COUNT(*) FROM Activities WHERE Title = @Title OR StartTime = @StartTime";

            var val_sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@Title",activity.Title),
                new SqlParameter("@StartTime", activity.StartTime),
            };

            var isValid = ExecuteSelectQuery(validation, val_sqlParameters);
            
            if ((int)isValid.Rows[0][0] > 0)
            {
                return false;
            }

            var sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@Title",activity.Title),
                new SqlParameter("@StartTime", activity.StartTime),
            };

            ExecuteEditQuery(query, sqlParameters);
            return true;
        }
        public void Update(int activityid, string title, DateTime startdate)
        {
            string query = @"UPDATE Activities 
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
            string query = "DELETE FROM Activities WHERE ActivityId = @Id";
            SqlParameter[] sqlParameters = new SqlParameter[] { new SqlParameter("@Id", activity.ActivityId) };
            ExecuteEditQuery(query, sqlParameters);
        }
    }
}
