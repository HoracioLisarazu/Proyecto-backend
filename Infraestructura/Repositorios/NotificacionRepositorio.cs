using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class NotificacionRepositorio : INotificacionRepositorio
    {
        private readonly AppDbContext _context;

        public NotificacionRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notificacion>> ObtenerTodas()
        {
            return await _context.Notificaciones
                .Include(n => n.Reserva)
                .ThenInclude(r => r.Cliente)
                .ToListAsync();
        }

        public async Task<Notificacion?> ObtenerPorId(Guid id)
        {
            return await _context.Notificaciones
                .Include(n => n.Reserva)
                .ThenInclude(r => r.Cliente)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task Agregar(Notificacion notificacion)
        {
            _context.Notificaciones.Add(notificacion);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(Guid id)
        {
            var notificacion = await ObtenerPorId(id);
            if (notificacion != null)
            {
                _context.Notificaciones.Remove(notificacion);
                await _context.SaveChangesAsync();
            }
        }
    }
}