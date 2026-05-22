using System;
using System.Collections.Generic;

namespace Biblioteca.Domain.Entities;

public partial class Autor
{
    public int AutorId { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
