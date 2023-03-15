using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SomerenDAL
{
    public class LecturerDao : BaseDao
    {

        public List<Lecturer> GetAllLecturers()
        {
            string query = "SELECT LecturerNumber, FirstName, LastName, TelephoneNumber, BirthDate, FROM Lecturers";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadTables(ExecuteSelectQuery(query, sqlParameters));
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
