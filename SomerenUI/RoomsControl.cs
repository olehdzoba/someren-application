using SomerenModel;
using SomerenService;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SomerenUI
{
    public partial class RoomsControl : UserControl
    {
        public RoomsControl()
        {
            InitializeComponent();
        }

        public void DisplayRooms()
        {
            List<Room> rooms = GetRooms();
            if (rooms != null) RenderRoomsList(rooms);
        }

        private List<Room> GetRooms()
        {
            try
            {
                RoomService roomService = new RoomService();
                List<Room> rooms = roomService.GetRooms();
                return rooms;
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the rooms: " + e.Message);
                return null;
            }
        }

        private void RenderRoomsList(List<Room> rooms)
        {
            listViewRooms.Items.Clear();

            foreach (var room in rooms)
            {

                ListViewItem li = new ListViewItem(new string[]
                {
                    room.RoomId.ToString(),
                    room.RoomNumber.ToString(),
                    room.Floor.ToString(),
                    room.Building.ToString(),
                    room.Capacity.ToString(),
                    // we can infer the type since by condition every teacher lives in self-contained room 
                    room.Capacity == 1 ? "Lecturer" : "Student"
                });

                li.Tag = room;
                listViewRooms.Items.Add(li);
            }
        }
    }
}
