using Microsoft.EntityFrameworkCore;
using Nasa.Models;

namespace Nasa.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CelestialObject> CelestialObjects { get; set; }
        public DbSet<DiscoverySource> DiscoverySources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fluent API - relație 1:N între DiscoverySource și CelestialObject
            modelBuilder.Entity<CelestialObject>()
                .HasOne(c => c.DiscoverySource)
                .WithMany(d => d.CelestialObjects)
                .HasForeignKey(c => c.DiscoverySourceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}