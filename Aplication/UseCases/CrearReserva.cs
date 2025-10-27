using Aplication.DTOs;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class CrearReserva
    {
        private readonly IReservaRepositorio _reservaRepo;
        private readonly IMesaRepositorio _mesaRepo;
        private readonly IMapper _mapper;

        public CrearReserva(IReservaRepositorio reservaRepo, IMesaRepositorio mesaRepo, IMapper mapper)
        {
            _reservaRepo = reservaRepo;
            _mesaRepo = mesaRepo;
            _mapper = mapper;
        }

        public async Task Ejecutar(ReservaDTO dto)
        {
            // Validar disponibilidad
            bool existe = await _reservaRepo.ExisteReservaEnHorario(dto.MesaId, dto.Fecha, dto.HoraInicio, dto.HoraFin);
            if (existe)
                throw new Exception("La mesa seleccionada no está disponible en ese horario.");

            var reserva = _mapper.Map<Reserva>(dto);
            await _reservaRepo.Agregar(reserva);

            // Cambiar estado de la mesa a Reservada
            var mesa = await _mesaRepo.ObtenerPorId(dto.MesaId);
            if (mesa != null)
            {
                mesa.Estado = "Reservada";
                await _mesaRepo.Actualizar(mesa);
            }
        }
    }
}
