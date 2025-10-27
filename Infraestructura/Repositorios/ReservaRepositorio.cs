using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class ReservaRepositorio : IReservaRepositorio
    {
        private readonly AppDbContext _context;

        public ReservaRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reserva>> ObtenerTodas()
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Mesa)
                .ToListAsync();
        }

        public async Task<Reserva?> ObtenerPorId(Guid id)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Mesa)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Reserva>> ObtenerPorCliente(Guid clienteId)
        {
            return await _context.Reservas
                .Where(r => r.ClienteId == clienteId)
                .Include(r => r.Mesa)
                .ToListAsync();
        }

        public async Task Agregar(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Reserva reserva)
        {
            var entidadRastreada = await _context.Reservas.FindAsync(reserva.Id);
            if (entidadRastreada != null)
            {
                if (entidadRastreada == reserva)
                {
                    // La entidad ya está rastreada, solo marcarla como modificada
                    _context.Entry(reserva).State = EntityState.Modified;
                }
                else
                {
                    // Actualizar los valores de la entidad rastreada
                    _context.Entry(entidadRastreada).CurrentValues.SetValues(reserva);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task Eliminar(Guid id)
        {
            var reserva = await ObtenerPorId(id);
            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExisteReservaEnHorario(Guid mesaId, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            return await _context.Reservas.AnyAsync(r =>
                r.MesaId == mesaId && r.Fecha == fecha &&
                ((r.HoraInicio <= horaInicio && r.HoraFin > horaInicio) ||
                 (r.HoraInicio < horaFin && r.HoraFin >= horaFin)));
        }
    }
}
