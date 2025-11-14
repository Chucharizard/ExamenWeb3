using Microsoft.EntityFrameworkCore;
using WebAPI1.Data;
using WebAPI1.Models;
using WebAPI1.Models.DTOs;

namespace WebAPI1.Services
{
    public class ProveedorService
    {
        private readonly AppDbContext _context;

        public ProveedorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Proveedor>> ListarProveedoresAsync()
        {
            return await _context.Proveedores
                .Include(p => p.Productos)
                .ToListAsync();
        }

        public async Task<Proveedor> CrearProveedorAsync(CreateProveedorDto dto)
        {

            var proveedorExiste = await _context.Proveedores
                .AnyAsync(p => p.RazonSocial.ToLower() == dto.RazonSocial.ToLower());

            if (proveedorExiste)
            {
                throw new Exception($"Ya existe un proveedor con la razón social '{dto.RazonSocial}'");
            }

            var proveedor = new Proveedor
            {
                RazonSocial = dto.RazonSocial,
                Contacto = dto.Contacto
            };

            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            return proveedor;
        }

        public async Task<Proveedor> EditarProveedorAsync(UpdateProveedorDto dto)
        {
            var proveedor = await _context.Proveedores.FindAsync(dto.Id);
            if (proveedor == null)
            {
                throw new Exception($"El proveedor con Id {dto.Id} no existe");
            }

            var razonSocialDuplicada = await _context.Proveedores
                .AnyAsync(p => p.RazonSocial.ToLower() == dto.RazonSocial.ToLower() && p.Id != dto.Id);

            if (razonSocialDuplicada)
            {
                throw new Exception($"Ya existe otro proveedor con la razón social '{dto.RazonSocial}'");
            }

            proveedor.RazonSocial = dto.RazonSocial;
            proveedor.Contacto = dto.Contacto;

            await _context.SaveChangesAsync();

            return proveedor;
        }

        public async Task<Proveedor> EliminarProveedorAsync(int id)
        {
            var proveedor = await _context.Proveedores
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor == null)
            {
                throw new Exception($"El proveedor con Id {id} no existe");
            }

            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();

            return proveedor;
        }

        public async Task<Proveedor?> ObtenerProveedorPorIdAsync(int id)
        {
            return await _context.Proveedores
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
