using Aplication.DTOs;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificacionesController : ControllerBase
    {
        private readonly INotificacionRepositorio _notificacionRepo;
        private readonly IReservaRepositorio _reservaRepo;
        private readonly IMapper _mapper;

        public NotificacionesController(
            INotificacionRepositorio notificacionRepo,
            IReservaRepositorio reservaRepo,
            IMapper mapper)
        {
            _notificacionRepo = notificacionRepo;
            _reservaRepo = reservaRepo;
            _mapper = mapper;
        }

        // 🧾 GET: api/Notificaciones
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var notificaciones = await _notificacionRepo.ObtenerTodas();
            var dto = _mapper.Map<IEnumerable<NotificacionDTO>>(notificaciones);
            return Ok(dto);
        }

        // 🆕 POST: api/Notificaciones
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] NotificacionDTO dto)
        {
            // ✅ Verificar que la reserva exista
            var reserva = await _reservaRepo.ObtenerPorId(dto.ReservaId);
            if (reserva == null)
                return BadRequest("La reserva asociada no existe.");

            // ✅ Crear y guardar la notificación
            var notificacion = _mapper.Map<Notificacion>(dto);
            notificacion.Fecha = DateTime.UtcNow;

            await _notificacionRepo.Agregar(notificacion);

            // ✅ (Opcional) Mostrar a qué cliente pertenece
            var cliente = reserva.Cliente;
            if (cliente != null)
            {
                Console.WriteLine($"📨 Notificación para {cliente.Nombre} ({cliente.Correo})");
            }

            return Ok("✅ Notificación guardada correctamente.");
        }
    }
}
