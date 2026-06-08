using Microsoft.EntityFrameworkCore;
using EmpleadosAPI.Models;

namespace EmpleadosAPI.Data
{
    // Database First: el contexto se genera a partir de la BD existente
    public class EmpleadosApiContext : DbContext
    {
        public EmpleadosApiContext(DbContextOptions<EmpleadosApiContext> options) : base(options) { }

        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empleado>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombreCompleto).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Cargo).HasMaxLength(50).IsRequired();
                entity.Property(e => e.FechaIngreso).HasColumnType("datetime2");
            });
        }
    }
}
