namespace Core.Entities
{
    public class Usuario: BaseEntity
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public int IdPersona  { get; set; }
        public virtual Persona? Persona { get; set; }
        public virtual ICollection<UsuarioTokens> UsuarioTokens { get; set; } = new List<UsuarioTokens>();
    }
}