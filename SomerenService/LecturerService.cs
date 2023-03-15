using SomerenDAL;
using SomerenModel;
using System.Collections.Generic;

namespace SomerenService
{
    public class LecturerService
    {
        private LecturerDAO lecturerdb;

        public LecturerService()
        {
            lecturerdb = new LecturerDAO();
        }

        public List<Lecturer> GetLecturers()
        {
            List<Lecturer> lecturers = lecturerdb.GetAllLecturers();
            return lecturers;
        }
    }
}