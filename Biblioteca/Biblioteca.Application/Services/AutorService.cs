using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Services
{
    public class AutorService : IAutorService
    {
        private readonly IAutorRepository _repo;
        public AutorService(IAutorRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(Autor autor)
        {
            await _repo.Crear(autor);
        }

        public async Task Actualizar(Autor autor)
        {
            await _repo.Actualizar(autor);
        }

        public async Task Eliminar(int id)
        {
            await _repo.Eliminar(id);
        }

        public async Task<Autor> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorId(id);
        }

        public async Task<IEnumerable<Autor>> ObtenerTodos()
        {
            return await _repo.ObtenerTodos();
        }

        public async Task<List<Autor>> BuscarPorNombre(string nombre)
        {
            return await _repo.BuscarPorNombre(nombre);
        }
    }
}
