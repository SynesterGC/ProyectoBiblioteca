using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Interfaces
{
    public interface IAutorRepository
    {
        Task Crear(Autor autor);
        Task Actualizar(Autor autor);
        Task Eliminar(int id);
        Task<Autor> ObtenerPorId(int id);
        Task<IEnumerable<Autor>> ObtenerTodos();
        Task<List<Autor>> BuscarPorNombre(string nombre);
    }
}
