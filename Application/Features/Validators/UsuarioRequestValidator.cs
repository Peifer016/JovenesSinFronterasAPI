using Application.Features.DTOs.Usuarios;
using FluentValidation;

namespace Application.Features.Validators
{
    public class UsuarioRequestValidator: AbstractValidator<UsuarioRequest>
    {
        public UsuarioRequestValidator()
        {
            RuleFor(x => x.NombreUsuario)
            .NotEmpty().WithMessage("El nombre de usuario es requerido")
            .MinimumLength(4).WithMessage("El nombre de usuario debe tener al menos 4 caracteres")
            .MaximumLength(50).WithMessage("El nombre de usuario no puede tener más de 50 caracteres");

            RuleFor(x => x.Contrasena)
                .NotEmpty().WithMessage("La contraseña es requerida")
                .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres");

            RuleFor(x => x.PersonaId)
                .GreaterThan(0).WithMessage("El ID de persona debe ser mayor a 0");
        }
    }
}