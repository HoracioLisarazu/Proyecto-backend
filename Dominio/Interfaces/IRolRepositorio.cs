using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IRolRepositorio
    {
        Task<IEnumerable<Rol>> ObtenerTodos();
        Task<Rol?> ObtenerPorId(Guid id);
        Task<Rol?> ObtenerPorNombre(string nombre);
        Task Agregar(Rol rol);
        Task Actualizar(Rol rol);
        Task Eliminar(Guid id);
    }
}
