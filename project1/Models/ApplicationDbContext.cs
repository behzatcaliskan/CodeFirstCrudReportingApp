using Microsoft.EntityFrameworkCore;

namespace project1.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hizmet> Hizmetler { get; set; }

        public DbSet<Musteri> Musteriler { get; set; }

        public DbSet<Proje> Projeler { get; set; }

        public DbSet<Talep> Talepler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Hizmet>()
                .Property(x => x.Fiyat)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Proje>()
                .Property(x => x.Butce)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}