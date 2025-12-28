using System.ComponentModel.DataAnnotations;

namespace Asp.Net_Assignment.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public string ProductTitle { get; set; }

        [Required]
        public decimal ProductPrice { get; set; }

        public string ProductImage { get; set; }
    }
}
