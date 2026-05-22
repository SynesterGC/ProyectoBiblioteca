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
    public class EjemplarRepository : IEjemplarRepository
    {
        private readonly DbBibliotecaContext _context;
        public EjemplarRepository(DbBibliotecaContext context)
        {
            _context = context;
        }

        public async Task Crear(Ejemplar ejemplar)
        {
            _context.Ejemplares.Add(ejemplar);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Ejemplar ejemplar)
        {
            _context.Ejemplares.Update(ejemplar);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var ejemplar = await _context.Ejemplares.FindAsync(id);
            if (ejemplar != null)
            {
                _context.Ejemplares.Remove(ejemplar);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Ejemplar> ObtenerPorId(int id)
        {
            return await _context
                .Ejemplares
                .FindAsync(id);
        }

        public async Task<IEnumerable<Ejemplar>> ObtenerTodos()
        {
            return await _context
                .Ejemplares
                .ToListAsync();
        }

        public async Task<List<Ejemplar>> BuscarPorCantidad(int cantidad)
        {
            return await _context.Ejemplares
                .Where(l => l.Cantidad == cantidad)
                .ToListAsync();
        }
    }
}
