using Microsoft.AspNetCore.Mvc;
using WebAPI1.Models.DTOs;
using WebAPI1.Services;

namespace WebAPI1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedoresController : ControllerBase
    {
        private readonly ProveedorService _proveedorService;

        public ProveedoresController(ProveedorService proveedorService)
        {
            _proveedorService = proveedorService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarProveedores()
        {
            try
            {
                var proveedores = await _proveedorService.ListarProveedoresAsync();
                return Ok(new
                {
                    success = true,
                    message = "Proveedores obtenidos exitosamente",
                    data = proveedores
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
        public async Task<IActionResult> ObtenerProveedorPorId(int id)
        {
            try
            {
                var proveedor = await _proveedorService.ObtenerProveedorPorIdAsync(id);
                if (proveedor == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"El proveedor con Id {id} no existe"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Proveedor obtenido exitosamente",
                    data = proveedor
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
        public async Task<IActionResult> CrearProveedor([FromBody] CreateProveedorDto dto)
        {
            try
            {
                var proveedor = await _proveedorService.CrearProveedorAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Proveedor creado exitosamente",
                    data = proveedor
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
        public async Task<IActionResult> EditarProveedor(int id, [FromBody] UpdateProveedorDto dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "El ID de la URL no coincide con el ID del proveedor"
                    });
                }

                var proveedor = await _proveedorService.EditarProveedorAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Proveedor actualizado exitosamente",
                    data = proveedor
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
        public async Task<IActionResult> EliminarProveedor(int id)
        {
            try
            {
                var proveedor = await _proveedorService.EliminarProveedorAsync(id);
                return Ok(new
                {
                    success = true,
                    message = "Proveedor eliminado exitosamente",
                    data = proveedor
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
