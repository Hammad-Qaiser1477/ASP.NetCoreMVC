using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EccomerceWebApp.Models
{
    public class ProductViewModel
    {
        
            [Key]
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string ProductPrice { get; set; }
            public string ProductDescription { get; set; }
            public IFormFile ProductImage { get; set; }

            public int Product_CatId { get; set; }

            //Naigational Property
            [ForeignKey("Product_CatId")]
            public Category? Category { get; set; }

        }
    }
