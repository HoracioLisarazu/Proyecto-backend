using Aplication.DTOs;
using Aplication.UseCases;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaRepositorio _reservaRepo;
        private readonly IMesaRepositorio _mesaRepo;
        private readonly IMapper _mapper;

        public ReservasController(IReservaRepositorio reservaRepo, IMesaRepositorio mesaRepo, IMapper mapper)
        {
            _reservaRepo = reservaRepo;
            _mesaRepo = mesaRepo;
            _mapper = mapper;
        }

        // 🧾 GET: api/Reservas
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var reservas = await _reservaRepo.ObtenerTodas();
            var reservasDTO = _mapper.Map<IEnumerable<ReservaDTO>>(reservas);
            return Ok(reservasDTO);
        }

        // 🔍 GET: api/Reservas/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var reserva = await _reservaRepo.ObtenerPorId(id);
            if (reserva == null)
                return NotFound("Reserva no encontrada.");

            var dto = _mapper.Map<ReservaDTO>(reserva);
            return Ok(dto);
        }

        // 🔍 GET: api/Reservas/cliente/{clienteId}
        [HttpGet("cliente/{clienteId}")]
        public async Task<IActionResult> GetPorCliente(Guid clienteId)
        {
            var reservas = await _reservaRepo.ObtenerPorCliente(clienteId);
            var reservasDTO = _mapper.Map<IEnumerable<ReservaDTO>>(reservas);
            return Ok(reservasDTO);
        }

        // 🆕 POST: api/Reservas
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ReservaDTO dto)
        {
            try
            {
                // Validar que la mesa exista
                var mesa = await _mesaRepo.ObtenerPorId(dto.MesaId);
                if (mesa == null)
                    return BadRequest("La mesa seleccionada no existe.");

                // Validar disponibilidad
                bool existe = await _reservaRepo.ExisteReservaEnHorario(
                    dto.MesaId, dto.Fecha, dto.HoraInicio, dto.HoraFin);

                if (existe)
                    return BadRequest("La mesa no está disponible en ese horario.");

                var reserva = _mapper.Map<Reserva>(dto);
                reserva.Estado = "Reservada";

                await _reservaRepo.Agregar(reserva);

                // Actualizar estado de la mesa
                mesa.Estado = "Reservada";
                await _mesaRepo.Actualizar(mesa);

                var reservaCreada = _mapper.Map<ReservaDTO>(reserva);
                return CreatedAtAction(nameof(GetById), new { id = reserva.Id }, reservaCreada);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        // ✏️ PUT: api/Reservas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] ReservaDTO dto)
        {
            var reserva = await _reservaRepo.ObtenerPorId(id);
            if (reserva == null)
                return NotFound("Reserva no encontrada.");

            _mapper.Map(dto, reserva);
            await _reservaRepo.Actualizar(reserva);
            return Ok("Reserva actualizada correctamente.");
        }

        // ❌ DELETE: api/Reservas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var reserva = await _reservaRepo.ObtenerPorId(id);
            if (reserva == null)
                return NotFound("Reserva no encontrada.");

            // Liberar mesa antes de eliminar
            var mesa = await _mesaRepo.ObtenerPorId(reserva.MesaId);
            if (mesa != null)
            {
                mesa.Estado = "Disponible";
                await _mesaRepo.Actualizar(mesa);
            }

            await _reservaRepo.Eliminar(id);
            return Ok("Reserva eliminada correctamente.");
        }
    }
}
