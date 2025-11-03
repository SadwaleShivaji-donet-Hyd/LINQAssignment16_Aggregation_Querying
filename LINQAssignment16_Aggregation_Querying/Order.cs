using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQAssignment16_Aggregation_Querying
{
    internal class Order
    {
        public int OrderId { get; set; }
        public int PersonId { get; set; }
        public double Amount { get; set; }
        public DateTime OrderDate { get; set; }

    }
}
