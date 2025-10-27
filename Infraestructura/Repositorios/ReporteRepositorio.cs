using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class ReporteRepositorio : IReporteRepositorio
    {
        private readonly AppDbContext _context;

        public ReporteRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reporte>> ObtenerTodos()
        {
            return await _context.Reportes.ToListAsync();
        }

        public async Task<Reporte?> ObtenerPorId(Guid id)
        {
            return await _context.Reportes.FindAsync(id);
        }

        public async Task Agregar(Reporte reporte)
        {
            _context.Reportes.Add(reporte);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Reserva>> GenerarReportePorFecha(DateTime fecha)
        {
            return await _context.Reservas
                .Where(r => r.Fecha == fecha)
                .Include(r => r.Cliente)
                .Include(r => r.Mesa)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GenerarReportePorCliente(Guid clienteId)
        {
            return await _context.Reservas
                .Where(r => r.ClienteId == clienteId)
                .Include(r => r.Mesa)
                .ToListAsync();
        }

        public async Task<object> GenerarReporteOcupacion()
        {
            var datos = await _context.Reservas
                .GroupBy(r => r.Mesa.Numero)
                .Select(g => new
                {
                    Mesa = g.Key,
                    VecesReservada = g.Count()
                })
                .ToListAsync();

            return datos;
        }
    }
}
