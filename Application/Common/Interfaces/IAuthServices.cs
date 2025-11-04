using Application.Common.Models;
using Application.Features.DTOs.Auth;
using Core.Entities;

namespace Application.Common.Interfaces
{
    public interface IAuthServices
    {
        Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request);
        Task<BaseResponse<LoginResponse>> RegisterAsync(RegisterRequest request);
        string GenerateJwtToken(Usuario usuario);
    }
}