using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.IServices
{
    public interface ILibroService
    {
        Task Crear(Libro libro);
        Task Actualizar(Libro libro);
        Task Eliminar(int id);
        Task<Libro> ObtenerPorId(int id);
        Task<IEnumerable<Libro>> ObtenerTodos();
        Task<List<Libro>> BuscarPorTitulo(string titulo);
        Task<List<Libro>> BuscarPorFecha(DateOnly fecha);
        Task<List<Libro>> BuscarPorAutor(int autor);

    }
}
