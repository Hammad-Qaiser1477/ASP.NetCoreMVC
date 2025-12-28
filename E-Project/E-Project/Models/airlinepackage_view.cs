using System.ComponentModel.DataAnnotations;

namespace E_Project.Models
{
    public class airlinepackage_view
    {
        [Key]
        public int? AirlinePackage_id { get; set; }
        [Required]
        public string AirlineDestination { get; set; }
        [Required]
        public string AirlineTime { get; set; }
        [Required]
        public string AirlineDate { get; set; }

        [Required]
        public int? AirlineId { get; set; }

        [Required]
        public int? AirlinePrice { get; set; }

        [Required]
        public IFormFile AirlineImage { get; set; }


    }
}
