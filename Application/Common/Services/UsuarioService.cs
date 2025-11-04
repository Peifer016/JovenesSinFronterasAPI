using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.DTOs.Personas;
using Application.Features.DTOs.Usuarios;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Application.Features.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPersonaRepository _personaRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UsuarioService> _logger;
        private readonly IValidator<UsuarioRequest> _validator;


        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            IPersonaRepository personaRepository,
            IMapper mapper,
            ILogger<UsuarioService> logger,
            IValidator<UsuarioRequest> validator)
        {
            _usuarioRepository = usuarioRepository;
            _personaRepository = personaRepository;
            _mapper = mapper;
            _logger = logger;
            _validator = validator;
        }

        public async Task<BaseResponse<IEnumerable<UsuarioResponse>>> GetAllAsync()
        {
            var response = new BaseResponse<IEnumerable<UsuarioResponse>>();
            try
            {
                var usuarios = await _usuarioRepository.GetAsync();
                response.Data = _mapper.Map<IEnumerable<UsuarioResponse>>(usuarios);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al obtener los usuarios.";
                _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        public async Task<BaseResponse<UsuarioResponse>> GetByIdAsync(int id)
        {
            var response = new BaseResponse<UsuarioResponse>();
            try
            {
                var usuario = await _usuarioRepository.GetAsync(id);
                response.Data = _mapper.Map<UsuarioResponse>(usuario);
                response.Success = response.Data != null;
                
                if (!response.Success)
                    response.ErrorMessage = $"Usuario con ID {id} no encontrado";
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al obtener el usuario.";
                _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        public async Task<BaseResponse<UsuarioResponse>> CreateAsync(UsuarioRequest request)
        {
            var response = new BaseResponse<UsuarioResponse>();
            try
            {
                // Validar request
                var validationResult = await _validator.ValidateAsync(request);
                if (!validationResult.IsValid)
                {
                    response.ErrorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    return response;
                }

                // Verificar si ya existe un usuario con el mismo nombre de usuario
                var existingUsuario = await _usuarioRepository.GetByNombreUsuarioAsync(request.NombreUsuario);
                if (existingUsuario != null)
                {
                    response.ErrorMessage = "Ya existe un usuario con este nombre de usuario.";
                    return response;
                }

                // Verificar que la persona exista
                var persona = await _personaRepository.GetAsync(request.PersonaId);
                if (persona == null)
                {
                    response.ErrorMessage = "La persona especificada no existe.";
                    return response;
                }

                // Verificar que la persona no tenga ya un usuario asociado
                var usuarioExistente = await _usuarioRepository.GetByPersonaIdAsync(request.PersonaId);
                if (usuarioExistente != null)
                {
                    response.ErrorMessage = "Esta persona ya tiene un usuario asociado.";
                    return response;
                }

                // Crear usuario
                var usuario = _mapper.Map<Usuario>(request);
                var usuarioCreado = await _usuarioRepository.AddAsync(usuario);
                
                // Obtener el usuario con datos de persona
                var usuarioCompleto = await _usuarioRepository.GetAsync(usuarioCreado);
                response.Data = _mapper.Map<UsuarioResponse>(usuarioCompleto);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al crear el usuario.";
                _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        public async Task<BaseResponse> UpdateAsync(int id, UsuarioRequest requestDto)
        {
            var response = new BaseResponse();
            try
            {
                var validationResult = await _validator.ValidateAsync(requestDto);
                if (!validationResult.IsValid)
                {
                    response.ErrorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    return response;
                }

                var usuario = await _usuarioRepository.GetAsync(id);
                if (usuario is null)
                {
                    response.ErrorMessage = "No se encontró el usuario";
                    return response;
                }

                // Verificar si el nombre de usuario ya existe (excluyendo el actual)
                if (usuario.NombreUsuario != requestDto.NombreUsuario)
                {
                    var existingUsuario = await _usuarioRepository.FindAsync(u => u.NombreUsuario == requestDto.NombreUsuario && u.Id != id);
                    if (existingUsuario.Any())
                    {
                        response.ErrorMessage = "Ya existe otro usuario con este nombre de usuario.";
                        return response;
                    }
                }

                // Verificar si se cambió la persona
                if (usuario.IdPersona != requestDto.PersonaId)
                {
                    // Verificar que la nueva persona exista
                    var persona = await _personaRepository.GetAsync(requestDto.PersonaId);
                    if (persona == null)
                    {
                        response.ErrorMessage = "La persona especificada no existe.";
                        return response;
                    }

                    // Verificar que la nueva persona no tenga ya un usuario
                    var usuarioExistente = await _usuarioRepository.FindAsync(u => u.IdPersona == requestDto.PersonaId && u.Id != id);
                    if (usuarioExistente.Any())
                    {
                        response.ErrorMessage = "La nueva persona ya tiene un usuario asociado.";
                        return response;
                    }
                }

                _mapper.Map(requestDto, usuario);
                usuario.FechaModificacion = DateTime.Now;
                await _usuarioRepository.UpdateAsync();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al actualizar el usuario.";
                _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        public async Task<BaseResponse> DeleteAsync(int id)
        {
            var response = new BaseResponse();
            try
            {
                await _usuarioRepository.DeleteAsync(id);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al eliminar el usuario.";
                _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        
    }
}