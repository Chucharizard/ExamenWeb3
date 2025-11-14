using Microsoft.AspNetCore.Mvc;
using WebAPI1.Models.DTOs;
using WebAPI1.Services;

namespace WebAPI1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaService _categoriaService;

        public CategoriasController(CategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarCategorias()
        {
            try
            {
                var categorias = await _categoriaService.ListarCategoriasAsync();
                return Ok(new
                {
                    success = true,
                    message = "Categorías obtenidas exitosamente",
                    data = categorias
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerCategoriaPorId(int id)
        {
            try
            {
                var categoria = await _categoriaService.ObtenerCategoriaPorIdAsync(id);
                if (categoria == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"La categoría con Id {id} no existe"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Categoría obtenida exitosamente",
                    data = categoria
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearCategoria([FromBody] CreateCategoriaDto dto)
        {
            try
            {
                var categoria = await _categoriaService.CrearCategoriaAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Categoría creada exitosamente",
                    data = categoria
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditarCategoria(int id, [FromBody] UpdateCategoriaDto dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "El ID de la URL no coincide con el ID de la categoría"
                    });
                }

                var categoria = await _categoriaService.EditarCategoriaAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Categoría actualizada exitosamente",
                    data = categoria
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            try
            {
                var categoria = await _categoriaService.EliminarCategoriaAsync(id);
                return Ok(new
                {
                    success = true,
                    message = "Categoría eliminada exitosamente",
                    data = categoria
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
