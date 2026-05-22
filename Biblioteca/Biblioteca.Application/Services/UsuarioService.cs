using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;
        public UsuarioService(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(Usuario usuario)
        {
            await _repo.Crear(usuario);
        }

        public async Task Actualizar(Usuario usuario)
        {
            await _repo.Actualizar(usuario);
        }

        public async Task Eliminar(int id)
        {
            await _repo.Eliminar(id);
        }

        public async Task<Usuario> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorId(id);
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodos()
        {
            return await _repo.ObtenerTodos();
        }

        public async Task<List<Usuario>> BuscarPorEmail(string email)
        {
            return await _repo.BuscarPorEmail(email);
        }

        public async Task<List<Usuario>> BuscarPorNombre(string nombre)
        {
            return await _repo.BuscarPorNombre(nombre);
        }

        public async Task<List<Usuario>> BuscarPorTelefono(string telefono)
        {
            return await _repo.BuscarPorTelefono(telefono);
        }
    }
}
