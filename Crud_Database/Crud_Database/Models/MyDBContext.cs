using Microsoft.EntityFrameworkCore;

namespace Crud_Database.Models
{
    public class MyDBContext :DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext>dbContext) : base (dbContext)
        {

        }

        public DbSet<Student> Student {  get; set; }
    }
}
