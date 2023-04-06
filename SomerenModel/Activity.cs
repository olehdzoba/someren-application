using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenModel
{
    public class Activity
    {
        public int ActivityID { get; set; } 
        public string Title { get; set; }
        public DateTime StartTime { get; set; }

        public override string ToString()
        {
            return Title;
        }
    }
}
