using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class RolRepositorio : IRolRepositorio
    {
        private readonly AppDbContext _context;

        public RolRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rol>> ObtenerTodos()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<Rol?> ObtenerPorId(Guid id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task<Rol?> ObtenerPorNombre(string nombre)
        {
            return await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == nombre);
        }

        public async Task Agregar(Rol rol)
        {
            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Rol rol)
        {
            var entidadRastreada = await _context.Roles.FindAsync(rol.Id);
            if (entidadRastreada != null)
            {
                if (entidadRastreada == rol)
                {
                    // La entidad ya está rastreada, solo marcarla como modificada
                    _context.Entry(rol).State = EntityState.Modified;
                }
                else
                {
                    // Actualizar los valores de la entidad rastreada
                    _context.Entry(entidadRastreada).CurrentValues.SetValues(rol);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task Eliminar(Guid id)
        {
            var rol = await ObtenerPorId(id);
            if (rol != null)
            {
                _context.Roles.Remove(rol);
                await _context.SaveChangesAsync();
            }
        }
    }
}
