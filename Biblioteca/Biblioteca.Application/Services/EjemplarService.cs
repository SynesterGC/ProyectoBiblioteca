using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Application.Services
{
    public class EjemplarService : IEjemplarService
    {
        private readonly IEjemplarRepository _repo;
        public EjemplarService(IEjemplarRepository repo)
        {
            _repo = repo;
        }

        public async Task Crear(Ejemplar ejemplar)
        {
            await _repo.Crear(ejemplar);
        }

        public async Task Actualizar(Ejemplar ejemplar)
        {
            await _repo.Actualizar(ejemplar);
        }

        public async Task Eliminar(int id)
        {
            await _repo.Eliminar(id);
        }

        public async Task<Ejemplar> ObtenerPorId(int id)
        {
            return await _repo.ObtenerPorId(id);
        }

        public async Task<IEnumerable<Ejemplar>> ObtenerTodos()
        {
            return await _repo.ObtenerTodos();
        }

        public async Task<List<Ejemplar>> BuscarPorCantidad(int cantidad)
        {
            return await _repo.BuscarPorCantidad(cantidad);
        }
    }
}
