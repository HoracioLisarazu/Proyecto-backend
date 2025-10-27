using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs
{
    public class NotificacionDTO
    {
        public Guid Id { get; set; }

        public string? Tipo { get; set; }          // Ej: Confirmación, Cancelación
        public string? Mensaje { get; set; }       // Texto del mensaje
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        // 🔗 Relación con Reserva
        public Guid ReservaId { get; set; }
    }
}
