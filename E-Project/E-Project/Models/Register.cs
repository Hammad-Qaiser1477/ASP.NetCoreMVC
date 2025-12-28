using System.ComponentModel.DataAnnotations;

namespace E_Project.Models
{
    public class Register
    {
        [Key]
        public int Reg_Id { get; set; }
        public string Reg_Name { get; set; }
        public string Reg_Address { get; set; }
        public string Reg_Phone { get; set; }
        public string Reg_Email { get; set; }
        public string Reg_password { get; set; }
        public int Reg_Credit { get; set; }
    }
}
