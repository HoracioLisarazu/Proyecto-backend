using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs
{
    public class ReservaDTO
    {
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int CantPersonas { get; set; }
        public Guid ClienteId { get; set; }
        public Guid MesaId { get; set; }

        public string Estado { get; set; } = "Reservada";
    }
}

