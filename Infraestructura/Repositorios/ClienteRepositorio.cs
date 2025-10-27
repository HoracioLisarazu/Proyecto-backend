using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private readonly AppDbContext _context;

        public ClienteRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> ObtenerTodos()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente?> ObtenerPorId(Guid id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task Agregar(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Cliente cliente)
        {
            // Verificar si la entidad ya está siendo rastreada
            var entry = _context.Entry(cliente);

            if (entry.State == EntityState.Detached)
            {
                // Si no está rastreada, obtenerla y actualizar sus valores
                var entidadRastreada = await _context.Clientes.FindAsync(cliente.Id);

                if (entidadRastreada != null)
                {
                    _context.Entry(entidadRastreada).CurrentValues.SetValues(cliente);
                }
            }
            else
            {
                // Si ya está rastreada, marcarla como modificada
                entry.State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(Guid id)
        {
            var cliente = await ObtenerPorId(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
        }
    }
}
