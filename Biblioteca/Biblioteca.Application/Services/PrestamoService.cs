using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Services
{
    public class PrestamoService : IPrestamoService
    {
        private readonly IPrestamoRepository _repo;
        public PrestamoService(IPrestamoRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(Prestamo prestamo)
        {
            await _repo.Crear(prestamo);
        }

        public async Task Actualizar(Prestamo prestamo)
        {
            await _repo.Actualizar(prestamo);
        }

        public async Task Eliminar(int id)
        {
            await _repo.Eliminar(id);
        }

        public async Task<Prestamo> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorId(id);
        }

        public async Task<IEnumerable<Prestamo>> ObtenerTodos()
        {
            return await _repo.ObtenerTodos();
        }

        public async Task<List<Prestamo>> BuscarPorFechaPrestamo(DateOnly fecha)
        {
            return await _repo.BuscarPorFechaPrestamo(fecha);
        }

        public async Task<List<Prestamo>> BuscarPorFechaDevolucion(DateOnly fecha)
        {
            return await _repo.BuscarPorFechaDevolucion(fecha);
        }

        public async Task<List<Prestamo>> BuscarPorUsuario(int usuarioId)
        {
            return await _repo.BuscarPorUsuario(usuarioId);
        }

        public async Task<List<Prestamo>> BuscarPorTipoPrestamo(string tipo)
        {
            return await _repo.BuscarPorTipoPrestamo(tipo);
        }
    }
}
