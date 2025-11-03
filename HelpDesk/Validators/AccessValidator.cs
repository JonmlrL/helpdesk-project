using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class AccessValidator : AbstractValidator<AccesoEntity>
    {
        public AccessValidator()
        {
            RuleFor(p => p.Permiso.Descripcion)
                .NotEmpty().WithMessage("Debe seleccionar un permiso no puede estar vacío");

            RuleFor(p => p.TipoUsuario)
                .NotEmpty().WithMessage("Debe seleccionar un tipo de usuario no puede estar vacío");
        }
    }
}