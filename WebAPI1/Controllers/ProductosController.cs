using Microsoft.AspNetCore.Mvc;
using WebAPI1.Models.DTOs;
using WebAPI1.Services;

namespace WebAPI1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ProductoService _productoService;

        public ProductosController(ProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarProductos()
        {
            try
            {
                var productos = await _productoService.ListarProductosAsync();
                return Ok(new
                {
                    success = true,
                    message = "Productos obtenidos exitosamente",
                    data = productos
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
        public async Task<IActionResult> CrearProducto([FromBody] CreateProductoDto dto)
        {
            try
            {
                var producto = await _productoService.CrearProductoAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Producto creado exitosamente",
                    data = producto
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
        public async Task<IActionResult> EditarProducto(int id, [FromBody] UpdateProductoDto dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "El ID de la URL no coincide con el ID del producto"
                    });
                }

                var producto = await _productoService.EditarProductoAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Producto actualizado exitosamente",
                    data = producto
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
        public async Task<IActionResult> EliminarProducto(int id)
        {
            try
            {
                var producto = await _productoService.EliminarProductoAsync(id);
                return Ok(new
                {
                    success = true,
                    message = "Producto eliminado exitosamente",
                    data = producto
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

        [HttpGet("ordenar-por-categoria")]
        public async Task<IActionResult> OrdenarPorCategoria()
        {
            try
            {
                var productos = await _productoService.OrdenarProductosPorCategoriaAsync();
                return Ok(new
                {
                    success = true,
                    message = "Productos ordenados por categoría",
                    data = productos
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


        [HttpGet("buscar/{nombre}")]
        public async Task<IActionResult> BuscarPorNombre(string nombre)
        {
            try
            {
                var productos = await _productoService.BuscarProductosPorNombreAsync(nombre);
                return Ok(new
                {
                    success = true,
                    message = $"Búsqueda completada. Se encontraron {productos.Count} producto(s)",
                    data = productos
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


        [HttpGet("proveedor/{idProveedor}")]
        public async Task<IActionResult> ListarPorProveedor(int idProveedor)
        {
            try
            {
                var productos = await _productoService.ListarProductosPorProveedorAsync(idProveedor);
                return Ok(new
                {
                    success = true,
                    message = $"Se encontraron {productos.Count} producto(s) del proveedor",
                    data = productos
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
        public async Task<IActionResult> ObtenerProductoPorId(int id)
        {
            try
            {
                var producto = await _productoService.ObtenerProductoPorIdAsync(id);
                if (producto == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"El producto con Id {id} no existe"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Producto obtenido exitosamente",
                    data = producto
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
