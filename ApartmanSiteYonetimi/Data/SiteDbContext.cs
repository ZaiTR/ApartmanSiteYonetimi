using Microsoft.EntityFrameworkCore;
using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Data
{
    public class SiteDbContext : DbContext
    {
        public SiteDbContext(DbContextOptions<SiteDbContext> options) : base(options)
        {
        }

        public DbSet<Blok> Bloklar { get; set; }
        public DbSet<Daire> Daireler { get; set; }
        public DbSet<Sakin> Sakinler { get; set; }
        public DbSet<Aidat> Aidatlar { get; set; }
        public DbSet<Duyuru> Duyurular { get; set; }
        public DbSet<ArizaKaydi> ArizaKayitlari { get; set; }
        public DbSet<Gider> Giderler { get; set; }
        public DbSet<Abonelik> Abonelikler { get; set; }
        public DbSet<Reklam> Reklamlar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Blok - Daire ilişkisi
            modelBuilder.Entity<Daire>()
                .HasOne(d => d.Blok)
                .WithMany(b => b.Daireler)
                .HasForeignKey(d => d.BlokId)
                .OnDelete(DeleteBehavior.Cascade);

            // Daire - Sakin ilişkisi
            modelBuilder.Entity<Sakin>()
                .HasOne(s => s.Daire)
                .WithMany(d => d.Sakinler)
                .HasForeignKey(s => s.DaireId)
                .OnDelete(DeleteBehavior.Cascade);

            // Daire - Aidat ilişkisi
            modelBuilder.Entity<Aidat>()
                .HasOne(a => a.Daire)
                .WithMany(d => d.Aidatlar)
                .HasForeignKey(a => a.DaireId)
                .OnDelete(DeleteBehavior.Cascade);

            // Daire - ArizaKaydi ilişkisi
            modelBuilder.Entity<ArizaKaydi>()
                .HasOne(a => a.Daire)
                .WithMany(d => d.ArizaKayitlari)
                .HasForeignKey(a => a.DaireId)
                .OnDelete(DeleteBehavior.Cascade);

            // Daire - Abonelik ilişkisi
            modelBuilder.Entity<Abonelik>()
                .HasOne(a => a.Daire)
                .WithMany(d => d.Abonelikler)
                .HasForeignKey(a => a.DaireId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
