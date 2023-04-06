using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;
using System;

namespace SomerenDAL
{
    public class RoomDao : BaseDao
    {
        public List<Room> GetAll()
        {
            string query = "SELECT RoomId, RoomNumber, Floor, Building, Capacity FROM Rooms";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }

        private List<Room> ReadTables(DataTable dataTable)
        {
            List<Room> rooms = new List<Room>();

            foreach (DataRow dr in dataTable.Rows)
            {
                Room room = new Room()
                {
                    RoomId = (int)dr["RoomId"],
                    RoomNumber = (int)dr["RoomNumber"],
                    Capacity = (int)dr["Capacity"],
                    Floor = (int)dr["Floor"],
                    Building = (string)dr["Building"]
                };

                rooms.Add(room);
            }

            return rooms;
        }
    }
}