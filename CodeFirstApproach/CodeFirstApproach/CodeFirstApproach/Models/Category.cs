using System.ComponentModel.DataAnnotations;

namespace CodeFirstApproach.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; }

        //  Navigational Property
        public List<Product>? Products { get; set; }
    }
}
