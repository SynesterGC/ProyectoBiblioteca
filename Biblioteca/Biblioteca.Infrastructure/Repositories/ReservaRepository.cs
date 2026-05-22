using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Infrastructure.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly DbBibliotecaContext _context;
        public ReservaRepository(DbBibliotecaContext context)
        {
            _context = context;
        }

        public async Task Crear(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Reserva reserva)
        {
            _context.Reservas.Update(reserva);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Reserva> ObtenerPorId(int id)
        {
            return await _context
                .Reservas
                .FindAsync(id);
        }

        public async Task<IEnumerable<Reserva>> ObtenerTodos()
        {
            return await _context
                .Reservas
                .ToListAsync();
        }

        public async Task<List<Reserva>> BuscarPorEstado(string estado)
        {
            return await _context.Reservas
                .Where(l => l.EstadoReserva.Contains(estado))
                .ToListAsync();
        }

        public async Task<List<Reserva>> BuscarPorFechaDisponibilidad(string fecha)
        {
            return await _context.Reservas
                .Where(l => l.FechaDisponibilidad == fecha)
                .ToListAsync();
        }

        public async Task<List<Reserva>> BuscarPorLimite(int limite)
        {
            return await _context.Reservas
                .Where(l => l.LimiteReserva == limite)
                .ToListAsync();
        }

        public async Task<List<Reserva>> BuscarPorFecha(DateOnly fecha)
        {
            return await _context.Reservas
                .Where(l => l.FechaReserva == fecha)
                .ToListAsync();
        }
    }
}
