using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenModel
{
    public class Order
    {
        public int OrderID { get; set; }

        public int DrinkID { get; set; }
        public int? VoucherID { get; set; }
        public int? LecturerNumber { get; set; }
        public DateTime SellDate { get; set; }
        public int Quantity { get; set; }

        
    }
}
