using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class RequestValidator : AbstractValidator<SolicitudEntity>
    {
        public RequestValidator()
        {
            RuleFor(p => p.Titulo)
                .NotEmpty().WithMessage("Debe indicar el título de la solicitud no puede estar vacío")
                .MaximumLength(250).WithMessage("El título no puede ser mayor a 250 caracteres");

            RuleFor(p => p.Detalle)
                .NotEmpty().WithMessage("Debe indicar el detalle de la solicitud no puede estar vacío")
                .MaximumLength(1500).WithMessage("El detalle no puede ser mayor a 1500 caracteres");

            RuleFor(p => p.Comentarios)
                .NotEmpty().WithMessage("Debe indicar el comentario de la solicitud no puede estar vacío")
                .MaximumLength(1500).WithMessage("El comentario no puede ser mayor a 1500 caracteres");
        }
    }
}