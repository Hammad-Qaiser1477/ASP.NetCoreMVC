using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class MyCart
    {
        public MyCart()
        {
            UserDetails = new HashSet<UserDetail>();
        }

        public int OrderId { get; set; }
        public int? ProIdfk { get; set; }
        public int? ProQty { get; set; }

        public virtual Product? ProIdfkNavigation { get; set; }
        public virtual ICollection<UserDetail> UserDetails { get; set; }
    }
}
