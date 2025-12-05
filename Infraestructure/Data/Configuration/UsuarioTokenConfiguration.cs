using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Data.Configuration
{
    public class UsuarioTokenConfiguration : IEntityTypeConfiguration<UsuarioTokens> // Changed to UsuarioToken
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<UsuarioTokens> builder) // Changed to UsuarioToken
        {
            builder.ToTable("UsuarioTokens"); // Table name can remain plural

            builder.HasKey(ut => ut.Id);

            builder.Property(ut => ut.Token)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(ut => ut.FechaCreacion)
                .IsRequired();

            builder.Property(ut => ut.Activo)
                .IsRequired();

            // Relación con Usuario
            builder.HasOne(ut => ut.Usuario)
                   .WithMany(u => u.UsuarioTokens)
                   .HasForeignKey(ut => ut.IdUsuario)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}