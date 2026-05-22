using System;

namespace Biblioteca.Application.DTOs
{
    public class CrearLibroDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public int Isbn { get; set; }
        public DateOnly FechaPublicacion { get; set; }
    }
}