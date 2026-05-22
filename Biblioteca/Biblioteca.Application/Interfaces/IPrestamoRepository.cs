using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces
{
    public interface IPrestamoRepository
    {
        Task Crear(Prestamo prestamo);
        Task Actualizar(Prestamo prestamo);
        Task Eliminar(int id);
        Task<Prestamo> ObtenerPorId(int id);
        Task<IEnumerable<Prestamo>> ObtenerTodos();
        Task<List<Prestamo>> BuscarPorFechaPrestamo(DateOnly fecha);
        Task<List<Prestamo>> BuscarPorFechaDevolucion(DateOnly fecha);
        Task<List<Prestamo>> BuscarPorUsuario(int usuarioId);
        Task<List<Prestamo>> BuscarPorTipoPrestamo(string tipo);

    }
}
