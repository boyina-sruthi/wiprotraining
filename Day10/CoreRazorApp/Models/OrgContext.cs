using Microsoft.EntityFrameworkCore;

namespace CoreRazorApp.Models
{
    public class OrgContext : DbContext 
    {
        public OrgContext(DbContextOptions<OrgContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite Primary Key
            modelBuilder.Entity<OrgLocation>()
                .HasKey(ol => new { ol.OrgId, ol.LocationId });

            // Foreign Key: OrgId → Organization.Id
            modelBuilder.Entity<OrgLocation>()
                .HasOne(ol => ol.org)
                .WithMany()
                .HasForeignKey(ol => ol.OrgId)
                .OnDelete(DeleteBehavior.Cascade);

            // Foreign Key: LocationId → Location.Id
            modelBuilder.Entity<OrgLocation>()
                .HasOne(ol => ol.loc)
                .WithMany()
                .HasForeignKey(ol => ol.LocationId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public int ID { get; set; }
        public DbSet<Organization> organizations { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Employee> employees { get; set; }
        public DbSet<Location> locations { get; set; }
        public DbSet<OrgLocation> orglocations { get; set; }
    }
}
