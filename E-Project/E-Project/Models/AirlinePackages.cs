using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Project.Models
{
    public class AirlinePackages
    {
        [Key]
        public int? AirlinePackage_id { get; set; }

        public string? AirlineDestination { get; set; }
        public string? AirlineTime { get; set; }
        public string? AirlineDate { get; set; }
        public int? AirlineId { get; set; }
        public int? AirlinePrice { get; set; }

        public string? AirlineImage { get; set; }


    //================navigational property


        [ForeignKey("AirlineId")]
        public airline Airline { get; set; }
        
    }
}
