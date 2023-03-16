using System;

namespace SomerenModel
{
    public class Student
    {
        public int StudentNumber { get; set; } // StudentNumber, e.g. 474791
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string TelephoneNumber { get; set; }

        public string FullName 
        { 
            get {
                return $"{FirstName} {LastName}";
            }
        }

        public string Class { get; set; }
    }
}