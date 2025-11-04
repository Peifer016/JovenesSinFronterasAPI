namespace Application.Features.DTOs.Usuarios
{
    public class UsuarioRequest
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public int PersonaId { get; set; }
    }
}