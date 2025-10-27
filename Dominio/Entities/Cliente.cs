using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Cliente
    {
        [Key]
        public Guid Id { get; set; }

        [Required, StringLength(30, MinimumLength = 2)]
        public string Nombre { get; set; } = null!;

        [Required, StringLength(30, MinimumLength = 2)]
        public string Apellido { get; set; } = null!;

        [Required, StringLength(15, MinimumLength = 7)]
        public string Telefono { get; set; } = null!;

        [Required, EmailAddress]
        public string Correo { get; set; } = null!;

        [StringLength(100)]
        public string? Direccion { get; set; }

        // Relaciones
        public ICollection<Reserva>? Reservas { get; set; }
    }
}
