using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCExample1.Models;

namespace MVCExample1.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Patient> patients { get; set; }

        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Staff> staffs { get; set; }
    }
}
