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
            try
            {
                List<Room> rooms = GetRooms();
                RenderRoomsList(rooms);
            }
            catch (Exception e)
            {
                MessageBox.Show("Something went wrong while loading the rooms: " + e.Message);
            }
        }

        private List<Room> GetRooms()
        {
            RoomService roomService = new RoomService();
            List<Room> rooms = roomService.GetAllRooms();
            return rooms;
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

                ListViewItem li = new ListViewItem(room.Id.ToString());
                li.SubItems.Add(room.Number.ToString());
                li.SubItems.Add(room.Floor.ToString());
                li.SubItems.Add(room.Building.ToString());
                li.SubItems.Add(room.Capacity.ToString());

                li.Tag = room;
                listViewRooms.Items.Add(li);
            }
        }
    }
}
