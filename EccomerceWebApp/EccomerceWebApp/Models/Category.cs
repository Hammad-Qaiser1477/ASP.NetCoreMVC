using System.ComponentModel.DataAnnotations;

namespace EccomerceWebApp.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        public string CategoryName { get; set; }

        //Navigational Property
        public List<Product>? products { get; set;}
    }
}
