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
    public class AutorRepository : IAutorRepository
    {
        private readonly DbBibliotecaContext _context;
        public AutorRepository(DbBibliotecaContext context)
        {
            _context = context;
        }

        public async Task Crear(Autor autor)
        {
            _context.Autors.Add(autor);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Autor autor)
        {
            _context.Autors.Update(autor);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var autor = await _context.Autors.FindAsync(id);
            if (autor != null)
            {
                _context.Autors.Remove(autor);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Autor> ObtenerPorId(int id)
        {
            return await _context
                .Autors
                .FindAsync(id);
        }

        public async Task<IEnumerable<Autor>> ObtenerTodos()
        {
            return await _context
                .Autors
                .ToListAsync();
        }

        public async Task<List<Autor>> BuscarPorNombre(string nombre)
        {
            return await _context.Autors
                .Where(l => l.Nombre.Contains(nombre))
                .ToListAsync();
        }
    }
}
