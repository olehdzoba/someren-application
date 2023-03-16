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
            allPanels.Add(pnlRooms);
            allPanels.Add(pnlActivities);
            allPanels.Add(pnlLecturers);
        }

        private void SwitchToPanel(Panel desiredPanel)
        {
            foreach (Panel panel in allPanels)
            {
                if (panel != desiredPanel)
                {
                    panel.Hide();
                }
                else
                {
                    panel.Show();
                }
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
                List<Student> students = GetStudents();
                DisplayStudents(students);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the students: " + e.Message);
            }
        }
        private void ShowRoomsPanel()
        {
            SwitchToPanel(pnlRooms);

            try
            {
                List<Room> rooms = GetRooms();
                DisplayRooms(rooms);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the rooms: " + e.Message);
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
                MessageBox.Show("Something went wrong while loading the activities: " + e.Message);
            }
        }
        private void ShowLecturersPanel()
        {
            SwitchToPanel(pnlLecturers);

            try
            {

                List<Lecturer> lecturers = GetLecturers();
                DisplayLecturers(lecturers);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the lecturers: " + e.Message);
            }
        }

        private List<Student> GetStudents()
        {
            StudentService studentService = new StudentService();
            List<Student> students = studentService.GetStudents();
            return students;
        }
        private List<Room> GetRooms()
        {
            RoomService roomService = new RoomService();
            List<Room> rooms = roomService.GetAllRooms();
            return rooms;
        }

        private List<Activity> GetActivities()
        {
            ActivityService activityService = new ActivityService();
            List<Activity> activities = activityService.GetActivities();
            return activities;
        }

        private List<Lecturer> GetLecturers()
        {
            LecturerService lecturerService = new LecturerService();
            List<Lecturer> lecturers = lecturerService.GetLecturers();
            return lecturers;
        }

        private void DisplayStudents(List<Student> students)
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
        private void DisplayRooms(List<Room> rooms) 
        {
            listViewRooms.Clear();

            listViewRooms.View = View.Details;
            listViewRooms.Columns.Add("Room ID", 100);
            listViewRooms.Columns.Add("Room Number", 100);
            listViewRooms.Columns.Add("Floor", 100);
            listViewRooms.Columns.Add("Building", 200);
            listViewRooms.Columns.Add("Capacity", 100);

            foreach (var room in rooms)
            {

                ListViewItem li = new ListViewItem(room.Id.ToString());
                li.SubItems.Add(room.Number.ToString());
                li.SubItems.Add(room.Floor.ToString());
                li.SubItems.Add(room.Building.ToString());
                li.SubItems.Add(room.Capacity.ToString());

                li.Tag = room;  
                listViewRooms.Items.Add(li);
            }
        }

        private void DisplayActivities(List<Activity> activities)
        {

            listViewActivities.Clear();

            listViewActivities.View = View.Details;
            listViewActivities.Columns.Add("Activity ID", 150);
            listViewActivities.Columns.Add("Title", 200);
            listViewActivities.Columns.Add("Start Time", 200);

            foreach (Activity activity in activities)
            {
                ListViewItem li = new ListViewItem(activity.ActivityID.ToString());


                li.SubItems.Add(activity.Title);
                li.SubItems.Add(activity.StartTime.ToString());

                li.Tag = activity;
                listViewActivities.Items.Add(li);
            }
        }

        private void DisplayLecturers(List<Lecturer> lecturers)
        {

            listViewLecturers.Clear();

            listViewLecturers.View = View.Details;
            listViewLecturers.Columns.Add("Lecturer Number", 150);
            listViewLecturers.Columns.Add("First Name", 150);
            listViewLecturers.Columns.Add("Last Name", 150);
            listViewLecturers.Columns.Add("Telephone Number", 200);
            listViewLecturers.Columns.Add("Birth Date", 200);

            foreach (Lecturer lecturer in lecturers)
            {
                ListViewItem li = new ListViewItem(lecturer.LecturerNumber.ToString());


                li.SubItems.Add(lecturer.FirstName);
                li.SubItems.Add(lecturer.LastName);
                li.SubItems.Add(lecturer.TelephoneNumber);
                li.SubItems.Add(lecturer.BirthDate.ToString());
                li.Tag = lecturer;
                listViewLecturers.Items.Add(li);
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

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowRoomsPanel();
        }

        private void activitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowActivitiesPanel();
        }

        private void lecturersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLecturersPanel();
        }

    }
}