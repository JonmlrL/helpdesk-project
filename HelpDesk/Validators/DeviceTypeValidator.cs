using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class DeviceTypeValidator : AbstractValidator<TipoEquipoEntity>
    {
        public DeviceTypeValidator()
        {
            RuleFor(p => p.Nombre)
                .NotEmpty().WithMessage("El nombre del equipo no puede estar vacío")
                .MaximumLength(50).WithMessage("El nombre del equipo no puede ser mayor a 50 caracteres");

            RuleFor(p => p.Marca)
                .NotEmpty().WithMessage("La marca del equipo no puede estar vacía")
                 .MaximumLength(100).WithMessage("La marca del equipo no puede ser mayor a 100 caracteres");

            RuleFor(p => p)
                .Must(ValidateComma).WithMessage("El Nombre y Marca del tipo de equipo no puede tener ','");
        }

        private static bool ValidateComma(TipoEquipoEntity type)
        {
            if (type.Nombre.Contains(",") || type.Marca.Contains(","))
                return false;

            return true;
        }
    }
}