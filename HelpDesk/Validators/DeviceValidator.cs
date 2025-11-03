using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class DeviceValidator : AbstractValidator<EquipoEntity>
    {
        public DeviceValidator()
        {
            RuleFor(p => p.Serial)
                .NotEmpty().WithMessage("El serial del equipo no puede estar vacío")
                 .MaximumLength(150).WithMessage("El serial del equipo no puede ser mayor a 150 caracteres");

            RuleFor(p => p.Estatus)
               .NotEmpty().WithMessage("El estatus del equipo no puede estar vacío");


            RuleFor(p => p.Estatus)
               .NotEmpty().WithMessage("El estatus del equipo no puede estar vacío");


            RuleFor(p => p.TipoEquipo.Nombre)
            .NotEmpty().WithMessage("Debe seleccionar el nombre del equipo no puede estar vacío");


            RuleFor(p => p.TipoEquipo.Marca)
                .NotEmpty().WithMessage("Debe seleccionar la marca del equipo no puede estar vacío");


            RuleFor(p => p.Modelo)
                .NotEmpty().WithMessage("Debe seleccionar el modelo del equipo no puede estar vacío")
                .MaximumLength(150).WithMessage("El modelo del equipo no puede ser mayor a 150 caracteres");

        }
    }
}