using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SomerenDAL
{
    public class LecturerDao : BaseDao
    {

        public List<Lecturer> GetAll()
        {
            string query = "SELECT LecturerNumber, FirstName, LastName, TelephoneNumber, BirthDate FROM Lecturers";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }

        public List<Lecturer> GetSupervisors(Activity activity)
        {
            string query = @"SELECT Lecturers.LecturerNumber, FirstName, LastName, TelephoneNumber, BirthDate
	                            FROM LecturerActivity 
		                            JOIN Lecturers ON LecturerActivity.LecturerNumber = Lecturers.LecturerNumber
		                            JOIN Activities ON LecturerActivity.ActivityId = Activities.ActivityId
	                            WHERE Activities.ActivityId = @ActivityId";

            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@ActivityId", activity.ActivityId)
            };

            return ReadTables(ExecuteSelectQuery(query, sqlParameters));
        }

        public bool IsSupervisor(Lecturer lecturer)
        {
            string query = "SELECT COUNT(*) AS Supervises FROM LecturerActivity WHERE LecturerNumber = @LecturerNumber";
            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@LecturerNumber", lecturer.LecturerNumber)
            };

            return (int)ExecuteSelectQuery(query, sqlParameters).Rows[0]["Supervises"] > 0;
        }

        public void CreateSupervisor(Lecturer lecturer, Activity activity)
        {
            string query = @"INSERT INTO LecturerActivity (LecturerNumber, ActivityId)
                                VALUES (@LecturerNumber, @ActivityId)";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@LecturerNumber", lecturer.LecturerNumber),
                new SqlParameter("@ActivityId", activity.ActivityId),
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void DeleteSupervisor(Lecturer lecturer, Activity activity)
        {
            string query = @"DELETE FROM LecturerActivity WHERE LecturerNumber = @LecturerNumber AND ActivityId = @ActivityId";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@LecturerNumber", lecturer.LecturerNumber),
                new SqlParameter("@ActivityId", activity.ActivityId),
            };
            ExecuteEditQuery(query, sqlParameters);
        }

        
        private List<Lecturer> ReadTables(DataTable dataTable)
        {
            List<Lecturer> lecturers = new List<Lecturer>();

            foreach (DataRow row in dataTable.Rows)
            {
                Lecturer lecturer = new Lecturer()
                {
                    LecturerNumber = (int)row["LecturerNumber"],
                    FirstName = (string)row["FirstName"],
                    LastName = (string)row["LastName"],
                    TelephoneNumber = (string)row["TelephoneNumber"],
                    BirthDate = (DateTime)row["BirthDate"]
                };
                lecturers.Add(lecturer);
            }

            return lecturers;
        }
    }
}
