using System;
using System.Collections.Generic;

namespace Biblioteca.Domain.Entities;

public partial class Libro
{
    public int LibroId { get; set; }

    public string? Titulo { get; set; } = null!;

    public int Isbn { get; set; }

    public DateOnly FechaPublicacion { get; set; }

    public virtual ICollection<Ejemplar> Ejemplars { get; set; } = new List<Ejemplar>();

    public virtual ICollection<Autor> Autors { get; set; } = new List<Autor>();

    public virtual ICollection<Categoria> Categoria { get; set; } = new List<Categoria>();

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
