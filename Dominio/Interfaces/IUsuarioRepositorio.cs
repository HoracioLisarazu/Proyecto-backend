using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<IEnumerable<Usuario>> ObtenerTodos();
        Task<Usuario?> ObtenerPorId(Guid id);
        Task<Usuario?> ObtenerPorCorreo(string correo);
        Task Agregar(Usuario usuario);
        Task Actualizar(Usuario usuario);
        Task Eliminar(Guid id);
    }
}
