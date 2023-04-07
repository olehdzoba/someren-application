using SomerenService;
using SomerenModel;
using System.Windows.Forms;
using System.Collections.Generic;
using System;
using System.Threading;
using System.Globalization;

namespace SomerenUI
{
    public partial class SomerenUI : Form
    {
        private Dictionary<string, UserControl> allControls = new Dictionary<string, UserControl>();

        public SomerenUI()
        {
            CultureInfo culture = new CultureInfo("nl-NL");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();
            InitializeControls();
            ShowDashboardControl();
        }

        private void InitializeControls()
        {
            allControls["dashboard"] = new DashboardControl();
            allControls["students"] = new StudentsControl();
            allControls["lecturers"] = new LecturersControl();
            allControls["supervisors"] = new SupervisorsControl();
            allControls["participants"] = new ParticipantsControl();
            allControls["activities"] = new ActivitiesControl();
            allControls["rooms"] = new RoomsControl();
            allControls["drinks"] = new DrinksControl();
            allControls["revenue"] = new RevenueControl();
            allControls["VAT"] = new VATControl();
            allControls["timetable"] = new TimetableControl();
            allControls["cashregister"] = new CashRegisterControl();

            foreach (UserControl control in allControls.Values)
            {
                Controls.Add(control);
                control.Dock = DockStyle.Fill;
            }
        }

        private void ShowControl(UserControl control)
        {
            control.Show();
            control.BringToFront();

            // to render ui smoothly we need to refresh the form
            // before fetching any data from the database 
            Refresh();
        }

        private void ShowDashboardControl()
        {
            ShowControl(allControls["dashboard"]);
        }

        private void ShowStudentsControl()
        {
            ShowControl(allControls["students"]);
            StudentsControl studentsControl = (StudentsControl)allControls["students"];
            studentsControl.DisplayStudents();
        }

        private void ShowParticipantsControl()
        {
            ShowControl(allControls["participants"]);
            ParticipantsControl participantsControl = (ParticipantsControl)allControls["participants"];
            //participantsControl.DisplayStudents();
        }

        private void ShowCashRegisterControl()
        {
            ShowControl(allControls["cashregister"]);
            CashRegisterControl cashregisterControl = (CashRegisterControl)allControls["cashregister"];
            cashregisterControl.DisplayCashRegister();

        }

        private void ShowLecturersControl()
        {
            ShowControl(allControls["lecturers"]);
            LecturersControl lecturersControl = (LecturersControl)allControls["lecturers"];
            lecturersControl.DisplayLecturers();
        }

        private void ShowSupervisorsControl()
        {
            ShowControl(allControls["supervisors"]);
            SupervisorsControl supervisorsControl = (SupervisorsControl)allControls["supervisors"];
            //supervisorsControl.DisplayLecturers();
        }

        private void ShowActivitiesControl()
        {
            ShowControl(allControls["activities"]);
            ActivitiesControl activitiesControl = (ActivitiesControl)allControls["activities"];
            activitiesControl.DisplayActivities();
        }

        private void ShowRoomsControl()
        {
            ShowControl(allControls["rooms"]);
            RoomsControl roomsControl = (RoomsControl)allControls["rooms"];
            roomsControl.DisplayRooms();
        }

        private void ShowDrinksControl()
        {
            ShowControl(allControls["drinks"]);
            DrinksControl drinksControl = (DrinksControl)allControls["drinks"];
            drinksControl.DisplayDrinks();
        }

        private void ShowRevenueControl()
        {
            ShowControl(allControls["revenue"]);
        }

        private void ShowActivitiesTimetable()
        {
            ShowControl(allControls["timetable"]);
            TimetableControl timetableControl = (TimetableControl)allControls["timetable"];
            timetableControl.DisplayTimetable();
        }

        private void ShowVATControl()
        {
            ShowControl(allControls["VAT"]);
            VATControl vatControl = (VATControl)allControls["VAT"];
        }


        private void dashboardToolStripMenuItem1_Click(object sender, System.EventArgs e)
        {
            ShowDashboardControl();
        }

        private void exitToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }

        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowStudentsControl();
        }

        private void lecturersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLecturersControl();
        }

        private void activitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowActivitiesControl();
        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowRoomsControl();
        }

        private void drinkSuppliesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowDrinksControl();
        }

        private void revenueToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowRevenueControl();
        }

        private void vatCalculationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowVATControl();
        }


        private void timetableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowActivitiesTimetable();
        }

        private void cashRegisterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowCashRegisterControl();
        }

        private void supervisorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowSupervisorsControl();
        }

       

        private void participantActivityToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ShowParticipantsControl();
        }
    }
}