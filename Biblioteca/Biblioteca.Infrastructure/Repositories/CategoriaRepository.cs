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
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly DbBibliotecaContext _context;
        public CategoriaRepository(DbBibliotecaContext context)
        {
            _context = context;
        }

        public async Task Crear(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria != null)
            {
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Categoria> ObtenerPorId(int id)
        {
            return await _context
                .Categorias
                .FindAsync(id);
        }

        public async Task<IEnumerable<Categoria>> ObtenerTodos()
        {
            return await _context
                .Categorias
                .ToListAsync();
        }
        public async Task<List<Categoria>> BuscarPorTematica(string tematica)
        {
            return await _context.Categorias
                .Where(l => l.Tematica.Contains(tematica))
                .ToListAsync();
        }

        public async Task<List<Categoria>> BuscarPorFormato(string formato)

        {
            return await _context.Categorias
                .Where(l => l.Formato.Contains(formato))
                .ToListAsync();
        }

        public async Task<List<Categoria>> BuscarPorClasificacionEdad(string edad)

        {
            return await _context.Categorias
                .Where(l => l.ClasificacionEdad.Contains(edad))
                .ToListAsync();
        }

    }
}
