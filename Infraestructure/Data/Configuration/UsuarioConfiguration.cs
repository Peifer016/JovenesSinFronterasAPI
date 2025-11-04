using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Data.Configuration
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuarios");
            
            builder.HasKey(u => u.Id);
            
            builder.Property(u => u.NombreUsuario)
                .IsRequired()
                .HasMaxLength(50);
                
            builder.Property(u => u.Contrasena)
                .IsRequired()
                .HasMaxLength(255);
                
            builder.Property(u => u.IdPersona)
                .IsRequired();

            // Índice único para nombre de usuario
            builder.HasIndex(u => u.NombreUsuario)
                   .IsUnique();

            // Relación con Persona
            builder.HasOne(u => u.Persona)
                   .WithOne(p => p.Usuario)
                   .HasForeignKey<Usuario>(u => u.IdPersona)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}