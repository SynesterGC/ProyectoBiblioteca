using System;
using System.Collections.Generic;

namespace Biblioteca.Domain.Entities;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string? Nombre { get; set; } = null!;

    public string? DatosContacto { get; set; } = null!;

    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
