using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenModel
{
    public class Voucher
    {
        public int VoucherID { get; set; }
        public decimal Value { get; set; }
        public int BuyerID { get; set; }

    }
}
