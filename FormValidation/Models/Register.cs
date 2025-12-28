using System.ComponentModel.DataAnnotations;
namespace FormValidation.Models
{
    public class Register
    {
        [Required]
        [StringLength(15,MinimumLength =10,ErrorMessage ="Name Must Have Atleast 10 Characters")]
        public string name {  get; set; }

        [Required]
        [EmailAddress(ErrorMessage ="Email Must Have @")]
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$",ErrorMessage = "Email Must be in abc@gmail.com")]
        public string email { get; set; }

        [Required]
        [Range(18,40,ErrorMessage ="Age Must be 18 to 40")]
        public int? age { get; set; }

        [Required]
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{8,}$",ErrorMessage = "Password Must Have Like This Testing193!")]
        public string password { get; set; }

        [Required]
        [Compare("password",ErrorMessage ="Password Not Match")]
        public string cpassword { get; set; }


    }
}
