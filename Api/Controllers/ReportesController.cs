using Aplication.UseCases;
using Microsoft.AspNetCore.Mvc;
using Dominio.Interfaces;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private readonly GenerarReportes _generarReportes;

        public ReportesController(GenerarReportes generarReportes)
        {
            _generarReportes = generarReportes;
        }

        [HttpGet("ocupacion")]
        public async Task<IActionResult> ReporteOcupacion()
        {
            var resultado = await _generarReportes.ReporteOcupacion();
            return Ok(resultado);
        }

        [HttpGet("por-fecha")]
        public async Task<IActionResult> ReportePorFecha(DateTime fecha)
        {
            var resultado = await _generarReportes.ReportePorFecha(fecha);
            return Ok(resultado);
        }

        [HttpGet("por-cliente/{clienteId}")]
        public async Task<IActionResult> ReportePorCliente(Guid clienteId)
        {
            var resultado = await _generarReportes.ReportePorCliente(clienteId);
            return Ok(resultado);
        }
    }
}
