using Application.Features.DTOs.Auth;
using Application.Features.DTOs.Personas;
using Application.Features.DTOs.Usuarios;
using AutoMapper;
using Core.Entities;

namespace Application.Features.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Ejemplo de mapeo
            CreateMap<Persona, PersonaRequest>();
            CreateMap<Persona, PersonaResponse>();
            CreateMap<Usuario, UsuarioRequest>();
            CreateMap<Usuario, UsuarioResponse>()
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Persona != null ? src.Persona.Nombre : string.Empty))
            .ForMember(dest => dest.Apellido, opt => opt.MapFrom(src => src.Persona != null ? src.Persona.Apellido : string.Empty));
            CreateMap<RegisterRequest, Persona>();
            CreateMap<RegisterRequest, Usuario>();
        }
    }
}