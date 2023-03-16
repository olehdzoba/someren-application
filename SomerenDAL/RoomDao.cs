using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;
using System;

namespace SomerenDAL
{
    public class RoomDao : BaseDao
    {
        public List<Room> GetAllRoom()
        {
            string query = "SELECT RoomID, RoomNumber, Floor, Building, Capacity FROM Rooms";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadTables(ExecuteSelectQuery(query, sqlParameters));
        }

        private List<Room> ReadTables(DataTable dataTable)
        {
            List<Room> rooms = new List<Room>();

            foreach (DataRow dr in dataTable.Rows)
            {
                Room room = new Room()
                {
                    Id = (int)dr["RoomID"],
                    Number = (int)dr["RoomNumber"],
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