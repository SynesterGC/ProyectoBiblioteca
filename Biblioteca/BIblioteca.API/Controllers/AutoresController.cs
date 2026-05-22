using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutoresController : ControllerBase
    {
        private readonly IAutorService _service;

        public AutoresController(IAutorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var autors = await _service.ObtenerTodos();
            return Ok(autors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var autor = await _service.ObtenerPorId(id);
            if (autor == null) return NotFound();
            return Ok(autor);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Autor autor)
        {
            await _service.Crear(autor);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = autor.AutorId }, autor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Autor autor)
        {
            if (id != autor.AutorId) return BadRequest();
            await _service.Actualizar(autor);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.Eliminar(id);
            return NoContent();
        }

        [HttpGet("buscar/nombre/{nombre}")]
        public async Task<IActionResult> BuscarPorNombre(string nombre)
        {
            var autors = await _service.BuscarPorNombre(nombre);
            return Ok(autors);
        }
    }
}