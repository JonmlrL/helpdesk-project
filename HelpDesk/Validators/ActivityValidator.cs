using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class ActivityValidator : AbstractValidator<ActividadEntity>
    {
        public ActivityValidator()
        {
            RuleFor(p => p.Nombre)
                .NotEmpty().WithMessage("Debe indicar el nombre de la actividad no puede estar vacío")
                .MaximumLength(250).WithMessage("El nombre no puede ser mayor a 250 caracteres");

            RuleFor(p => p.Descripcion)
                .NotEmpty().WithMessage("Debe indicar la descripción de la actividad no puede estar vacío")
                .MaximumLength(1500).WithMessage("La descripción no puede ser mayor a 1500 caracteres");

            RuleFor(p => p.TiempoCulminacion)
                .NotEmpty().WithMessage("Debe indicar el tiempo estimado de la actividad");
        }
    }
}