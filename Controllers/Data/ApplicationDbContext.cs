using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Models;

namespace EmployeeManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        // This is the corrected seeding code
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Seed the Departments table FIRST
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "HR" },
                new Department { Id = 2, Name = "Engineering" },
                new Department { Id = 3, Name = "Sales" }
            );

            // 2. Now seed the Employees and use the DepartmentId (the Foreign Key)
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    Name = "Asha Rao",
                    Salary = 550000,
                    DepartmentId = 1 // This links to HR
                },
                new Employee
                {
                    Id = 2,
                    Name = "Vikram Singh",
                    Salary = 900000,
                    DepartmentId = 2 // This links to Engineering
                }
            );
        }
    }
}