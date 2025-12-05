using Application.Common.Models;
using Application.Features.DTOs.Token;

namespace Application.Common.Interfaces
{
    public interface ITokenServices
    {
        Task<bool> ValidarTokenActivoAsync(string token, int idUsuario);
    }
}