using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class Order
    {
        public Order()
        {
            Orderdetails = new HashSet<Orderdetail>();
        }

        public int OrderId { get; set; }
        public int? UserId { get; set; }
        public int? TotalAmount { get; set; }
        public int? Tax { get; set; }
        public int? GrandTotal { get; set; }

        public virtual User? User { get; set; }
        public virtual ICollection<Orderdetail> Orderdetails { get; set; }
    }
}
