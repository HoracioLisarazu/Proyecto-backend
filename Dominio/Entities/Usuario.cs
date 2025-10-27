using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Usuario
    {
        [Key]
        public Guid Id { get; set; }

        [Required, StringLength(30, MinimumLength = 2)]
        public string Nombre { get; set; } = null!;

        [Required, StringLength(30, MinimumLength = 2)]
        public string Apellido { get; set; } = null!;

        [Required, EmailAddress]
        public string Correo { get; set; } = null!;

        [Required, StringLength(100, MinimumLength = 6)]
        public string Contraseña { get; set; } = null!;

        [Required]
        public Guid RolId { get; set; }

        [ForeignKey(nameof(RolId))]
        public Rol Rol { get; set; } = null!;
    }
}
