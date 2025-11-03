using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Problem.Commands;
using HelpDesk.Commands.Implementation.Problem.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace HelpDesk.View
{
    public partial class ProblemaFrecuente : Page
    {
        private ICommandQueries<List<ProblemaFrecuenteEntity>> querie;
        private ICommand<ProblemaFrecuenteEntity> command;
        private IDatabase database;
        public string permissions;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieProblemCommand(database);

            var result = querie.Execute();

            ProblemCards.DataSource = result;
            ProblemCards.DataBind();
            permissions = (string)Session["Permiso"];
        }


        protected void AddProblem(object sender, EventArgs e)
        {
            try
            {
                var entity = ProblemMapper.TextToEntity(txtNombre.Text, txtDescripcion.Text, txtSolucion.Text);

                var validator = new ProblemValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddProblemCommand(database);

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


        protected void UpdateProblem(object sender, EventArgs e)
        {
            try
            {
                var entity = ProblemMapper.TextToEntity(txtNombreUpdate.Text, txtDescriptionUpdate.Text, txtSolucionUpdate.Text);
                //var entityActual = ProblemMapper.TextToEntity(txtNombreHidden.Value, txtDescriptionHidden.Value, txtSolucionHidden.Value);

                var validator = new ProblemValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new UpdateProblemCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "El problema frecuente ha sido actualizada con exito";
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

        protected void DeleteProblem(object sender, EventArgs e)
        {
            try
            {
                var entity = ProblemMapper.TextToEntity(txtNombreDelete.Value, txtDescriptionDelete.Value, "");

                command = new DeleteProblemCommand(database);

                command.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "El problema frecuente ha sido eliminada con exito";
                popupError.Style["display"] = "none";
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