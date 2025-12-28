using System.ComponentModel.DataAnnotations;

namespace E_Project.Models
{
    public class airline
    {
        [Key]
        public int airline_id { get; set; }
        public string? airline_name { get; set; }

    }
}
