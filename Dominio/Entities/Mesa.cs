using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Mesa
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public int Numero { get; set; }

        [Range(1, 20)]
        public int Capacidad { get; set; }

        [StringLength(50)]
        public string Ubicacion { get; set; } = null!;

        [StringLength(15)]
        public string Estado { get; set; } = "Disponible"; // Disponible, Reservada, Ocupada

        // Relaciones
        public ICollection<Reserva>? Reservas { get; set; }
    }
}
