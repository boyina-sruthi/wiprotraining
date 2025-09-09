using BsModels;
using BSwebApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BSwebApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        // public DbSet<Department> Departments { get; set; }
        // public DbSet<Employee> Employees { get; set; }
        public DbSet<Staff> Staffs{ get; set; }
    }

}
