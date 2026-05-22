using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Interfaces
{
    public interface IEjemplarRepository
    {
        Task Crear(Ejemplar ejemplar);
        Task Actualizar(Ejemplar ejemplar);
        Task Eliminar(int id);
        Task<Ejemplar> ObtenerPorId(int id);
        Task<IEnumerable<Ejemplar>> ObtenerTodos();
        Task<List<Ejemplar>> BuscarPorCantidad(int cantidad);
    }
}
