using System.ComponentModel.DataAnnotations;

namespace TestCodeFA.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        [Required]
        public int Price { get; set; }

        [Required]
        public string Author { get; set; }
    }
}
