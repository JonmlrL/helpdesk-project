using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class ProblemValidator : AbstractValidator<ProblemaFrecuenteEntity>
    {
        public ProblemValidator()
        {
            RuleFor(p => p.Nombre)
                .NotEmpty().WithMessage("El nombre del problema no puede estar vacío")
                .MaximumLength(50).WithMessage("El nombre del problema no puede ser mayor a 50 caracteres");

            RuleFor(p => p.Descripcion)
                .NotEmpty().WithMessage("La descripción del problema no puede estar vacía")
                 .MaximumLength(150).WithMessage("La descripción del problema no puede ser mayor a 150 caracteres");

            RuleFor(p => p.Solucion)
                .NotEmpty().WithMessage("La solución del problema no puede estar vacía")
                 .MaximumLength(150).WithMessage("La solución del problema no puede ser mayor a 150 caracteres");
        }
    }
}