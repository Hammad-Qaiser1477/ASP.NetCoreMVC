using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class User
    {
        public User()
        {
            Orders = new HashSet<Order>();
        }

        public int UserId { get; set; }
        public string? Uname { get; set; }
        public string? Uemail { get; set; }
        public string? Uaddress { get; set; }
        public string? Uphone { get; set; }
        public string? Ucity { get; set; }
        public int? Uzip { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}
