using SomerenDAL;
using SomerenModel;
using System.Collections.Generic;

namespace SomerenService
{
    public class StudentService
    {
        private StudentDao studentDao;

        public StudentService()
        {
            studentDao = new StudentDao();
        }

        public List<Student> GetStudents()
        {
            List<Student> students = studentDao.GetAll();
            return students;
        }

        public List<Student> GetParticipants(Activity activity)
        {
            List<Student> students = studentDao.GetParticipants(activity);
            return students;
        }

        public List<Student> GetNonParticipants(Activity activity)
        {
            List<Student> nonParticipants = studentDao.GetNonParticipants(activity);
            return nonParticipants;

        }

        public void CreateParticipants(Student student, Activity activity)
        {
            studentDao.AddParticipant(student, activity);
        }

        public void DeleteParticipant(Student student, Activity activity)
        {
            studentDao.DeleteParticipant(student, activity);
        }
    }
}