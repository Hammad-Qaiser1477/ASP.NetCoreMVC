using System;
using System.Collections.Generic;

namespace CrudApp.Models
{
    public partial class Student
    {
        public int StdId { get; set; }
        public string? StdName { get; set; }
        public int? StdAge { get; set; }
        public string? StdGender { get; set; }
        public string? StdBatch { get; set; }
    }
}
