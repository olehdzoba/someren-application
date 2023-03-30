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
            listViewRooms.Clear();

            listViewRooms.View = View.Details;
            listViewRooms.Columns.Add("Room ID", 100);
            listViewRooms.Columns.Add("Room Number", 100);
            listViewRooms.Columns.Add("Floor", 100);
            listViewRooms.Columns.Add("Building", 200);
            listViewRooms.Columns.Add("Capacity", 100);

            foreach (var room in rooms)
            {

                ListViewItem li = new ListViewItem(room.RoomID.ToString());
                li.SubItems.Add(room.RoomNumber.ToString());
                li.SubItems.Add(room.Floor.ToString());
                li.SubItems.Add(room.Building.ToString());
                li.SubItems.Add(room.Capacity.ToString());

                li.Tag = room;
                listViewRooms.Items.Add(li);
            }
        }
    }
}
