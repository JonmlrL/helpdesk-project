using FluentValidation;
using HelpDesk.Entities;

namespace HelpDesk.Validators
{
    public class StockValidator : AbstractValidator<InventarioEntity>
    {
        public StockValidator()
        {
            RuleFor(p => p.Cantidad.ToString())
                .NotEmpty().WithMessage("Debe introducir la cantidad de equipos que se posee")
                .NotNull().WithMessage("Debe introducir la cantidad de equipos que se posee")
                .Matches("^[0-9]+$").WithMessage("Debe introducir solo números enteros");

            RuleFor(p => p.Equipo.Nombre)
                .NotEmpty().WithMessage("Debe seleccionar el nombre del equipo no puede estar vacío");

            RuleFor(p => p.Equipo.Marca)
                .NotEmpty().WithMessage("Debe seleccionar la marca del equipo no puede estar vacío");
        }
    }
}