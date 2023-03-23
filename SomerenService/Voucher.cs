using SomerenDAL;
using SomerenModel;
using SomerenModel.CashRegister.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenService
{
    public class VoucherService
    {
        private readonly VoucherDao voucherDao;

        public VoucherService(VoucherDao voucherDao)
        {
            this.voucherDao = voucherDao;
        }

        public void CreateVoucher(Voucher voucher)
        {
            voucherDao.CreateVoucher(voucher);
        }

    }
}
