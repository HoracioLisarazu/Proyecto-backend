using Aplication.DTOs;
using Aplication.UseCases;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MesasController : ControllerBase
    {
        private readonly IMesaRepositorio _repo;
        private readonly ConsultarDisponibilidad _consultarDisponibilidad;
        private readonly IMapper _mapper;

        public MesasController(IMesaRepositorio repo, ConsultarDisponibilidad consultarDisponibilidad, IMapper mapper)
        {
            _repo = repo;
            _consultarDisponibilidad = consultarDisponibilidad;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var mesas = await _repo.ObtenerTodas();
            return Ok(mesas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var mesa = await _repo.ObtenerPorId(id);
            if (mesa == null)
                return NotFound("Mesa no encontrada");
            return Ok(mesa);
        }

        [HttpGet("disponibles")]
        public async Task<IActionResult> GetDisponibles(DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            var disponibles = await _consultarDisponibilidad.Ejecutar(fecha, horaInicio, horaFin);
            return Ok(disponibles);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MesaDTO dto)
        {
            var mesa = _mapper.Map<Dominio.Entities.Mesa>(dto);
            await _repo.Agregar(mesa);
            return Ok("Mesa registrada correctamente");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] MesaDTO dto)
        {
            var mesa = await _repo.ObtenerPorId(id);
            if (mesa == null)
                return NotFound("Mesa no encontrada");

            _mapper.Map(dto, mesa);
            await _repo.Actualizar(mesa);
            return Ok("Mesa actualizada correctamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repo.Eliminar(id);
            return Ok("Mesa eliminada correctamente");
        }
    }
}
