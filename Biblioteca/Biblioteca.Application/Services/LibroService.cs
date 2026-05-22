using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Services
{
    public class LibroService : ILibroService
    {
        private readonly ILibroRepository _repo;
        public LibroService(ILibroRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(Libro libro)
        {
            await _repo.Crear(libro);
        }

        public async Task Actualizar(Libro libro)
        {
            await _repo.Actualizar(libro);
        }

        public async Task Eliminar(int id)
        {
            await _repo.Eliminar(id);
        }

        public async Task<Libro> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorId(id);
        }

        public async Task<IEnumerable<Libro>> ObtenerTodos()
        {
            return await _repo.ObtenerTodos();
        }

        public async Task<List<Libro>> BuscarPorTitulo(string titulo)
        {
            return await _repo.BuscarPorTitulo(titulo);
        }

        public async Task<List<Libro>> BuscarPorFecha(DateOnly fecha)
        {
            return await _repo.BuscarPorFecha(fecha);
        }

        public async Task<List<Libro>> BuscarPorAutor(int autor)
        {
            return await _repo.BuscarPorAutor(autor);
        }
    }
}
