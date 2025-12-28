using System;
using System.Collections.Generic;

namespace Class7_Crud.Models
{
    public partial class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? Batch { get; set; }
    }
}
