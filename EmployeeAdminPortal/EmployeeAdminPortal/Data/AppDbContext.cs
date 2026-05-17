using Microsoft.EntityFrameworkCore;
using EmployeeAdminPortal.Models.Entities;

//3. Create DbContext class for EF Core

namespace EmployeeAdminPortal.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

    }
}
