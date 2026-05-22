using System;
using System.Collections.Generic;

namespace Biblioteca.Domain.Entities;

public partial class Ejemplar
{
    public int EjemplarId { get; set; }

    public int LibroId { get; set; }

    public int Cantidad { get; set; }

    public virtual Libro Libro { get; set; } = null!;

    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
