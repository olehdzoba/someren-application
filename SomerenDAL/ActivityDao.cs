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
            string query = "SELECT ActivityID, Title, StartTime FROM Activities ORDER BY StartTime";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }

       
        private List<Activity> ReadTables(DataTable dataTable)
        {
            List<Activity> activities = new List<Activity>();
            
            foreach (DataRow dr in dataTable.Rows)
            {
                Activity activity = new Activity()
                {
                    ActivityID = (int)dr["ActivityID"],
                    Title = (string)dr["Title"],
                    StartTime = (DateTime)dr["StartTime"],
                };

                activities.Add(activity);
            }
            
            return activities;
        }
    }
}
