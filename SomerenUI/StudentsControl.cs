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
            listViewStudents.Clear();

            listViewStudents.View = View.Details;
            listViewStudents.Columns.Add("Student Number", 150);
            listViewStudents.Columns.Add("First Name", 200);
            listViewStudents.Columns.Add("Last Name", 200);

            foreach (Student student in students)
            {

                ListViewItem li = new ListViewItem(student.StudentNumber.ToString());
                li.SubItems.Add(student.FirstName);
                li.SubItems.Add(student.LastName);

                li.Tag = student;
                listViewStudents.Items.Add(li);
            }
        }

        private void pnlStudents_Paint(object sender, PaintEventArgs e)
        {

        }

        private void StudentsControl_Load(object sender, EventArgs e)
        {

        }
    }
}
