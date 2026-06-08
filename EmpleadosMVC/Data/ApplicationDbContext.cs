using Microsoft.EntityFrameworkCore;
using EmpleadosMVC.Models;

namespace EmpleadosMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data inicial
            modelBuilder.Entity<Empleado>().HasData(
                new Empleado { Id = 1, NombreCompleto = "Ana García López", Cargo = "Desarrolladora Senior", FechaIngreso = new System.DateTime(2020, 3, 15), Activo = true },
                new Empleado { Id = 2, NombreCompleto = "Carlos Martínez Ruiz", Cargo = "Analista de Sistemas", FechaIngreso = new System.DateTime(2019, 7, 1), Activo = true },
                new Empleado { Id = 3, NombreCompleto = "Laura Pérez Torres", Cargo = "Diseñadora UX", FechaIngreso = new System.DateTime(2021, 1, 10), Activo = false }
            );
        }
    }
}
