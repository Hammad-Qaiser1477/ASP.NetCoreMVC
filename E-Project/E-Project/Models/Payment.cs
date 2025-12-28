using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Project.Models
{
    public class Payment
    {
        [Key]
        public int? payment_id { get; set; }



        public int? book_id { get; set; }

        public string? Customer_Name { get; set; }

        public int? Card_Number { get; set; }

        public string? Exp_Date { get; set; }

        public int? Card_Pin { get; set; }

        [ForeignKey("book_id")]
        public Booking? booking { get; set; }

  


    }
}
