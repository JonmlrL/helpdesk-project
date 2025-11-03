using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class PermissionValidator : AbstractValidator<PermisoEntity>
    {
        public PermissionValidator()
        {
            RuleFor(p => p.Descripcion)
                .NotEmpty().WithMessage("La descripción del permiso no puede estar vacía")
                .MaximumLength(50).WithMessage("La descripción del permiso no puede ser mayor a 50 caracteres");

            RuleFor(p => p.Sistema.Descripcion)
                .NotEmpty().WithMessage("Debe seleccionar un sistema")
                 .MaximumLength(150).WithMessage("La descripción del problema no puede ser mayor a 150 caracteres");
        }
    }
}