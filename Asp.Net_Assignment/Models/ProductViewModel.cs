using System.ComponentModel.DataAnnotations;

namespace Asp.Net_Assignment.Models
{
    public class ProductViewModel
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public string ProductTitle { get; set; }

        [Required]
        public decimal ProductPrice { get; set; }

        public IFormFile ProductImage { get; set; }
    }
}
