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
    public class UsuarioRepository: IUsuarioRepository
    {
        private readonly DbBibliotecaContext _context;
        public UsuarioRepository(DbBibliotecaContext context)
        {
            _context = context;
        }

        public async Task Crear(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Usuario> ObtenerPorId(int id)
        {
            return await _context
                .Usuarios
                .FindAsync(id);
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodos()
        {
            return await _context
                .Usuarios
                .ToListAsync();
        }

        public async Task<List<Usuario>> BuscarPorEmail(string email)
        {
            return await _context.Usuarios
                .Where(l => l.DatosContacto.Contains(email))
                .ToListAsync();
        }

        public async Task<List<Usuario>> BuscarPorNombre(string nombre)
        {
            return await _context.Usuarios
                .Where(l => l.DatosContacto.Contains(nombre))
                .ToListAsync();
        }

        public async Task<List<Usuario>> BuscarPorTelefono(string telefono)
        {
            return await _context.Usuarios
                .Where(l => l.DatosContacto.Contains(telefono))
                .ToListAsync();
        }

    }
}
