using System;
using System.Collections.Generic;

namespace Biblioteca.Domain.Entities;

public partial class Prestamo
{
    public int PrestamoId { get; set; }

    public DateOnly FechaPrestamo { get; set; }

    public DateOnly FechaDevolver { get; set; }

    public int Renovaciones { get; set; }

    public string? TipoPrestamo { get; set; }

    public int UsuarioId { get; set; }

    public int EjemplarId { get; set; }

    public virtual Ejemplar? Ejemplar { get; set; } = null!;

    public virtual Usuario? Usuario { get; set; } = null!;
}
