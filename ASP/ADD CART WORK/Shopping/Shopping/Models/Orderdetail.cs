using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class Orderdetail
    {
        public int OrderItemId { get; set; }
        public int OrderIdFk { get; set; }
        public int ProductIdFk { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public virtual Order OrderIdFkNavigation { get; set; } = null!;
        public virtual Product ProductIdFkNavigation { get; set; } = null!;
    }
}
