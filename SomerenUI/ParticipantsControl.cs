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

            studentsList.Items.Clear();

            foreach (Student student in students)
            {
                ListViewItem li = new ListViewItem(new string[]
                {
                    student.StudentNumber.ToString(),
                    student.FirstName,
                    student.LastName,
                    student.TelephoneNumber,
                    student.Class,
                });

                li.Tag = student;
                studentsList.Items.Add(li);
            }
        }

        private void DisplayLists()
        {
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;
            StudentService studentService = new StudentService();

            listViewParticipants.Items.Clear();
            listViewNotParticipant.Items.Clear();

            List<Student> participants = GetParticipants(selectedActivity);
            List<Student> nonParticipants = studentService.GetNonParticipants(selectedActivity);

            RenderStudentsList(participants, true);
            RenderStudentsList(nonParticipants, false);
        }



        private void ActivityBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            DisplayLists();
        }

        private void AddButton_Participants_Click_1(object sender, EventArgs e)
        {
            StudentService studentService = new StudentService();
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;

            if (selectedActivity == null)
            {
                MessageBox.Show("Please select an activity from the list");
                return;
            }
            
            Student student = (Student)listViewNotParticipant.SelectedItems[0].Tag;

            studentService.CreateParticipants(student, selectedActivity);

            DisplayLists();
            AddButton_Participants.Enabled = false;
        }

        private void RemoveButton_Participant_Click_1(object sender, EventArgs e)
        {
            StudentService studentService = new StudentService();
            Activity selectedActivity = (Activity)ActivityBox.SelectedItem;

            if (selectedActivity == null)
            {
                MessageBox.Show("Please select an activity from the list");
                return;
            }

            DialogResult supervisorResult = MessageBox.Show("Are you sure you want to \n delete this participant?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (supervisorResult == DialogResult.Yes)
            {
                Student student = (Student)listViewParticipants.SelectedItems[0].Tag;
                studentService.DeleteParticipant(student, selectedActivity);
                DisplayLists();
                RemoveButton_Participant.Enabled = false;
            }
        }

        private void listViewParticipants_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.IsSelected)
            {
                RemoveButton_Participant.Enabled = true;
            }
            else
            {
                RemoveButton_Participant.Enabled = false;
            }
        }

        private void listViewNotParticipant_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.IsSelected)
            {
                AddButton_Participants.Enabled = true;
            }
            else
            {
                AddButton_Participants.Enabled = false;
            }
        }

        private void listViewParticipants_Leave(object sender, EventArgs e)
        {
            if (ActiveControl != RemoveButton_Participant && listViewParticipants.SelectedItems.Count > 0)
            {
                listViewParticipants.SelectedItems[0].Selected = false;
            }
        }

        private void listViewNotParticipant_Leave(object sender, EventArgs e)
        {
            if (ActiveControl != AddButton_Participants && listViewNotParticipant.SelectedItems.Count > 0)
            {
                listViewNotParticipant.SelectedItems[0].Selected = false;
            }
        }
    }
}

