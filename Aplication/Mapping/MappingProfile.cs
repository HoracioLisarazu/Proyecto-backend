using AutoMapper;
using Aplication.DTOs;
using Dominio.Entities;

namespace Aplication.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // 🧍 CLIENTE
            CreateMap<Cliente, ClienteDTO>().ReverseMap();

            // 🍽️ MESA
            CreateMap<Mesa, MesaDTO>().ReverseMap();

            // 📆 RESERVA (simplificada)
            CreateMap<Reserva, ReservaDTO>().ReverseMap();

            // 👤 USUARIO
            CreateMap<Usuario, UsuarioDTO>()
                .ForMember(dest => dest.Rol,
                    opt => opt.MapFrom(src => src.Rol != null ? src.Rol.Nombre : null))
                .ReverseMap()
                .ForMember(dest => dest.Rol, opt => opt.Ignore());

            // 🧩 ROL
            CreateMap<Rol, RolDTO>().ReverseMap();

            // ✉️ NOTIFICACIÓN
            // No usar ReverseMap aquí, porque Notificacion tiene una relación con Reserva (objeto → Guid)
            CreateMap<Notificacion, NotificacionDTO>()
            .ForMember(dest => dest.ReservaId, opt => opt.MapFrom(src => src.ReservaId))
            .ReverseMap()
            .ForMember(dest => dest.Reserva, opt => opt.Ignore());
        }
    }
}
