using System;
using System.Collections.Generic;

namespace Biblioteca.Domain.Entities;

public partial class Reserva
{
    public int ReservaId { get; set; }

    public DateOnly FechaReserva { get; set; }

    public string EstadoReserva { get; set; } = null!;

    public string FechaDisponibilidad { get; set; } = null!;

    public int LimiteReserva { get; set; }

    public int UsuarioId { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
