using SomerenService;
using SomerenModel;
using System.Windows.Forms;
using System.Collections.Generic;
using System;

namespace SomerenUI
{
    public partial class SomerenUI : Form
    {
        private List<Panel> allPanels = new List<Panel>();

        public SomerenUI()
        {
            InitializeComponent();
            allPanels.Add(pnlDashboard);
            allPanels.Add(pnlStudents);
            allPanels.Add(pnlActivities);
        }

        private void SwitchToPanel(Panel desiredPanel)
        {
            foreach (Panel panel in allPanels)
            {
                // hide all other panels and show the desired one
                if (panel != desiredPanel)
                    panel.Hide();
                else
                    panel.Show();
            }

            // to render ui smoothly we need to refresh the form
            // before fetching any data from the database 
            Refresh();
        }

        private void ShowDashboardPanel()
        {
            SwitchToPanel(pnlDashboard);
        }

        private void ShowStudentsPanel()
        {
            SwitchToPanel(pnlStudents);

            try
            {
                // get and display all students
                List<Student> students = GetStudents();
                DisplayStudents(students);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the students: " + e.Message);
            }
        }
        private void ShowActivitiesPanel()
        {
            SwitchToPanel(pnlActivities);

            try
            {

                List<Activity> activities = GetActivities();
                DisplayActivities(activities);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the students: " + e.Message);
            }
        }

        private List<Student> GetStudents()
        {
            StudentService studentService = new StudentService();
            List<Student> students = studentService.GetStudents();
            return students;
        }

<<<<<<< HEAD
        private List<Room> GetRooms()
        {
            var roomservice = new RoomServices();
            List<Room> room = roomservice.GetAllRooms();
            return room;
=======
        private List<Activity> GetActivities()
        {
            ActivityService activityService = new ActivityService();
            List<Activity> activities = activityService.GetActivities();
            return activities;
>>>>>>> 272a6cf2ec1ce8ac499fb1528a4120534f0e455f
        }

        private void DisplayStudents(List<Student> students)
        {
            // clear the listview before filling it
            listViewStudents.Clear();

            listViewStudents.View = View.Details;
            listViewStudents.Columns.Add("Student number", 150);
            listViewStudents.Columns.Add("First name", 200);
            listViewStudents.Columns.Add("Last name", 200);

            foreach (Student student in students)
            {
                
                ListViewItem li = new ListViewItem(student.StudentNumber.ToString());
                li.SubItems.Add(student.FirstName);
                li.SubItems.Add(student.LastName);

                li.Tag = student;   // link student object to listview item
                listViewStudents.Items.Add(li);
            }
        }
        private void DisplayRooms(List<Room> rooms)
        {
            // clear the listview before filling it
            listViewStudents.Clear();

            foreach (Room room in rooms)
            {
               // ListViewItem li = new ListViewItem(student.FullName);
                //li.Tag = student;   // link student object to listview item
                //listViewStudents.Items.Add(li);
            }
        }

        private void DisplayActivities(List<Activity> activities)
        {

            listViewActivities.Clear();

            foreach (Activity activity in activities)
            {
                ListViewItem li = new ListViewItem(activity.Title);
                li.Tag = activity;
                listViewActivities.Items.Add(li);
            }
        }

        private void dashboardToolStripMenuItem1_Click(object sender, System.EventArgs e)
        {
            ShowDashboardPanel();
        }

        private void exitToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }

        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowStudentsPanel();
        }

        private void activitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowActivitiesPanel();
        }
    }
}