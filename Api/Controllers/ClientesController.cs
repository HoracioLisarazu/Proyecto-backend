using Aplication.DTOs;
using Aplication.UseCases;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteRepositorio _repo;
        private readonly IMapper _mapper;
        private readonly RegistrarCliente _registrarCliente;

        public ClientesController(IClienteRepositorio repo, IMapper mapper, RegistrarCliente registrarCliente)
        {
            _repo = repo;
            _mapper = mapper;
            _registrarCliente = registrarCliente;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var clientes = await _repo.ObtenerTodos();
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var cliente = await _repo.ObtenerPorId(id);
            if (cliente == null)
                return NotFound("Cliente no encontrado");
            return Ok(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ClienteDTO dto)
        {
            await _registrarCliente.Ejecutar(dto);
            return Ok("Cliente registrado correctamente");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] ClienteDTO dto)
        {
            var existente = await _repo.ObtenerPorId(id);
            if (existente == null)
                return NotFound("Cliente no encontrado");

            var actualizado = _mapper.Map(dto, existente);
            await _repo.Actualizar(actualizado);
            return Ok("Cliente actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repo.Eliminar(id);
            return Ok("Cliente eliminado correctamente");
        }
    }
}
