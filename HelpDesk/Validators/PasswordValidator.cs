using FluentValidation;
using HelpDesk.Entities.Auxiliar;

namespace HelpDesk.Validators
{
    public class PasswordValidator : AbstractValidator<CambioClaveEntity>
    {
        public PasswordValidator()
        {
            RuleFor(p => p.ClaveNueva)
                .NotEmpty().WithMessage("La contraseña no puede estar vacía")
                .MaximumLength(15).WithMessage("La contraseña debe tener una longitud máxima de 15 caracteres");

            RuleFor(p => p.ClaveActual)
               .NotEmpty().WithMessage("La contraseña no puede estar vacía")
               .MaximumLength(15).WithMessage("La contraseña debe tener una longitud máxima de 15 caracteres");


            RuleFor(p => p.ClaveRepetir)
               .NotEmpty().WithMessage("La contraseña no puede estar vacía");

            RuleFor(p => p)
              .Must(ValidateClave).WithMessage("La clave nueva debe coincidir con la confirmación de la clave");
        }

        private static bool ValidateClave(CambioClaveEntity clave)
        {
            if (clave.ClaveNueva != null && clave.ClaveRepetir != null)
                if (clave.ClaveNueva != clave.ClaveRepetir)
                    return false;

            return true;
        }
    }
}