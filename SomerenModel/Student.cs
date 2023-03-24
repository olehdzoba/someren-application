using System;

namespace SomerenModel
{
    public class Student
    {
        public int StudentNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string TelephoneNumber { get; set; }
        public string Class { get; set; }

        public string FullName 
        { 
            get {
                return $"{FirstName} {LastName}";
            }
        }
    }
}