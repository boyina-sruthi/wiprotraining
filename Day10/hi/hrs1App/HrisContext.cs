using Microsoft.EntityFrameworkCore;

namespace HRSIModel
{
    public class HrisContext : DbContext
    {
        public HrisContext(DbContextOptions<HrisContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
