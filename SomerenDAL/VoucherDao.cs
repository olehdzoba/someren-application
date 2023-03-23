using SomerenModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenDAL
{

    public class VoucherDao
    {
        private readonly string connectionString;

        public VoucherDao(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public int CreateVoucher(Voucher voucher)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand("INSERT INTO Vouchers (Value) OUTPUT INSERTED.Id VALUES (@Value)", connection))
                {
                    command.Parameters.AddWithValue("@Value", voucher.Value);
                    return (int)command.ExecuteScalar();
                }
            }
        }
    }


}
