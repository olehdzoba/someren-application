using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class StudentsControl : UserControl
    {
        public StudentsControl()
        {
            InitializeComponent();
        }
        
        public void DisplayStudents()
        {
            List<Student> students = GetStudents();
            if (students != null) RenderStudentsList(students);
        }
 
        private List<Student> GetStudents()
        {
            try
            {
                StudentService studentService = new StudentService();
                List<Student> students = studentService.GetStudents();
                return students;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the students: " + e.Message);
                return null;
            }
        }
        
        private void RenderStudentsList(List<Student> students)
        { 
            listViewStudents.Items.Clear();

            foreach (Student student in students)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    student.StudentNumber.ToString(),
                    student.FirstName,
                    student.LastName,
                    student.TelephoneNumber,
                    student.Class
                });

                li.Tag = student;
                listViewStudents.Items.Add(li);
            }
        }
    }
}
