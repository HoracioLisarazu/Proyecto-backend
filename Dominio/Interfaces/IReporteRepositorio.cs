using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IReporteRepositorio
    {
        Task<IEnumerable<Reporte>> ObtenerTodos();
        Task<Reporte?> ObtenerPorId(Guid id);
        Task Agregar(Reporte reporte);

        // Reportes personalizados
        Task<IEnumerable<Reserva>> GenerarReportePorFecha(DateTime fecha);
        Task<IEnumerable<Reserva>> GenerarReportePorCliente(Guid clienteId);
        Task<object> GenerarReporteOcupacion();
    }
}
