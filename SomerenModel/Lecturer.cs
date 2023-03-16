using System;

namespace SomerenModel
{
    public class Lecturer
    {
        public int LecturerNumber { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }
        public string TelephoneNumber { get; set; }

        public DateTime BirthDate { get; set; }

        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }
    }
}