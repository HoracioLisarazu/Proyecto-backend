using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class MesaRepositorio : IMesaRepositorio
    {
        private readonly AppDbContext _context;

        public MesaRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Mesa>> ObtenerTodas()
        {
            return await _context.Mesas.ToListAsync();
        }

        public async Task<Mesa?> ObtenerPorId(Guid id)
        {
            return await _context.Mesas.FindAsync(id);
        }

        public async Task<IEnumerable<Mesa>> ObtenerDisponibles(DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            var mesasOcupadas = await _context.Reservas
                .Where(r => r.Fecha == fecha &&
                            ((r.HoraInicio <= horaInicio && r.HoraFin > horaInicio) ||
                             (r.HoraInicio < horaFin && r.HoraFin >= horaFin)))
                .Select(r => r.MesaId)
                .ToListAsync();

            return await _context.Mesas
                .Where(m => !mesasOcupadas.Contains(m.Id))
                .ToListAsync();
        }

        public async Task Agregar(Mesa mesa)
        {
            _context.Mesas.Add(mesa);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Mesa mesa)
        {
            var entidadRastreada = await _context.Mesas.FindAsync(mesa.Id);
            if (entidadRastreada != null)
            {
                if (entidadRastreada == mesa)
                {
                    // La entidad ya está rastreada, solo marcarla como modificada
                    _context.Entry(mesa).State = EntityState.Modified;
                }
                else
                {
                    // Actualizar los valores de la entidad rastreada
                    _context.Entry(entidadRastreada).CurrentValues.SetValues(mesa);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task Eliminar(Guid id)
        {
            var mesa = await ObtenerPorId(id);
            if (mesa != null)
            {
                _context.Mesas.Remove(mesa);
                await _context.SaveChangesAsync();
            }
        }
    }
}
