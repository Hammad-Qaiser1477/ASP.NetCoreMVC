using System.ComponentModel.DataAnnotations;

namespace E_Project.Models
{
    public class FlightViewModel
    {
        [Key]
        public int Flight_Id { get; set; }

        [Required]
        public string Flight_Name { get; set; }

        [Required]
        public string Flight_To_Time { get; set; }

        [Required]
        public string Flight_To_Dest { get; set; }

        [Required]
        public string Flight_From_Time { get; set; }

        [Required]
        public string Flight_From_Dest { get; set; }

        [Required]
        public int Flight_Price { get; set; }

        [Required]
        public IFormFile? Flight_Image { get; set; }
    }
}
