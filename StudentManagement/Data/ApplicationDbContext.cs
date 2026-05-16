using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    FirstName = "Aarav",
                    LastName = "Sharma",
                    Email = "aarav.sharma@student.edu",
                    DateOfBirth = new DateTime(2002, 4, 15),
                    Course = "Computer Science",
                    EnrollmentDate = new DateTime(2022, 8, 1),
                    GPA = 8.7,
                    PhoneNumber = "9876543210",
                    IsActive = true
                },
                new Student
                {
                    Id = 2,
                    FirstName = "Priya",
                    LastName = "Patel",
                    Email = "priya.patel@student.edu",
                    DateOfBirth = new DateTime(2001, 11, 22),
                    Course = "Electronics Engineering",
                    EnrollmentDate = new DateTime(2021, 8, 1),
                    GPA = 9.1,
                    PhoneNumber = "9123456789",
                    IsActive = true
                },
                new Student
                {
                    Id = 3,
                    FirstName = "Rahul",
                    LastName = "Mehta",
                    Email = "rahul.mehta@student.edu",
                    DateOfBirth = new DateTime(2003, 6, 30),
                    Course = "Mechanical Engineering",
                    EnrollmentDate = new DateTime(2023, 8, 1),
                    GPA = 7.5,
                    PhoneNumber = "9988776655",
                    IsActive = true
                },
                new Student
                {
                    Id = 4,
                    FirstName = "Sneha",
                    LastName = "Iyer",
                    Email = "sneha.iyer@student.edu",
                    DateOfBirth = new DateTime(2000, 3, 10),
                    Course = "Data Science",
                    EnrollmentDate = new DateTime(2020, 8, 1),
                    GPA = 8.2,
                    PhoneNumber = "9001122334",
                    IsActive = false
                }
            );
        }
    }
}
