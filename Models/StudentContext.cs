using System.Data.Entity;

namespace StudentManagementSystem.Models
{
    public class StudentContext : DbContext
    {
        public StudentContext() : base("name=StudentDBConnection")
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}
