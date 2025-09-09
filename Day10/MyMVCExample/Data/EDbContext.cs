using Microsoft.EntityFrameworkCore;
using MyMVCExample.Models;

namespace MyMVCExample.Data
{
    public class EDbContext : DbContext

    {
        public EDbContext(DbContextOptions<EDbContext> options) : base(options) { }
        
            public DbSet<Category> Categories { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


        }
        public DbSet<MyMVCExample.Models.User> User { get; set; } = default!;
    }
    
}
