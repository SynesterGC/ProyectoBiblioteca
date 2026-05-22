using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrestamosController : ControllerBase
    {
        private readonly IPrestamoService _service;

        public PrestamosController(IPrestamoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var prestamos = await _service.ObtenerTodos();
            return Ok(prestamos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var prestamo = await _service.ObtenerPorId(id);
            if (prestamo == null) return NotFound();
            return Ok(prestamo);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Prestamo prestamo)
        {
            await _service.Crear(prestamo);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = prestamo.PrestamoId }, prestamo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Prestamo prestamo)
        {
            if (id != prestamo.PrestamoId) return BadRequest();
            await _service.Actualizar(prestamo);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.Eliminar(id);
            return NoContent();
        }

        [HttpGet("buscar/fecha-prestamo/{fecha}")]
        public async Task<IActionResult> BuscarPorFechaPrestamo(DateOnly fecha)
        {
            var prestamos = await _service.BuscarPorFechaPrestamo(fecha);
            return Ok(prestamos);
        }

        [HttpGet("buscar/fecha-devolucion/{fecha}")]
        public async Task<IActionResult> BuscarPorFechaDevolucion(DateOnly fecha)
        {
            var prestamos = await _service.BuscarPorFechaDevolucion(fecha);
            return Ok(prestamos);
        }

        [HttpGet("buscar/usuario/{usuarioId}")]
        public async Task<IActionResult> BuscarPorUsuario(int usuarioId)
        {
            var prestamos = await _service.BuscarPorUsuario(usuarioId);
            return Ok(prestamos);
        }


        [HttpGet("buscar/tipo/{tipo}")]
        public async Task<IActionResult> BuscarPorTipoPrestamo(string tipo)
        {
            var prestamos = await _service.BuscarPorTipoPrestamo(tipo);
            return Ok(prestamos);
        }
    }
}