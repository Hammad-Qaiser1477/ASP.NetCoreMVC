using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class OrderItem
    {
        public int OrderItemId { get; set; }
        public int? OrderIdFk { get; set; }
        public int? ProductIdFk { get; set; }
        public string? Quantity { get; set; }
        public int? Price { get; set; }

        public virtual Order? OrderIdFkNavigation { get; set; }
        public virtual Product? ProductIdFkNavigation { get; set; }
    }
}
