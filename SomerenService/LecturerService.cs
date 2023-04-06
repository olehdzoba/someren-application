using SomerenDAL;
using SomerenModel;
using System.Collections.Generic;

namespace SomerenService
{
    public class LecturerService
    {
        private LecturerDao lecturerDao;

        public LecturerService()
        {
            lecturerDao = new LecturerDao();
        }

        public List<Lecturer> GetLecturers()
        {
            List<Lecturer> lecturers = lecturerDao.GetAll();
            return lecturers;
        }

        public List<Lecturer> GetSupervisors(Activity activity)
        {
            List<Lecturer> lecturers = lecturerDao.GetSupervisors(activity);
            return lecturers;
        }

        public List<Lecturer> GetNonSupervisors(Activity activity)
        {
            List<Lecturer> nonSupervisors = lecturerDao.GetNonSupervisors(activity);
            return nonSupervisors;
            
        }

        public void CreateSupervisor(Lecturer lecturer, Activity activity)
        {
            lecturerDao.AddSupervisor(lecturer, activity);
        }

        public void DeleteSupervisor(Lecturer lecturer, Activity activity)
        {
            lecturerDao.DeleteSupervisor(lecturer, activity);
        }
    }
}