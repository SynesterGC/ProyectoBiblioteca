using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaService _service;

        public ReservasController(IReservaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var reservas = await _service.ObtenerTodos();
            return Ok(reservas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var reserva = await _service.ObtenerPorId(id);
            if (reserva == null) return NotFound();
            return Ok(reserva);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Reserva reserva)
        {
            await _service.Crear(reserva);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = reserva.ReservaId }, reserva);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Reserva reserva)
        {
            if (id != reserva.ReservaId) return BadRequest();
            await _service.Actualizar(reserva);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.Eliminar(id);
            return NoContent();
        }

        [HttpGet("buscar/estado/{estado}")]
        public async Task<IActionResult> BuscarPorEstado(string estado)
        {
            var reservas = await _service.BuscarPorEstado(estado);
            return Ok(reservas);
        }

        [HttpGet("buscar/fecha-disponibilidad/{fecha}")]
        public async Task<IActionResult> BuscarPorFechaDisponibilidad(string fecha)
        {
            var reservas = await _service.BuscarPorFechaDisponibilidad(fecha);
            return Ok(reservas);
        }

        [HttpGet("buscar/limite/{limite}")]
        public async Task<IActionResult> BuscarPorLimite(int limite)
        {
            var reservas = await _service.BuscarPorLimite(limite);
            return Ok(reservas);
        }

        [HttpGet("buscar/fecha/{fecha}")]
        public async Task<IActionResult> BuscarPorFecha(DateOnly fecha)
        {
            var reservas = await _service.BuscarPorFecha(fecha);
            return Ok(reservas);
        }
    }
}