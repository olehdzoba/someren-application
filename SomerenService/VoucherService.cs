using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenService
{
    public class VoucherService
    {
        private VoucherDao vouchersdb;
        public VoucherService()
        {
            vouchersdb = new VoucherDao();
        }
        public List<Voucher> GetVouchers()
        {
            List<Voucher> vouchers = vouchersdb.GetAll();
            return vouchers;
        }

        public void CreateVoucher(decimal value, int buyerid)
        {
            Voucher voucher = new Voucher()
            {
                Value = value,
                BuyerID = buyerid
        
            };

            vouchersdb.Create(voucher);
        }


    }
}
