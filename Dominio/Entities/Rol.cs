using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Rol
    {
        [Key]
        public Guid Id { get; set; }

        [Required, StringLength(30, MinimumLength = 3)]
        public string Nombre { get; set; } = null!; // "Administrador" o "Cliente"

        // Relaciones
        public ICollection<Usuario>? Usuarios { get; set; }
    }
}
