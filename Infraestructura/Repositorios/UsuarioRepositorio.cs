using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly AppDbContext _context;

        public UsuarioRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodos()
        {
            return await _context.Usuarios.Include(u => u.Rol).ToListAsync();
        }

        public async Task<Usuario?> ObtenerPorId(Guid id)
        {
            return await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario?> ObtenerPorCorreo(string correo)
        {
            return await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Correo == correo);
        }

        public async Task Agregar(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Usuario usuario)
        {
            var entidadRastreada = await _context.Usuarios.FindAsync(usuario.Id);
            if (entidadRastreada != null)
            {
                if (entidadRastreada == usuario)
                {
                    // La entidad ya está rastreada, solo marcarla como modificada
                    _context.Entry(usuario).State = EntityState.Modified;
                }
                else
                {
                    // Actualizar los valores de la entidad rastreada
                    _context.Entry(entidadRastreada).CurrentValues.SetValues(usuario);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task Eliminar(Guid id)
        {
            var usuario = await ObtenerPorId(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
        }
    }
}
