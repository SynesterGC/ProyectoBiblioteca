using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var categorias = await _service.ObtenerTodos();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var categoria = await _service.ObtenerPorId(id);
            if (categoria == null) return NotFound();
            return Ok(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Categoria categoria)
        {
            await _service.Crear(categoria);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = categoria.CategoriaId }, categoria);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Categoria categoria)
        {
            if (id != categoria.CategoriaId) return BadRequest();
            await _service.Actualizar(categoria);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.Eliminar(id);
            return NoContent();
        }

        [HttpGet("buscar/tematica/{tematica}")]
        public async Task<IActionResult> BuscarPorTematica(string tematica)
        {
            var categorias = await _service.BuscarPorTematica(tematica);
            return Ok(categorias);
        }

        [HttpGet("buscar/formato/{formato}")]
        public async Task<IActionResult> BuscarPorFormato(string formato)
        {
            var categorias = await _service.BuscarPorFormato(formato);
            return Ok(categorias);
        }

        [HttpGet("buscar/edad/{edad}")]
        public async Task<IActionResult> BuscarPorClasificacionEdad(string edad)
        {
            var categorias = await _service.BuscarPorClasificacionEdad(edad);
            return Ok(categorias);
        }
    }
}