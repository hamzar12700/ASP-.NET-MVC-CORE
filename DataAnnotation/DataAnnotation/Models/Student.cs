using System.ComponentModel.DataAnnotations;

namespace DataAnnotation.Models
{
    public class Student
    {
       
     //   [Required]
       // public int Age { get; set; }
        [Required (ErrorMessage="Username is Required")]
        [StringLength(50 , MinimumLength =3)]
        public string Username { get; set; }
        [Required]
        public  string Email { get; set; }
        [Required]
        public string Password { get; set; }
        //[Required]
        //public string ConfirmPassword { get; set; }
    }
}
