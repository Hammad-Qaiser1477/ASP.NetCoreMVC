using System.ComponentModel.DataAnnotations;

namespace E_Project.Models
{
    public class Flight
    {
        [Key]
        public int Flight_Id { get; set; }
        public string Flight_Name { get; set; }
        public string Flight_To_Time { get; set; }
        public string Flight_To_Dest { get; set; }
        public string Flight_From_Time { get; set; }
        public string Flight_From_Dest { get; set; }
        public int Flight_Price { get; set; }
        public string Flight_Image { get; set; }

    }
}
