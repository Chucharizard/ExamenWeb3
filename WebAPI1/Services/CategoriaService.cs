using Microsoft.EntityFrameworkCore;
using WebAPI1.Data;
using WebAPI1.Models;
using WebAPI1.Models.DTOs;

namespace WebAPI1.Services
{
    public class CategoriaService
    {
        private readonly AppDbContext _context;

        public CategoriaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> ListarCategoriasAsync()
        {
            return await _context.Categorias
                .Include(c => c.Productos)
                .ToListAsync();
        }


        public async Task<Categoria> CrearCategoriaAsync(CreateCategoriaDto dto)
        {

            var categoriaExiste = await _context.Categorias
                .AnyAsync(c => c.Nombre.ToLower() == dto.Nombre.ToLower());

            if (categoriaExiste)
            {
                throw new Exception($"Ya existe una categoría con el nombre '{dto.Nombre}'");
            }

            var categoria = new Categoria
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return categoria;
        }

        public async Task<Categoria> EditarCategoriaAsync(UpdateCategoriaDto dto)
        {
            var categoria = await _context.Categorias.FindAsync(dto.Id);
            if (categoria == null)
            {
                throw new Exception($"La categoría con Id {dto.Id} no existe");
            }

            var nombreDuplicado = await _context.Categorias
                .AnyAsync(c => c.Nombre.ToLower() == dto.Nombre.ToLower() && c.Id != dto.Id);

            if (nombreDuplicado)
            {
                throw new Exception($"Ya existe otra categoría con el nombre '{dto.Nombre}'");
            }

            categoria.Nombre = dto.Nombre;
            categoria.Descripcion = dto.Descripcion;

            await _context.SaveChangesAsync();

            return categoria;
        }

        public async Task<Categoria> EliminarCategoriaAsync(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
            {
                throw new Exception($"La categoría con Id {id} no existe");
            }

            if (categoria.Productos.Any())
            {
                throw new Exception($"No se puede eliminar la categoría '{categoria.Nombre}' porque tiene {categoria.Productos.Count} producto(s) asociado(s)");
            }

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();

            return categoria;
        }

       
        public async Task<Categoria?> ObtenerCategoriaPorIdAsync(int id)
        {
            return await _context.Categorias
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
