using Microsoft.EntityFrameworkCore;
using WebAPI1.Data;
using WebAPI1.Models;
using WebAPI1.Models.DTOs;

namespace WebAPI1.Services
{
    public class ProductoService
    {
        private readonly AppDbContext _context;

        public ProductoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ListarProductosAsync()
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .ToListAsync();
        }


        public async Task<Producto> CrearProductoAsync(CreateProductoDto dto)
        {

            var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == dto.IdCategoria);
            if (!categoriaExiste)
            {
                throw new Exception($"La categoría con Id {dto.IdCategoria} no existe");
            }

            if (dto.IdProveedor.HasValue)
            {
                var proveedorExiste = await _context.Proveedores.AnyAsync(p => p.Id == dto.IdProveedor.Value);
                if (!proveedorExiste)
                {
                    throw new Exception($"El proveedor con Id {dto.IdProveedor} no existe");
                }
            }

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                DescripcionCorta = dto.DescripcionCorta,
                Precio = dto.Precio,
                Stock = dto.Stock,
                IdCategoria = dto.IdCategoria,
                IdProveedor = dto.IdProveedor
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            await _context.Entry(producto).Reference(p => p.Categoria).LoadAsync();
            if (producto.IdProveedor.HasValue)
            {
                await _context.Entry(producto).Reference(p => p.Proveedor).LoadAsync();
            }

            return producto;
        }

        public async Task<Producto> EditarProductoAsync(UpdateProductoDto dto)
        {
            var producto = await _context.Productos.FindAsync(dto.Id);
            if (producto == null)
            {
                throw new Exception($"El producto con Id {dto.Id} no existe");
            }

            // Validar que la categoría existe
            var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == dto.IdCategoria);
            if (!categoriaExiste)
            {
                throw new Exception($"La categoría con Id {dto.IdCategoria} no existe");
            }

            if (dto.IdProveedor.HasValue)
            {
                var proveedorExiste = await _context.Proveedores.AnyAsync(p => p.Id == dto.IdProveedor.Value);
                if (!proveedorExiste)
                {
                    throw new Exception($"El proveedor con Id {dto.IdProveedor} no existe");
                }
            }

            producto.Nombre = dto.Nombre;
            producto.DescripcionCorta = dto.DescripcionCorta;
            producto.Precio = dto.Precio;
            producto.Stock = dto.Stock;
            producto.IdCategoria = dto.IdCategoria;
            producto.IdProveedor = dto.IdProveedor;

            await _context.SaveChangesAsync();

            await _context.Entry(producto).Reference(p => p.Categoria).LoadAsync();
            if (producto.IdProveedor.HasValue)
            {
                await _context.Entry(producto).Reference(p => p.Proveedor).LoadAsync();
            }

            return producto;
        }
        public async Task<Producto> EliminarProductoAsync(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
            {
                throw new Exception($"El producto con Id {id} no existe");
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return producto;
        }

        public async Task<List<Producto>> OrdenarProductosPorCategoriaAsync()
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .OrderBy(p => p.Categoria!.Nombre)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<List<Producto>> BuscarProductosPorNombreAsync(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return new List<Producto>();
            }

            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.Nombre.Contains(nombre))
                .ToListAsync();
        }


        public async Task<List<Producto>> ListarProductosPorProveedorAsync(int idProveedor)
        {
          
            var proveedorExiste = await _context.Proveedores.AnyAsync(p => p.Id == idProveedor);
            if (!proveedorExiste)
            {
                throw new Exception($"El proveedor con Id {idProveedor} no existe");
            }

            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.IdProveedor == idProveedor)
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerProductoPorIdAsync(int id)
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
