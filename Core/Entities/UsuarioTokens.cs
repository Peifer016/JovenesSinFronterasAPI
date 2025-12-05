using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class UsuarioTokens
    {
        [Key]
        public required int Id { get; set; }

        public required int IdUsuario { get; set; }

        public required string? Token { get; set; }

        public string? UserAgent { get; set; }

        public DateTime? FechaCreacion { get; set; }

        public bool? Activo { get; set; } = true;

        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }
    }
}
