using System;
using System.Collections.Generic;

namespace EmpleadosApi.Models;

public partial class Empleado
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public bool Activo { get; set; }
}
