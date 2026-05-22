using Biblioteca.Application.Interfaces;
using Biblioteca.Infrastructure.Data;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Biblioteca.Infrastructure.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly DbBibliotecaContext _context;
        public LibroRepository(DbBibliotecaContext context)
        {
            _context = context;
        }

        public async Task Crear(Libro libro)
        {
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Libro libro)
        {
            _context.Libros.Update(libro);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Libro> ObtenerPorId(int id)
        {
            return await _context
                .Libros
                .FindAsync(id);
        }

        public async Task<IEnumerable<Libro>> ObtenerTodos()
        {
            return await _context
                .Libros
                .ToListAsync();
        }

        public async Task<List<Libro>> BuscarPorTitulo(string titulo)
        {
            return await _context.Libros
                .Where(l => l.Titulo.Contains(titulo))
                .ToListAsync();
        }

        public async Task<List<Libro>> BuscarPorFecha(DateOnly fecha)
        {
            return await _context.Libros
                .Where(l => l.FechaPublicacion == fecha)
                .ToListAsync();
        }

        public async Task<List<Libro>> BuscarPorAutor(int autorId)
        {
            return await _context.Libros
                .Where(l => l.Autors.Any(a => a.AutorId == autorId))
                .ToListAsync();
        }

    }
}
