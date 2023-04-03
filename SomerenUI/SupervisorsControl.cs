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
    public partial class SupervisorsControl : UserControl
    {
        public SupervisorsControl()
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

        private List<Lecturer> GetLecturers()
        {
            try
            {
                LecturerService lecturerService = new LecturerService();
                List<Lecturer> lecturers = lecturerService.GetLecturers();
                return lecturers;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the lecturers: " + e.Message);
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
            } catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the activities: " + e.Message);
                return null;
            }
        }

        private List<Lecturer> GetSupervisors(Activity activity)
        {
            try
            {
                LecturerService lecturerService = new LecturerService();
                List<Lecturer> supervisors = lecturerService.GetSupervisors(activity);
                return supervisors;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading supervisors: " + e.Message);
                return null;
            }
        }

        private void RenderLecturersList(List<Lecturer> lecturers, bool areSupervisors)
        {
            ListView lecturersList = areSupervisors ? listViewSupervisors : listViewNotSupervisor;

            lecturersList.Clear();

            lecturersList.View = View.Details;
            lecturersList.Columns.Add("Lecturer Number", 150);
            lecturersList.Columns.Add("First Name", 150);
            lecturersList.Columns.Add("Last Name", 150);
            lecturersList.Columns.Add("Telephone Number", 200);
            lecturersList.Columns.Add("Birth Date", 200);

            foreach (Lecturer lecturer in lecturers)
            {
                ListViewItem li = new ListViewItem(lecturer.LecturerNumber.ToString());

                li.SubItems.Add(lecturer.FirstName);
                li.SubItems.Add(lecturer.LastName);
                li.SubItems.Add(lecturer.TelephoneNumber);
                li.SubItems.Add(lecturer.BirthDate.ToString());
                li.Tag = lecturer;
                lecturersList.Items.Add(li);
            }
        }

        private void ActivityBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            
            listViewSupervisors.Items.Clear();
            listViewNotSupervisor.Items.Clear();

            List<Lecturer> allLecturers = GetLecturers();

            List<Lecturer> supervisors = GetSupervisors(selectedActivity);
            
            // extract this logic into its own function in dao/service
            List<Lecturer> nonSupervisors = allLecturers.Where(lecturer => !supervisors.Any(supervisor => supervisor.LecturerNumber == lecturer.LecturerNumber)).ToList();

            RenderLecturersList(supervisors, true);
            RenderLecturersList(nonSupervisors, false);
        }

        private void AddButton_Supervisors_Click(object sender, EventArgs e)
        {
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            if (selectedActivity == null)
            {
                MessageBox.Show("Please select an activity from the list");
                return;
            }

            if (listViewNotSupervisor.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a lecturer from the list on the right");
                return;
            }

            Lecturer lecturer = (Lecturer)listViewNotSupervisor.SelectedItems[0].Tag;

            // implement in appropriate daos and services the following logic:
            // this function should create a new record in LecturerActivity table with id of activity and id of supervisor

            // MakeLecturerSupervisor(lecturer, selectedActivity)

            // display (refresh) both lists
        }

        private void RemoveButton_Supervisor_Click(object sender, EventArgs e)
        {
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            if (selectedActivity == null)
            {
                MessageBox.Show("Please select an activity from the list");
                return;
            }

            if (listViewSupervisors.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a lecturer from the list on the left");
                return;
            }

            Lecturer lecturer = (Lecturer)listViewSupervisors.SelectedItems[0].Tag;

            // implement in appropriate daos and services the following logic:
            // this function should search for a record with id of activity and id of supervisor in the LecturerActivity table and delete this record

            // RemoveSupervisor(lecturer, selectedActivity)

            // display (refresh) both lists
        }
    }
}
