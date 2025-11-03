using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class SistemValidator : AbstractValidator<SistemaEntity>
    {
        public SistemValidator()
        {
            RuleFor(p => p.Descripcion)
                .NotEmpty().WithMessage("La descripción del sistema no puede estar vacío")
                .MaximumLength(50).WithMessage("La descripción del sistema no puede ser mayor a 50 caracteres");
        }
    }
}