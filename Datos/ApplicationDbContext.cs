using Microsoft.EntityFrameworkCore;
using Obligatorio2Prog3.Models;

namespace Obligatorio2Prog3.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<CentroCultural> CentrosCulturales { get; set; }
        public DbSet<Recurso> Recursos { get; set; }
        public DbSet<Asistente> Asistentes { get; set; }
        public DbSet<Coordinador> Coordinadores { get; set; }
        public DbSet<Sala> Salas { get; set; }
        public DbSet<Taller> Talleres { get; set; }
        public DbSet<Docente> Docentes { get; set; }
        public DbSet<AsistenteTaller> AsistenteTalleres { get; set; }
        public DbSet<RecursoSala> RecursoSalas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AsistenteTaller>()
                .HasKey(at => new { at.AsistenteId, at.TallerId });

            modelBuilder.Entity<AsistenteTaller>()
                .HasOne(at => at.Asistente)
                .WithMany(a => a.TalleresInscritos)
                .HasForeignKey(at => at.AsistenteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsistenteTaller>()
                .HasOne(at => at.Taller)
                .WithMany(t => t.Asistentes)
                .HasForeignKey(at => at.TallerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecursoSala>()
                .HasKey(rs => new { rs.SalaId, rs.RecursoId });

            modelBuilder.Entity<RecursoSala>()
                .HasOne(rs => rs.Sala)
                .WithMany(s => s.RecursoSalas)
                .HasForeignKey(rs => rs.SalaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecursoSala>()
                .HasOne(rs => rs.Recurso)
                .WithMany(r => r.RecursoSalas)
                .HasForeignKey(rs => rs.RecursoId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
