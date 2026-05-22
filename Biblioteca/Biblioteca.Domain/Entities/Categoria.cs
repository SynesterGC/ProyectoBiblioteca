using System;
using System.Collections.Generic;

namespace Biblioteca.Domain.Entities;

public partial class Categoria
{
    public int CategoriaId { get; set; }

    public string? Tematica { get; set; } = null!;

    public string? Formato { get; set; } = null!;

    public string? ClasificacionEdad { get; set; } = null!;

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
