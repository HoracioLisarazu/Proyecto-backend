using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Notificacion
    {
        [Key]
        public Guid Id { get; set; }

        public string? Tipo { get; set; } // Ej: "Confirmación", "Cancelación"
        public string? Mensaje { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        // Relación con Reserva
        public Guid ReservaId { get; set; }

        [ForeignKey(nameof(ReservaId))]
        public Reserva? Reserva { get; set; }
    }
}
