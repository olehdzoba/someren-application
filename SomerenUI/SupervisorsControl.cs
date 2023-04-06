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

            lecturersList.Items.Clear();

            foreach (Lecturer lecturer in lecturers)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    lecturer.LecturerNumber.ToString(),
                    lecturer.FirstName,
                    lecturer.LastName,
                    lecturer.TelephoneNumber,
                    lecturer.BirthDate.ToString("dd-MM-yyyy HH:mm"),
                });
                li.Tag = lecturer;
                lecturersList.Items.Add(li);
            }
        }

        void DisplayLists()
        {
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            LecturerService lecturerService = new LecturerService();
            listViewSupervisors.Items.Clear();
            listViewNotSupervisor.Items.Clear();

            List<Lecturer> supervisors = GetSupervisors(selectedActivity);

            List<Lecturer> nonSupervisors = lecturerService.GetNonSupervisors(selectedActivity);

            RenderLecturersList(supervisors, true);
            RenderLecturersList(nonSupervisors, false);
        }

        private void AddButton_Supervisors_Click(object sender, EventArgs e)
        {
            LecturerDao lecturerDao = new LecturerDao();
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


            LecturerService lecturerService = new LecturerService();
            lecturerDao.AddSupervisor(lecturer, selectedActivity);

            List<Lecturer> supervisors = GetSupervisors(selectedActivity);
            List<Lecturer> nonSupervisors = lecturerService.GetNonSupervisors(selectedActivity);

            listViewSupervisors.Items.Clear();
            listViewNotSupervisor.Items.Clear();

            RenderLecturersList(supervisors, true);
            RenderLecturersList(nonSupervisors, false);

        }

        private void RemoveButton_Supervisor_Click(object sender, EventArgs e)
        {

            LecturerDao lecturerDao = new LecturerDao();
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            if (selectedActivity == null)
            {
                MessageBox.Show("Please select an activity from the list");
                return;
            }
            if (listViewSupervisors.SelectedItems.Count == 0)
            {
               
                MessageBox.Show("Please select a supervisor from the list on the left");
                return;
            }

            Lecturer lecturer = (Lecturer)listViewSupervisors.SelectedItems[0].Tag;

            LecturerService lecturerService = new LecturerService();
            List<Lecturer> supervisors = GetSupervisors(selectedActivity);
            List<Lecturer> nonSupervisors = lecturerService.GetNonSupervisors(selectedActivity);

            DialogResult supervisorResult = MessageBox.Show("Are you sure you want to \n delete this supervisor?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (supervisorResult == DialogResult.Yes)
            {

                lecturer = (Lecturer)listViewSupervisors.SelectedItems[0].Tag;


                lecturerService = new LecturerService();
                lecturerDao.DeleteSupervisor(lecturer, selectedActivity);

                supervisors = GetSupervisors(selectedActivity);
                nonSupervisors = lecturerService.GetNonSupervisors(selectedActivity);

                listViewSupervisors.Items.Clear();
                listViewNotSupervisor.Items.Clear();

                RenderLecturersList(supervisors, true);
                RenderLecturersList(nonSupervisors, false);
            }
            else
            {
                MessageBox.Show("You have cancelled the deleting!");
            }

        }

        private void ActivityBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            DisplayLists();
        }
    }
}
