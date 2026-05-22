using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuariosController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var usuarios = await _service.ObtenerTodos();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var usuario = await _service.ObtenerPorId(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Usuario usuario)
        {
            await _service.Crear(usuario);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = usuario.UsuarioId }, usuario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Usuario usuario)
        {
            if (id != usuario.UsuarioId) return BadRequest();
            await _service.Actualizar(usuario);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.Eliminar(id);
            return NoContent();
        }

        [HttpGet("buscar/email/{email}")]
        public async Task<IActionResult> BuscarPorEmail(string email)
        {
            var usuarios = await _service.BuscarPorEmail(email);
            return Ok(usuarios);
        }

        [HttpGet("buscar/nombre/{nombre}")]
        public async Task<IActionResult> BuscarPorNombre(string nombre)
        {
            var usuarios = await _service.BuscarPorNombre(nombre);
            return Ok(usuarios);
        }

        [HttpGet("buscar/telefono/{telefono}")]
        public async Task<IActionResult> BuscarPorTelefono(string telefono)
        {
            var usuarios = await _service.BuscarPorTelefono(telefono);
            return Ok(usuarios);
        }
    }
}