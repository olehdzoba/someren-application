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
            List<Lecturer> lecturers = GetLecturers();
            if (lecturers != null) RenderLecturersList(lecturers);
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

        private bool? CheckSupervision(Lecturer lecturer)
        {
            try
            {
                LecturerService lecturerService = new LecturerService();
                return lecturerService.IsSupervisor(lecturer);
            }
            catch
            {
                return null;
            }
        }

        private void RenderLecturersList(List<Lecturer> lecturers)
        {
            listViewLecturers.Items.Clear();
            
            foreach (Lecturer lecturer in lecturers)
            {
                bool? isSupervisor = CheckSupervision(lecturer);
                string supervisor;

                if (isSupervisor == null) supervisor = "Unknown";
                else supervisor = (bool)isSupervisor ? "Yes" : "No";


                ListViewItem li = new ListViewItem(new string[]
                {
                    lecturer.LecturerNumber.ToString(),
                    lecturer.FirstName,
                    lecturer.LastName,
                    lecturer.TelephoneNumber,
                    lecturer.BirthDate.ToString("dd-MM-yyyy"),
                    supervisor
                });

                li.Tag = lecturer;
                listViewLecturers.Items.Add(li);
            }
        }
    }
}
