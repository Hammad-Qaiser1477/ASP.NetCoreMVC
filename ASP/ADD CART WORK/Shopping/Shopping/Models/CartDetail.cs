using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class CartDetail
    {
        public int OrderId { get; set; }
        public int ProId { get; set; }
        public string? ProName { get; set; }
        public int? ProPrice { get; set; }
        public string? ProDesc { get; set; }
        public string? ProImg { get; set; }
        public int? ProQty { get; set; }
    }
}
