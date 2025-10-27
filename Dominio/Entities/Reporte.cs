using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Reporte
    {
        [Key]
        public Guid Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaGeneracion { get; set; } = DateTime.Now;

        [Required, StringLength(30)]
        public string Tipo { get; set; } = null!; // PorCliente, PorFecha, Ocupacion

        [Required, StringLength(500)]
        public string Contenido { get; set; } = null!;
    }
}
