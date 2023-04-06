using SomerenDAL;
using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class ParticipantsControl : UserControl
    {
        public ParticipantsControl()
        {
            InitializeComponent();
            FillActivityOptions();
        }

        private void FillActivityOptions()
        {
            ActivityBox.Items.Clear();
           

            List<Activity> activities = GetActivities();
         

            foreach (Activity activity in activities)
            {
                ActivityBox.Items.Add(activity);
            }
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

        private List<Activity> GetActivities()
        {
            try
            {
                ActivityService activityService = new ActivityService();
                List<Activity> activities = activityService.GetActivities();
                return activities;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the activities: " + e.Message);
                return null;
            }
        }

        private List<Student> GetParticipants(Activity activity)
        {
            try
            {
                StudentService studentService = new StudentService();
                List<Student> participants = studentService.GetParticipants(activity);
                return participants;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading participants: " + e.Message);
                return null;
            }
        }

        private void RenderStudentsList(List<Student> students, bool areParticipants)
        {
            ListView studentsList = areParticipants ? listViewParticipants : listViewNotParticipant;

            studentsList.Clear();

            studentsList.View = View.Details;
            studentsList.Columns.Add("Student Number", 100);
            studentsList.Columns.Add("First Name", 100);
            studentsList.Columns.Add("Last Name", 100);
            studentsList.Columns.Add("Telephone Number", 150);
            studentsList.Columns.Add("Class", 150);

            foreach (Student student in students)
            {
                ListViewItem li = new ListViewItem(student.StudentNumber.ToString());

                li.SubItems.Add(student.FirstName);
                li.SubItems.Add(student.LastName);
                li.SubItems.Add(student.TelephoneNumber);
                li.SubItems.Add(student.Class.ToString());
                li.Tag = student;
                studentsList.Items.Add(li);
            }
        }

   

  
        private void ActivityBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            
            Activity selectedActivity = new Activity();
            selectedActivity = (Activity)ActivityBox.SelectedItem;
            //MessageBox.Show(selectedActivity.Title);
            StudentService studentService = new StudentService();
            listViewParticipants.Items.Clear();
            listViewNotParticipant.Items.Clear();



            List<Student> participants = GetParticipants(selectedActivity);


            List<Student> nonParticipants = studentService.GetNonParticipants(selectedActivity);

            RenderStudentsList(participants, true);
            RenderStudentsList(nonParticipants, false);

        }

        private void AddButton_Participants_Click_1(object sender, EventArgs e)
        {
            StudentDao studentDao = new StudentDao();
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            if (selectedActivity == null)
            {
                MessageBox.Show("Please select an activity from the list");
                return;
            }

            if (listViewNotParticipant.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a student from the list on the right");
                return;
            }

            Student student = (Student)listViewNotParticipant.SelectedItems[0].Tag;


            StudentService studentService = new StudentService();
            studentDao.AddParticipant(student, selectedActivity);

            List<Student> participants = GetParticipants(selectedActivity);
            List<Student> nonParticipants = studentService.GetNonParticipants(selectedActivity);

            listViewParticipants.Items.Clear();
            listViewNotParticipant.Items.Clear();

            RenderStudentsList(participants, true);
            RenderStudentsList(nonParticipants, false);

        }

        private void RemoveButton_Participant_Click_1(object sender, EventArgs e)
        {
            StudentDao studentDao = new StudentDao();
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            Student student = (Student)listViewParticipants.SelectedItems[0].Tag;

            StudentService studentService = new StudentService();
            List<Student> participants = GetParticipants(selectedActivity);
            List<Student> nonParticipants = studentService.GetNonParticipants(selectedActivity);


            if (selectedActivity == null)
            {
                MessageBox.Show("Please select an activity from the list");
                return;
            }

            if (listViewParticipants.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a student from the list on the left");
                return;
            }

            DialogResult participantResult = MessageBox.Show("Are you sure you want to delete this participant?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (participantResult == DialogResult.Yes)
            {
                student = (Student)listViewParticipants.SelectedItems[0].Tag;


                studentService = new StudentService();
                studentDao.DeleteParticipant(student, selectedActivity);

                participants = GetParticipants(selectedActivity);
                nonParticipants = studentService.GetNonParticipants(selectedActivity);

                listViewParticipants.Items.Clear();
                listViewNotParticipant.Items.Clear();

                RenderStudentsList(participants, true);
                RenderStudentsList(nonParticipants, false);
            }
            else
            {
                MessageBox.Show("You chose no!");
            }

        }
    }
}
