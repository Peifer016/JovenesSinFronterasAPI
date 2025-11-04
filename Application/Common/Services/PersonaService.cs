using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.DTOs.Personas;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Application.Features.Services
{
    public class PersonaService: IPersonaService
    {
        private readonly IPersonaRepository _personaRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<PersonaService> _logger;
        private readonly IValidator<PersonaRequest> _validator;

        public PersonaService(
        IPersonaRepository personaRepository,
        IMapper mapper,
        ILogger<PersonaService> logger,
        IValidator<PersonaRequest> validator)
        {
            _personaRepository = personaRepository;
            _mapper = mapper;
            _logger = logger;
            _validator = validator;
        }

    public async Task<BaseResponse<IEnumerable<PersonaResponse>>> GetAllAsync()
    {
        var response = new BaseResponse<IEnumerable<PersonaResponse>>();
        try
        {
            response.Data = _mapper.Map<IEnumerable<PersonaResponse>>(await _personaRepository.GetAsync());
            response.Success = true;
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Ocurrió un error al obtener las personas.";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }
        return response;
    }

    public async Task<BaseResponse<PersonaResponse>> GetByIdAsync(int id)
    {
        var response = new BaseResponse<PersonaResponse>();
        try
        {
            response.Data = _mapper.Map<PersonaResponse>(await _personaRepository.GetAsync(id));
            response.Success = response.Data != null;
            
            if (!response.Success)
                response.ErrorMessage = $"Persona con ID {id} no encontrada";
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Ocurrió un error al obtener la persona.";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }
        return response;
    }

    public async Task<BaseResponse<PersonaResponse>> CreateAsync(PersonaRequest request)
    {
        var response = new BaseResponse<PersonaResponse>();
        try
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                response.ErrorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                return response;
            }

            var existingPersona = await _personaRepository.GetByEmailAsync(request.Email);
            if (existingPersona != null)
            {
                response.ErrorMessage = "Ya existe una persona con este email.";
                return response;
            }

            response.Data = _mapper.Map<PersonaResponse>(await _personaRepository.GetAsync(
                await _personaRepository.AddAsync(_mapper.Map<Persona>(request))));
            response.Success = true;
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Ocurrió un error al crear la persona.";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }
        return response;
    }

    public async Task<BaseResponse> UpdateAsync(int id, PersonaRequest request)
    {
        var response = new BaseResponse();
        try
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                response.ErrorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                return response;
            }

            var entity = await _personaRepository.GetAsync(id);
            if (entity is null)
            {
                response.ErrorMessage = "No se encontró el registro";
                return response;
            }

            if (entity.Email != request.Email)
            {
                var existingPersona = await _personaRepository.GetByEmailAsync(request.Email);
                if (existingPersona != null && existingPersona.Id != id)
                {
                    response.ErrorMessage = "Ya existe otra persona con este email.";
                    return response;
                }
            }

            _mapper.Map(request, entity);
            entity.FechaModificacion = DateTime.Now;
            await _personaRepository.UpdateAsync();
            response.Success = true;
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Ocurrió un error al actualizar la persona.";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }
        return response;
    }

    public async Task<BaseResponse> DeleteAsync(int id)
    {
        var response = new BaseResponse();
        try
        {
            await _personaRepository.DeleteAsync(id);
            response.Success = true;
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Ocurrió un error al eliminar la persona.";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }
        return response;
    }

    public async Task<BaseResponse<PersonaResponse>> GetByEmailAsync(string email)
    {
        var response = new BaseResponse<PersonaResponse>();
        try
        {
            response.Data = _mapper.Map<PersonaResponse>(await _personaRepository.GetByEmailAsync(email));
            response.Success = response.Data != null;
            
            if (!response.Success)
                response.ErrorMessage = $"Persona con email {email} no encontrada";
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Ocurrió un error al buscar la persona por email.";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }
        return response;
    }

    public async Task<BaseResponse<IEnumerable<PersonaResponse>>> GetByNombreAsync(string nombre)
    {
        var response = new BaseResponse<IEnumerable<PersonaResponse>>();
        try
        {
            response.Data = _mapper.Map<IEnumerable<PersonaResponse>>(await _personaRepository.GetByNombreAsync(nombre));
            response.Success = true;
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Ocurrió un error al buscar personas por nombre.";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }
        return response;
    }
    }
}