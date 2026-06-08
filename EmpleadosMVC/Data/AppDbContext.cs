using Microsoft.EntityFrameworkCore;
using EmpleadosMVC.Models;

namespace EmpleadosMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Empleado> Empleados { get; set; }
    }
}
