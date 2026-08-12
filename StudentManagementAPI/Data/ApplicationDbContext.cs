using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)
            {
           
            }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    Id = 1,
                    Name = "Computer"
                },

                new Department
                {
                    Id = 2,
                    Name = "Mechanical"
                },

                new Department
                {
                    Id = 3,
                    Name = "Civil"
                },

                new Department
                {
                    Id = 4,
                    Name = "Electrical"
                },

                new Department
                {
                    Id = 5,
                    Name = "Electronics"
                }
            );
        }
    }
}
