using Microsoft.EntityFrameworkCore;
using StudentSerilog.Models.Entity;

namespace StudentSerilog.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Student_Subject> Student_Subjects { get; set; }
    }
}
