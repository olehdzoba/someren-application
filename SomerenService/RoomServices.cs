using SomerenDAL;
using SomerenModel;
using System.Collections.Generic;


namespace SomerenService
{
    public  class RoomServices
    {
        private RoomDao roomdb;
        public RoomServices()
        {
            roomdb = new RoomDao();
        }
        public List<Room> GetAllRooms()
        {
            List<Room> rooms = roomdb.GetAllRoom();
            return rooms;
        }
    }
}
