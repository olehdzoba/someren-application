using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class LecturersControl : UserControl
    {
        public LecturersControl()
        {
            InitializeComponent();
        }

        public void DisplayLecturers()
        {
            try
            {
                List<Lecturer> lecturers = GetLecturers();
                RenderLecturersList(lecturers);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the lecturers: " + e.Message);
            }
        }

        private List<Lecturer> GetLecturers()
        {
            LecturerService lecturerService = new LecturerService();
            List<Lecturer> lecturers = lecturerService.GetLecturers();
            return lecturers;
        }

        private void RenderLecturersList(List<Lecturer> lecturers)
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
    }
}
