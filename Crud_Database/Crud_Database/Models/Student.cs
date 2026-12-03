namespace Crud_Database.Models
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? Name { get; set; }
        public string? Email { get; set; }
        public int? Age { get; set; }
        public string? Password { get; set; }
    }
}
