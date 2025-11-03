using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class AssignmentValidator : AbstractValidator<AsignacionEntity>
    {
        public AssignmentValidator()
        {

            RuleFor(p => p.Equipo.Serial)
               .NotEmpty().WithMessage("Debe indicar el serial del equipo, no puede estar vacío");

            RuleFor(p => p.Tipo)
              .NotNull().WithMessage("Debe indicar el tipo de asignación que será, no puede estar vacío");

        }
    }
}