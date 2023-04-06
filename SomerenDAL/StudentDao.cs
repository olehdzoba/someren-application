using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;
using System;
using System.Linq;

namespace SomerenDAL
{
    public class StudentDao : BaseDao
    {
        public List<Student> GetAll()
        {
            string query = "SELECT StudentNumber, FirstName, LastName, TelephoneNumber, Class FROM Students";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }


        public List<Student> GetParticipants(Activity activity)
        {
            string query = @"SELECT Students.StudentNumber, FirstName, LastName, TelephoneNumber, Class
	                            FROM StudentActivity 
		                            JOIN Students ON StudentActivity.StudentNumber = Students.StudentNumber
		                            JOIN Activities ON StudentActivity.ActivityId = Activities.ActivityId
	                            WHERE Activities.ActivityId = @ActivityId";

            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@ActivityId", activity.ActivityId)
            };

            return ReadTables(ExecuteSelectQuery(query, sqlParameters));
        }

        public List<Student> GetNonParticipants(Activity activity)
        {
            List<Student> allStudents = GetAll();
            List<Student> participants = GetParticipants(activity);

            List<Student> nonParticipants = allStudents.Where(student => !participants.Any(participant => participant.StudentNumber == student.StudentNumber)).ToList();
            return nonParticipants;
        }

        public void AddParticipant(Student student, Activity activity)
        {
            string query = @"INSERT INTO StudentActivity (StudentNumber, ActivityId)
                                VALUES (@StudentNumber, @ActivityId)";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@StudentNumber", student.StudentNumber),
                new SqlParameter("@ActivityId", activity.ActivityId),
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void DeleteParticipant(Student student, Activity activity)
        {
            string query = @"DELETE FROM StudentActivity WHERE StudentNumber = @StudentNumber AND ActivityId = @ActivityId";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@StudentNumber", student.StudentNumber),
                new SqlParameter("@ActivityId", activity.ActivityId),
            };
            ExecuteEditQuery(query, sqlParameters);
        }
        public List<Student> ParticipantCheck(Activity activity)
        {
            List<Student> allStudents = GetAll();
            List<Student> participants = GetParticipants(activity);

            List<Student> nonParticipants = allStudents.Where(student => !participants.Any(participant => participant.StudentNumber == student.StudentNumber)).ToList();
            return nonParticipants;
        }

        private List<Student> ReadTables(DataTable dataTable)
        {
            List<Student> students = new List<Student>();

            foreach (DataRow dr in dataTable.Rows)
            {
                Student student = new Student()
                {
                    StudentNumber = (int)dr["StudentNumber"],
                    FirstName = (string)dr["FirstName"],
                    LastName = (string)dr["LastName"],
                    TelephoneNumber = (string)dr["TelephoneNumber"],
                    Class = (string)dr["Class"]
                };

                students.Add(student);
            }

            return students;
        }
    }
}