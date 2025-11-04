using Application.Features.DTOs.Personas;
using Application.Features.DTOs.Usuarios;
using AutoMapper;
using Core.Entities;

namespace Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Persona mappings
            CreateMap<Persona, PersonaResponse>();
            CreateMap<PersonaRequest, Persona>();

            // Usuario mappings - CORREGIDO
            CreateMap<Usuario, UsuarioResponse>()
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Persona != null ? src.Persona.Nombre : string.Empty))
                .ForMember(dest => dest.Apellido, opt => opt.MapFrom(src => src.Persona != null ? src.Persona.Apellido : string.Empty));
                
            CreateMap<UsuarioRequest, Usuario>();
        }
    }
}