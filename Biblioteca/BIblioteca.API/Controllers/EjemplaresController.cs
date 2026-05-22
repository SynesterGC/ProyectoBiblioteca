using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EjemplaresController : ControllerBase
    {
        private readonly IEjemplarService _service;

        public EjemplaresController(IEjemplarService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var ejemplars = await _service.ObtenerTodos();
            return Ok(ejemplars);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var ejemplar = await _service.ObtenerPorId(id);
            if (ejemplar == null) return NotFound();
            return Ok(ejemplar);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Ejemplar ejemplar)
        {
            await _service.Crear(ejemplar);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = ejemplar.EjemplarId }, ejemplar);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Ejemplar ejemplar)
        {
            if (id != ejemplar.EjemplarId) return BadRequest();
            await _service.Actualizar(ejemplar);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.Eliminar(id);
            return NoContent();
        }

        [HttpGet("buscar/cantidad/{cantidad}")]
        public async Task<IActionResult> BuscarPorCantidad(int cantidad)
        {
            var ejemplars = await _service.BuscarPorCantidad(cantidad);
            return Ok(ejemplars);
        }
    }
}