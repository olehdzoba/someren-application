using SomerenDAL;
using SomerenModel;
using System.Collections.Generic;
using System.Linq;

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
            List<Student> allStudents = studentDao.GetAll();
            List<Student> participants = studentDao.GetParticipants(activity);

            List<Student> nonParticipants = allStudents.Where(student => !participants.Any(participant => participant.StudentNumber == student.StudentNumber)).ToList();
            return nonParticipants;
        }

        public void CreateParticipants(Student student, Activity activity)
        {
            studentDao.CreateParticipant(student, activity);
        }

        public void DeleteParticipant(Student student, Activity activity)
        {
            studentDao.DeleteParticipant(student, activity);
        }
    }
}