using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;
using System;

namespace SomerenDAL
{
    public class VoucherDao : BaseDao
    {
        public List<Voucher> GetAll()
        {
            string query = "SELECT VoucherID, Value,BuyerID FROM Vouchers";
            return ReadTables(ExecuteSelectQuery(query, new SqlParameter[0]));
        }

        private List<Voucher> ReadTables(DataTable dataTable)
        {
            List<Voucher> vouchers = new List<Voucher>();

            foreach (DataRow row in dataTable.Rows)
            {
                Voucher voucher = new Voucher()
                {
                    VoucherID = (int)row["VoucherID"],
                    Value = (decimal)row["Value"],
                    BuyerID = (int)row["BuyerID"]
                };
                vouchers.Add(voucher);
            }

            return vouchers;
        }
        public void Create(Voucher voucher)
        {
            string query = @"INSERT INTO Vouchers (Value, BuyerID)
                                VALUES (@Value, @BuyerID)";
            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@Value", voucher.Value),
                new SqlParameter("@BuyerID", voucher.BuyerID),
          
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void UpdateById(int voucherid, decimal value, int buyerid)
        {
            string query = @"UPDATE Vouchers 
                                SET Value = @Value, BuyerID = @BuyerID";

            SqlParameter[] sqlParameters = new SqlParameter[] {
                new SqlParameter("@VoucherID", voucherid),
                new SqlParameter("@Value", value),
                new SqlParameter("@BuyerID", buyerid),
            };

            ExecuteEditQuery(query, sqlParameters);
        }

        public void Update(Voucher voucher)
        {
            UpdateById(voucher.VoucherID,voucher.Value, voucher.BuyerID);
        }

        public void Delete(Voucher voucher)
        {
            string query = "DELETE FROM Vouchers WHERE VoucherID = @Id";
            SqlParameter[] sqlParameters = new SqlParameter[] { new SqlParameter("@Id", voucher.VoucherID) };
            ExecuteEditQuery(query, sqlParameters);
        }
    }
}
