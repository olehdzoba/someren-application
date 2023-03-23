using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenModel
{
    using System;

    namespace CashRegister.Models
    {
        public class Order
        {
            public int Id { get; set; }
            public int StudentNumber { get; set; }
            public int DrinkId { get; set; }
            public int? VoucherId { get; set; }
            public DateTime Date { get; set; }
        }
    }


}
