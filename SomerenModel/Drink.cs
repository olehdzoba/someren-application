using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenModel
{
    public class Drink
    {
        public int DrinkID { get; set; }

        public string Title { get; set; }

        public bool IsAlcoholic { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
        
        public int Vat { get; set; }

        public int ItemsSold { get; set; }
    }
}
