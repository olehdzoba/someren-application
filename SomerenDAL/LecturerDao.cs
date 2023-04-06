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

        public List<Lecturer> GetNonSupervisors(Activity activity)
        {
            List<Lecturer> allLecturers = GetAll();
            List<Lecturer> supervisors = GetSupervisors(activity);

            List<Lecturer> nonSupervisors = allLecturers.Where(lecturer => !supervisors.Any(supervisor => supervisor.LecturerNumber == lecturer.LecturerNumber)).ToList();
            return nonSupervisors;
        }

        public void AddSupervisor(Lecturer lecturer, Activity activity)
        {
            string query = @"INSERT INTO LecturerActivity (LecturerNumber, ActivityID)
                                VALUES (@LecturerNumber, @ActivityID)";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@LecturerNumber", lecturer.LecturerNumber),
                new SqlParameter("@ActivityID", activity.ActivityID),
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void DeleteSupervisor(Lecturer lecturer, Activity activity)
        {
            string query = @"DELETE FROM LecturerActivity WHERE LecturerNumber = @LecturerNumber AND ActivityID = @ActivityID";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@LecturerNumber", lecturer.LecturerNumber),
                new SqlParameter("@ActivityID", activity.ActivityID),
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
