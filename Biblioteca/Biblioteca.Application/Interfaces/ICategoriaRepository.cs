using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Interfaces
{
    public interface ICategoriaRepository
    {
        Task Crear(Categoria categoria);
        Task Actualizar(Categoria categoria);
        Task Eliminar(int id);
        Task<Categoria> ObtenerPorId(int id);
        Task<IEnumerable<Categoria>> ObtenerTodos();
        Task<List<Categoria>> BuscarPorTematica(string tematica);
        Task<List<Categoria>> BuscarPorFormato (string formato);
        Task<List<Categoria>> BuscarPorClasificacionEdad(string edad);
    }
}
