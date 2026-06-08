using Microsoft.EntityFrameworkCore;
using EmpleadosAPI.Models;

namespace EmpleadosAPI.Data
{
    // Contexto generado con Database First mediante:
    // Scaffold-DbContext "ConnectionString" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models
    public class EmpleadosDbContext : DbContext
    {
        public EmpleadosDbContext(DbContextOptions<EmpleadosDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empleado>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombreCompleto).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Cargo).IsRequired().HasMaxLength(50);
                entity.Property(e => e.FechaIngreso).HasColumnType("datetime");
                entity.Property(e => e.Activo).HasDefaultValue(true);
            });
        }
    }
}
