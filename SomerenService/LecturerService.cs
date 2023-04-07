using SomerenDAL;
using SomerenModel;
using System.Collections.Generic;
using System.Linq;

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

        public bool IsSupervisor(Lecturer lecturer)
        {
            return lecturerDao.IsSupervisor(lecturer);
        }

        public List<Lecturer> GetNonSupervisors(Activity activity)
        {
            List<Lecturer> allLecturers = lecturerDao.GetAll();
            List<Lecturer> supervisors = lecturerDao.GetSupervisors(activity);

            List<Lecturer> nonSupervisors = allLecturers.Where(lecturer => !supervisors.Any(supervisor => supervisor.LecturerNumber == lecturer.LecturerNumber)).ToList();
            return nonSupervisors;
        }

        public void CreateSupervisor(Lecturer lecturer, Activity activity)
        {
            lecturerDao.CreateSupervisor(lecturer, activity);
        }

        public void DeleteSupervisor(Lecturer lecturer, Activity activity)
        {
            lecturerDao.DeleteSupervisor(lecturer, activity);
        }
    }
}