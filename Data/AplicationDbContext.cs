using Microsoft.EntityFrameworkCore;
using Supervision4x4_Difusion.Models;

namespace Supervision4x4_Difusion.Data
{
    public class ApplicationDbContext:DbContext
    {

        public DbSet<Totales> Totales { get; set; }
        public DbSet<Fortaleza> Fortalezas { get; set; }
        public DbSet<FortalezaDetalle> FortalezasDetalle { get; set; }
        public DbSet<DebilidadDetalle> DebilidadDetalle { get; set; }
        public DbSet<Zona> Zonas { get; set; }
        public DbSet<Proceso> Procesos { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) 
        { 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FortalezaDetalle>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null); // No está mapeada a una vista o tabla, solo consulta raw
            });

            modelBuilder.Entity<DebilidadDetalle>(entity => {
                entity.HasNoKey();
                entity.ToView(null);
            });

            modelBuilder.Entity<Zona>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });

            modelBuilder.Entity<Proceso>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });

            modelBuilder.Entity<Totales>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });

            modelBuilder.Entity<Ubicacion>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);
            });
        }
    }
}
