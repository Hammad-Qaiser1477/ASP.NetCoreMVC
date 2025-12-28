using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace DbFirstApproach.Models
{
    public partial class Student
    {
        public int? StdId { get; set; }

        [Required]
        public string? StdName { get; set; }
        
        [Required]
        public int? StdAge { get; set; }

        [Required]
        public string? StdEmail { get; set; }
    }
}
