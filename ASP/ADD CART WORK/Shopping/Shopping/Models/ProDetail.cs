using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class ProDetail
    {
        public int ProId { get; set; }
        public string? ProName { get; set; }
        public int? ProPrice { get; set; }
        public string? ProDesc { get; set; }
        public string? ProImg { get; set; }
        public string? CatName { get; set; }
    }
}
