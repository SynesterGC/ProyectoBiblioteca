using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repo;
        public CategoriaService(ICategoriaRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(Categoria categoria)
        {
            await _repo.Crear(categoria);
        }

        public async Task Actualizar(Categoria categoria)
        {
            await _repo.Actualizar(categoria);
        }

        public async Task Eliminar(int id)
        {
            await _repo.Eliminar(id);
        }

        public async Task<Categoria> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorId(id);
        }

        public async Task<IEnumerable<Categoria>> ObtenerTodos()
        {
            return await _repo.ObtenerTodos();
        }

        public async Task<List<Categoria>> BuscarPorTematica(string tematica)
        {
            return await _repo.BuscarPorTematica(tematica);
        }

        public async Task<List<Categoria>> BuscarPorFormato(string formato)
        {
            return await _repo.BuscarPorFormato(formato);
        }

        public async Task<List<Categoria>> BuscarPorClasificacionEdad(string edad)
        {
            return await _repo.BuscarPorClasificacionEdad(edad);
        }
    }
}
