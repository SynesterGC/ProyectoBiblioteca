using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces
{
    public interface IReservaRepository
    {
        Task Crear(Reserva reserva);
        Task Actualizar(Reserva reserva);
        Task Eliminar(int id);
        Task<Reserva> ObtenerPorId(int id);
        Task<IEnumerable<Reserva>> ObtenerTodos();
        Task<List<Reserva>> BuscarPorEstado(string estado);
        Task<List<Reserva>> BuscarPorFechaDisponibilidad(string fecha);
        Task<List<Reserva>> BuscarPorLimite(int limite);
        Task<List<Reserva>> BuscarPorFecha(DateOnly fecha);
    }
}
