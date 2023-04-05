using SomerenModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
