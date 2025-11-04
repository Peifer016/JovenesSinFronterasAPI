using Application.Common.Models;
using Application.Features.DTOs.Personas;

namespace Application.Common.Interfaces
{
    public interface IPersonaService
    {
        Task<BaseResponse<IEnumerable<PersonaResponse>>> GetAllAsync();
        Task<BaseResponse<PersonaResponse>> GetByIdAsync(int id);
        Task<BaseResponse<PersonaResponse>> CreateAsync(PersonaRequest requestDto);
        Task<BaseResponse> UpdateAsync(int id, PersonaRequest requestDto);
        Task<BaseResponse> DeleteAsync(int id);
    }
}