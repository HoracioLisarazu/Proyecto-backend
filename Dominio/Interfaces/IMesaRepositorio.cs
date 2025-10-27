using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IMesaRepositorio
    {
        Task<IEnumerable<Mesa>> ObtenerTodas();
        Task<Mesa?> ObtenerPorId(Guid id);
        Task<IEnumerable<Mesa>> ObtenerDisponibles(DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin);
        Task Agregar(Mesa mesa);
        Task Actualizar(Mesa mesa);
        Task Eliminar(Guid id);
    }
}
