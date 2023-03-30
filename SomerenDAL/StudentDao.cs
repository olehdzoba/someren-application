using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;
using System;

namespace SomerenDAL
{
    public class StudentDao : BaseDao
    {
        public List<Student> GetAll()
        {
            string query = "SELECT StudentNumber, FirstName, LastName, TelephoneNumber, Class FROM Students";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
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