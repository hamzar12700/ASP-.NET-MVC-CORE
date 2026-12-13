using System.ComponentModel.DataAnnotations;

namespace Insert_Database.Models
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Enter Your Username")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Enter Your Email")]
        [EmailAddress]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Enter Your Age")]
        public string? Age { get; set; }
        [Required(ErrorMessage = "Enter Your Password")]
        public string? Password { get; set; }
    }
}
