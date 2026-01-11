using Microsoft.EntityFrameworkCore;
using ImarRuhsatTakip.Api.Models;

namespace ImarRuhsatTakip.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

        public DbSet<LogKaydi> Loglar { get; set; }
        public DbSet<Vatandas> Vatandaslar => Set<Vatandas>();
        public DbSet<Basvuru> Basvurular => Set<Basvuru>();
        public DbSet<Evrak> Evraklar => Set<Evrak>();
        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Vatandas>()
                .HasMany(v => v.Basvurular)
                .WithOne(b => b.Vatandas)
                .HasForeignKey(b => b.VatandasId)
                .OnDelete(DeleteBehavior.SetNull);

            mb.Entity<Evrak>()
                .HasOne(e => e.Basvuru)
                .WithMany()
                .HasForeignKey(e => e.BasvuruId);
        }
    }
}