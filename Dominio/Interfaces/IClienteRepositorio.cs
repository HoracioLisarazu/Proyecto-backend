using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IClienteRepositorio
    {
        Task<IEnumerable<Cliente>> ObtenerTodos();
        Task<Cliente?> ObtenerPorId(Guid id);
        Task Agregar(Cliente cliente);
        Task Actualizar(Cliente cliente);
        Task Eliminar(Guid id);
    }
}
