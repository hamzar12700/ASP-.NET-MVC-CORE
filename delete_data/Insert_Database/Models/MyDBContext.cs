using insert_database.Models;
using Microsoft.EntityFrameworkCore;

namespace Insert_Database.Models
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {

        }

        public DbSet<Student> Student { get; set; }
    }
}
