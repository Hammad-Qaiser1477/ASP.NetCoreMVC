using System.ComponentModel.DataAnnotations;

namespace Class5_FormValidation.Models
{
    public class Register
    {
        //-----------------1)Required
        [Required(ErrorMessage ="Name is Must ")]
        //-----------------2)StringLenght
        [StringLength(10,MinimumLength=8,ErrorMessage ="Name must have atleast 8 characters")]
        public string name { get; set; }

        //-----------------3)Email      
        [Required(ErrorMessage = "Email is Must ")]
        [EmailAddress(ErrorMessage="Email must have @ ")]
        //-----------------5)Regular Expression
        [RegularExpression(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", ErrorMessage = "Email Must be in  abc34@gmail.com format")]
        public string email { get; set; }

        //-----------------4)Range
        [Required(ErrorMessage = "Age is Must ")]
        [Range(18,50,ErrorMessage ="Age must be 18 to 50")]
        public int? age { get; set; }

        [Required(ErrorMessage = "Password is Must ")]
        public string password { get; set; }

        [Required(ErrorMessage = "Confirm Password is Must ")]
        [Compare("password",ErrorMessage ="Both password must be same")]
        public string cpassword { get; set; }

        

    }
}
