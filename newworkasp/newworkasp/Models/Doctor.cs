using System.ComponentModel.DataAnnotations;

namespace newworkasp.Models
{
    public class Doctor
    {
        [Required]
        [Display(Name = "Doctor Name")]
        public string DoctorName { get; set; }

        [Required]
        [Display(Name = "Doctor Email")]
        public string DoctorEmail { get; set; }

        [Required]
        [Display(Name = "Doctor Fee")]
        public int DoctorFee { get; set; }

        [Required]
        [Display(Name = "Doctor Specialization")]
        public string DoctorSpecialization { get; set; }

    }
}
