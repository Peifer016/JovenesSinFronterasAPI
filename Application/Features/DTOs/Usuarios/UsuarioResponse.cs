using Application.Features.DTOs.Personas;

namespace Application.Features.DTOs.Usuarios
{
    public class UsuarioResponse
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public int PersonaId { get; set; }
        public required string Nombre { get; set; } = string.Empty;
        public required string Apellido { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}