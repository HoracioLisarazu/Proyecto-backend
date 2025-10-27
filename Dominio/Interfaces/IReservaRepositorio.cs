using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IReservaRepositorio
    {
        Task<IEnumerable<Reserva>> ObtenerTodas();
        Task<Reserva?> ObtenerPorId(Guid id);
        Task<IEnumerable<Reserva>> ObtenerPorCliente(Guid clienteId);
        Task Agregar(Reserva reserva);
        Task Actualizar(Reserva reserva);
        Task Eliminar(Guid id);

        // Validar disponibilidad de mesas
        Task<bool> ExisteReservaEnHorario(Guid mesaId, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin);
    }
}
