using Aplication.DTOs;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRolRepositorio _rolRepo;
        private readonly IMapper _mapper;

        public RolesController(IRolRepositorio rolRepo, IMapper mapper)
        {
            _rolRepo = rolRepo;
            _mapper = mapper;
        }

        // 🧾 GET: api/Roles
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var roles = await _rolRepo.ObtenerTodos();
            var dto = _mapper.Map<IEnumerable<RolDTO>>(roles);
            return Ok(dto);
        }

        // 🆕 POST: api/Roles
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] RolDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest("El nombre del rol es obligatorio.");

            var rol = _mapper.Map<Rol>(dto);
            await _rolRepo.Agregar(rol);

            return Ok("✅ Rol agregado correctamente.");
        }
    }
}
