using Aplication.DTOs;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepositorio _repo;
        private readonly IMapper _mapper;

        public UsuariosController(IUsuarioRepositorio repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var usuarios = await _repo.ObtenerTodos();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var usuario = await _repo.ObtenerPorId(id);
            if (usuario == null)
                return NotFound("Usuario no encontrado");
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UsuarioDTO dto)
        {
            var usuario = _mapper.Map<Usuario>(dto);
            await _repo.Agregar(usuario);
            return Ok("Usuario creado correctamente");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] UsuarioDTO dto)
        {
            var usuario = await _repo.ObtenerPorId(id);
            if (usuario == null)
                return NotFound("Usuario no encontrado");

            _mapper.Map(dto, usuario);
            await _repo.Actualizar(usuario);
            return Ok("Usuario actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repo.Eliminar(id);
            return Ok("Usuario eliminado correctamente");
        }
    }
}
