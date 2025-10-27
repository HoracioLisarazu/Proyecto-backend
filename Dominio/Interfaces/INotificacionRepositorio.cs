using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface INotificacionRepositorio
    {
        Task<IEnumerable<Notificacion>> ObtenerTodas();
        Task<Notificacion?> ObtenerPorId(Guid id);
        Task Agregar(Notificacion notificacion);
        Task Eliminar(Guid id);
    }
}
