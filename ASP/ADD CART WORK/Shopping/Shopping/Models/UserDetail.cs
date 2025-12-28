using System;
using System.Collections.Generic;

namespace Shopping.Models
{
    public partial class UserDetail
    {
        public int Id { get; set; }
        public string? Fn { get; set; }
        public string? Ln { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public int? Zip { get; set; }
        public string? Phone { get; set; }
        public int? OrderIdfk { get; set; }

        public virtual MyCart? OrderIdfkNavigation { get; set; }
    }
}
