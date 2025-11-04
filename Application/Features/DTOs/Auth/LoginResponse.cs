namespace Application.Features.DTOs.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public DateTime Expira { get; set; }
    }
}