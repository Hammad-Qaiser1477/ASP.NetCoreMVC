using System.ComponentModel.DataAnnotations;

namespace E_Project.Models
{
    public class Login
    {
        [Key]
        public int Login_id { get; set; }
        public string Login_Email { get; set; }
        public string Login_Password { get; set; }
    }
}
