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
            List<Student> nonParticipants = studentDao.ParticipantCheck(activity);
            return nonParticipants;
            
        }

        public void CreateParticipants(int studentNumber, int activityID)
        {

             Student participant = new Student();
             participant.StudentNumber = studentNumber;

        }
    }
}