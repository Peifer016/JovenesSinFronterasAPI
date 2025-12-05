using Core.Entities;

namespace Application.Features.DTOs.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public int Expira { get; set; }
        public string? NombrePersona { get; set; }
    }
}