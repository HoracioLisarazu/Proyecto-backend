using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class GenerarReportes
    {
        private readonly IReporteRepositorio _repo;

        public GenerarReportes(IReporteRepositorio repo)
        {
            _repo = repo;
        }

        // Reporte de ocupación general
        public async Task<object> ReporteOcupacion()
        {
            return await _repo.GenerarReporteOcupacion();
        }

        // Reporte por fecha específica
        public async Task<object> ReportePorFecha(DateTime fecha)
        {
            return await _repo.GenerarReportePorFecha(fecha);
        }

        // ✅ Reporte por cliente (ajustado a GUID)
        public async Task<object> ReportePorCliente(Guid clienteId)
        {
            return await _repo.GenerarReportePorCliente(clienteId);
        }
    }
}