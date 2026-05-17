using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data
{
    /// <summary>
    /// DbContext для работы с туристическим путеводителем
    /// </summary>
    public class TouristGuideDbContext : DbContext
    {
        public TouristGuideDbContext(DbContextOptions<TouristGuideDbContext> options)
            : base(options)
        {
        }

        public DbSet<City> Cities { get; set; } = null!;
        public DbSet<Attraction> Attractions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация для City
            modelBuilder.Entity<City>(entity =>
            {
                entity.HasKey(e => e.CityId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Region).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Population).IsRequired();
                entity.HasMany(e => e.Attractions).WithOne(a => a.City).HasForeignKey(a => a.CityId).OnDelete(DeleteBehavior.Cascade);
            });

            // Конфигурация для Attraction
            modelBuilder.Entity<Attraction>(entity =>
            {
                entity.HasKey(e => e.AttractionId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(5000);
                entity.Property(e => e.EntryPrice).HasColumnType("decimal(18,2)").IsRequired(false);
                entity.HasOne(e => e.City).WithMany(c => c.Attractions).HasForeignKey(e => e.CityId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
