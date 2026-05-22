using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces
{
    public interface IUsuarioRepository
    {
        Task Crear(Usuario usuario);
        Task Actualizar(Usuario usuario);
        Task Eliminar(int id);
        Task<Usuario> ObtenerPorId(int id);
        Task<IEnumerable<Usuario>> ObtenerTodos();
        Task<List<Usuario>> BuscarPorEmail(string email);
        Task<List<Usuario>> BuscarPorNombre(string nombre);
        Task<List<Usuario>> BuscarPorTelefono(string telefono);

    }
}
