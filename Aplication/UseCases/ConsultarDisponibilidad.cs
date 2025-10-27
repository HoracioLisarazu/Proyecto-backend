using Aplication.DTOs;
using AutoMapper;
using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class ConsultarDisponibilidad
    {
        private readonly IMesaRepositorio _mesaRepo;
        private readonly IMapper _mapper;

        public ConsultarDisponibilidad(IMesaRepositorio mesaRepo, IMapper mapper)
        {
            _mesaRepo = mesaRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MesaDTO>> Ejecutar(DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            var mesasDisponibles = await _mesaRepo.ObtenerDisponibles(fecha, horaInicio, horaFin);
            return _mapper.Map<IEnumerable<MesaDTO>>(mesasDisponibles);
        }
    }
}
