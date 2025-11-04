using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Data.Configuration
{
    public class PersonaConfiguration: IEntityTypeConfiguration<Persona>
    {
        public void Configure(EntityTypeBuilder<Persona> builder)
        {
            builder.ToTable("Personas");
            
            builder.HasKey(p => p.Id);
            
            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(p => p.Apellido)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(150);
                
            builder.Property(p => p.Telefono)
                .HasMaxLength(20);
                
            builder.Property(p => p.Direccion)
                .HasMaxLength(200);

            // Relación uno a uno con Usuario
            builder.HasOne(p => p.Usuario)
                   .WithOne(u => u.Persona)
                   .HasForeignKey<Usuario>(u => u.IdPersona)
                   .OnDelete(DeleteBehavior.Cascade); // Opcional: eliminar en cascada
        }
    }
}