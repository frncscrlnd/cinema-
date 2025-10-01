using cinema.classi;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace cinema
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options) { }
        
        public DbSet<Posto> Posti { get; set; }
        public DbSet<Biglietto> Biglietti { get; set; }
        public DbSet<Proiezione> Proiezioni { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Biglietto>()
                .HasOne(b => b.Proiezione)
                .WithMany()
                .HasForeignKey(b => b.ProiezioneRIF)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Biglietto>()
                .HasOne(b => b.PostoAssegnato)
                .WithMany()
                .HasForeignKey(b => b.PostoAssegnatoRIF)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Biglietto>()
                .HasIndex(b => b.Uuid)
                .IsUnique();

            modelBuilder.Entity<Posto>()
                .HasIndex(p => new { p.Sala, p.Fila, p.Numero })
                .IsUnique();

            modelBuilder.Entity<Biglietto>()
                .Property(b => b.Uuid)
                .HasDefaultValue(Guid.NewGuid().ToString());

            modelBuilder.Entity<Biglietto>()
                .Property(b => b.DataOraAcquisto)
                .HasDefaultValue(DateTime.Now);
        }
    }
}