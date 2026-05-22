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
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly DbBibliotecaContext _context;
        public PrestamoRepository(DbBibliotecaContext context)
        {
            _context = context;
        }

        public async Task Crear(Prestamo prestamo)
        {
            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Prestamo prestamo)
        {
            _context.Prestamos.Update(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo != null)
            {
                _context.Prestamos.Remove(prestamo);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Prestamo> ObtenerPorId(int id)
        {
            return await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar)
                .FirstOrDefaultAsync(p => p.PrestamoId == id);
        }

        public async Task<IEnumerable<Prestamo>> ObtenerTodos()
        {
            return await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar)
                .ToListAsync();
        }

        public async Task<List<Prestamo>> BuscarPorFechaPrestamo(DateOnly fecha)
        {
            return await _context.Prestamos
                .Where(l => l.FechaPrestamo == fecha)
                .ToListAsync();
        }

        public async Task<List<Prestamo>> BuscarPorFechaDevolucion(DateOnly fecha)
        {
            return await _context.Prestamos
                .Where(l => l.FechaDevolver == fecha)
                .ToListAsync();
        }

        public async Task<List<Prestamo>> BuscarPorUsuario(int usuarioId)
        {
            return await _context.Prestamos
                .Where(l => l.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<List<Prestamo>> BuscarPorTipoPrestamo(string tipo)
        {
            return await _context.Prestamos
                .Where(l => l.TipoPrestamo.Contains(tipo))
                .ToListAsync();
        }
    }
}
