using Application.Common.Models;
using Application.Features.DTOs.Usuarios;

namespace Application.Common.Interfaces
{
    public interface IUsuarioService
    {
        Task<BaseResponse<IEnumerable<UsuarioResponse>>> GetAllAsync();
        Task<BaseResponse<UsuarioResponse>> GetByIdAsync(int id);
        Task<BaseResponse<UsuarioResponse>> CreateAsync(UsuarioRequest requestDto);
        Task<BaseResponse> UpdateAsync(int id, UsuarioRequest requestDto);
        Task<BaseResponse> DeleteAsync(int id);
    }
}