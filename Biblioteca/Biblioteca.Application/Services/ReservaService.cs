using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _repo;
        public ReservaService(IReservaRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(Reserva reserva)
        {
            await _repo.Crear(reserva);
        }

        public async Task Actualizar(Reserva reserva)
        {
            await _repo.Actualizar(reserva);
        }

        public async Task Eliminar(int id)
        {
            await _repo.Eliminar(id);
        }

        public async Task<Reserva> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorId(id);
        }

        public async Task<IEnumerable<Reserva>> ObtenerTodos()
        {
            return await _repo.ObtenerTodos();
        }

        public async Task<List<Reserva>> BuscarPorEstado(string estado)
        {
            return await _repo.BuscarPorEstado(estado);
        }

        public async Task<List<Reserva>> BuscarPorFechaDisponibilidad(string fecha)
        {
            return await _repo.BuscarPorFechaDisponibilidad(fecha);
        }

        public async Task<List<Reserva>> BuscarPorLimite(int limite)
        {
            return await _repo.BuscarPorLimite(limite);
        }

        public async Task<List<Reserva>> BuscarPorFecha(DateOnly fecha)
        {
            return await _repo.BuscarPorFecha(fecha);
        }
    }
}
