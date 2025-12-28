using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Project.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Gender")]
        public string? Gender { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Your Number")]
        public string? PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }


        [Required]
        [Display(Name = "Postal Code")]
        public string? PostalCode { get; set; }

    

        public int? package_id { get; set; }


        // public int? payment_id { get; set; } = null;



        [ForeignKey("package_id")]
        public AirlinePackages? airlinePackages { get; set; }
        
        //[ForeignKey("payment_id")]
        //public Payment? payment { get; set; }



    }
}

