using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Reserva
    {
        [Key]
        public Guid Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        [Range(1, 20)]
        public int CantPersonas { get; set; }

        [StringLength(15)]
        public string Estado { get; set; } = "Reservada";

        // Claves foráneas
        [Required]
        public Guid ClienteId { get; set; }

        [ForeignKey(nameof(ClienteId))]
        public Cliente Cliente { get; set; } = null!;

        [Required]
        public Guid MesaId { get; set; }

        [ForeignKey(nameof(MesaId))]
        public Mesa Mesa { get; set; } = null!;

        // Relación con Notificaciones
        public ICollection<Notificacion>? Notificaciones { get; set; }
    }
}
