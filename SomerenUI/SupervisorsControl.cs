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

        //public void DisplayLecturers()
        //{
        //    List<Lecturer> lecturers = GetLecturers();
            
        //    if (lecturers != null) RenderLecturersList(lecturers);

        //}

        //public void DisplaySupervisors(Activity activity)
        //{
        //    LecturerService lecturerService = new LecturerService();
        //    List<Lecturer> supervisors = lecturerService.GetSupervisors(activity);
        //    List<Lecturer> allLecturers = GetLecturers();
        //    if (supervisors != null) RenderSupervisorsList(supervisors);

        //    foreach(Lecturer supervisor in allLecturers)
        //    {
        //        allLecturers.Remove(supervisor);
        //        if (allLecturers != null) RenderLecturersList(allLecturers);
        //    }
            
        //}

        private void FillActivityOptions()
        {
            ActivityBox.Items.Clear();

            ActivityService activityService = new ActivityService();
            List<Activity> activities = activityService.GetActivities();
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

        private void RenderSupervisorsList(List<Lecturer> lecturers)
        {
            
            listViewSupervisors.Clear();

            listViewSupervisors.View = View.Details;
            listViewSupervisors.Columns.Add("Supervisor ID", 150);
            listViewSupervisors.Columns.Add("First Name", 150);
            listViewSupervisors.Columns.Add("Last Name", 150);
            listViewSupervisors.Columns.Add("Telephone Number", 200);
            listViewSupervisors.Columns.Add("Birth Date", 200);

            foreach (Lecturer lecturer in lecturers)
            {
                ListViewItem li = new ListViewItem(lecturer.LecturerNumber.ToString());


                li.SubItems.Add(lecturer.FirstName);
                li.SubItems.Add(lecturer.LastName);
                li.SubItems.Add(lecturer.TelephoneNumber);
                li.SubItems.Add(lecturer.BirthDate.ToString());
                li.Tag = lecturer;
                listViewSupervisors.Items.Add(li);
            }
        }

        private void RenderLecturersList(List<Lecturer> lecturers)
        {
            
            listViewNotSupervisor.Clear();

            listViewNotSupervisor.View = View.Details;
            listViewNotSupervisor.Columns.Add("Lecturer Number", 150);
            listViewNotSupervisor.Columns.Add("First Name", 150);
            listViewNotSupervisor.Columns.Add("Last Name", 150);
            listViewNotSupervisor.Columns.Add("Telephone Number", 200);
            listViewNotSupervisor.Columns.Add("Birth Date", 200);

            foreach (Lecturer lecturer in lecturers)
            {
                ListViewItem li = new ListViewItem(lecturer.LecturerNumber.ToString());

                li.SubItems.Add(lecturer.FirstName);
                li.SubItems.Add(lecturer.LastName);
                li.SubItems.Add(lecturer.TelephoneNumber);
                li.SubItems.Add(lecturer.BirthDate.ToString());
                li.Tag = lecturer;
                listViewSupervisors.Items.Add(li);
            }
        }

        private void ActivityBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Activity selectedActivity = ActivityBox.SelectedItem as Activity;
            listViewSupervisors.Items.Clear();
            LecturerService lecturerService = new LecturerService();
            List<Lecturer> supervisors = lecturerService.GetSupervisors(selectedActivity);
            List<Lecturer> allLecturers = GetLecturers();
            foreach(Lecturer lecturer in allLecturers)
            {
                if(!supervisors.Contains(lecturer))
                {
                    RenderLecturersList(allLecturers);
                }
                else
                {
                    allLecturers.Remove(lecturer);
                }
            }

            RenderSupervisorsList(supervisors);
        }
    }
}
