using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class Product
    {
        public Product()
        {
            MyCarts = new HashSet<MyCart>();
            Orderdetails = new HashSet<Orderdetail>();
        }

        public int ProId { get; set; }
        public string? ProName { get; set; }
        public int? ProPrice { get; set; }
        public string? ProDesc { get; set; }
        public string? ProImg { get; set; }
        public int? CatidFk { get; set; }

        public virtual Category? CatidFkNavigation { get; set; }
        public virtual ICollection<MyCart> MyCarts { get; set; }
        public virtual ICollection<Orderdetail> Orderdetails { get; set; }
    }
}
