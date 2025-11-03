using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Problem.Commands;
using HelpDesk.Commands.Implementation.Space.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk.View
{
    public partial class Espacio : Page
    {
        private ICommandQueries<List<EspacioEntity>> querie;
        private ICommand<EspacioEntity> command;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {

            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieSpaceCommand(database);

            var result = querie.Execute();

            SpaceTable.DataSource = result;
            SpaceTable.DataBind();
        }

        protected void AddSpace(object sender, EventArgs e)
        {
            try
            {
                var botonElegido = CompanyPanel.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
                var entity = SpaceMapper.TextToEntity(Nombre.Text, botonElegido.Text);

                var validator = new SpaceValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddSpaceCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "El problema frecuente ha sido registrada con exito";
                    popupError.Style["display"] = "none";
                }
                else
                {
                    throw new ValidatorException(result);
                }
            }
            catch (ValidatorException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (CustomException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (Exception)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = "Disculpe ha ocurrido un error por favor intente más tarde";
            }
        }

    }
}