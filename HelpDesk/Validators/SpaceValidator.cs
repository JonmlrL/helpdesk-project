using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class SpaceValidator : AbstractValidator<EspacioEntity>
    {
        public SpaceValidator()
        {

            RuleFor(p => p.Nombre)
               .NotEmpty().WithMessage("Debe indicar el nombre del espacio, no puede estar vacío")
               .MaximumLength(150).WithMessage("El nombre del espacio no puede ser mayor a 150 caracteres");

        }
    }
}