using System.ComponentModel.DataAnnotations;

namespace EccomerceWebApp.Models
{
    public class AdminViewModel
    {
        [Key]
        public int? Admin_Id { get; set; }
        public string? Admin_Name { get; set; }
        public string Admin_Email { get; set; }
        public string Admin_Password { get; set; }
        public IFormFile Admin_Image { get; set; }
    }
}
