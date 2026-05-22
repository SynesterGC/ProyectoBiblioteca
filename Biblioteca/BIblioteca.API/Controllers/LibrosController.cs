using Biblioteca.Application.Interfaces;
using Biblioteca.Application.IServices;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Biblioteca.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroService _service;

        public LibrosController(ILibroService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            try
            {
                var libros = await _service.ObtenerTodos();
                return Ok(libros);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error, no se pudo obtener todos los libros", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var libro = await _service.ObtenerPorId(id);
                if (libro == null) return NotFound(new { mensaje = $"No se encontro el libro con id {id}" });
                return Ok(libro);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrio un error al encontrar el libro, reintentalo de nuevo", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Libro libro)
        {
            try
            {
                await _service.Crear(libro);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = libro.LibroId }, libro);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrio un error al crear el libro, reintentalo de nuevo", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Libro libro)
        {
            try
            {
                if (id != libro.LibroId) return BadRequest();
                await _service.Actualizar(libro);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrio un error al actualizar el libro, reintentalo de nuevo", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _service.Eliminar(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrio un error al eliminar el libro, reintentalo de nuevo", error = ex.Message });
            }
        }

        [HttpGet("buscar/titulo/{titulo}")]
        public async Task<IActionResult> BuscarPorTitulo(string titulo)
        {
            var libros = await _service.BuscarPorTitulo(titulo);
            return Ok(libros);
        }

        [HttpGet("buscar/fecha/{fecha}")] 
        public async Task<IActionResult> BuscarPorFecha(DateOnly fecha)
        {
            var libros = await _service.BuscarPorFecha(fecha);
            return Ok(libros);
        }

        [HttpGet("buscar/autor/{autorId}")]
        public async Task<IActionResult> BuscarPorAutor(int autorId)
        {
            var libros = await _service.BuscarPorAutor(autorId);
            return Ok(libros);
        }
    }
}