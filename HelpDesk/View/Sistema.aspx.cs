using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Sistem.Commands;
using HelpDesk.Commands.Implementation.Sistem.Queries;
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
    public partial class Sistema : Page
    {
        private ICommandQueries<List<SistemaEntity>> querie;
        private ICommand<SistemaEntity> command;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieSistemCommand(database);

            var result = querie.Execute();

            sistemTable.DataSource = result;
            sistemTable.DataBind();
        }

        protected void AddSistem(object sender, EventArgs e)
        {
            try
            {
                var entity = SistemMapper.TextToEntity(txtDescripcion.Text);

                var validator = new SistemValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddSistemCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su sistema ha sido registrada con exito";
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

        protected void UpdateSistem(object sender, EventArgs e)
        {
            try
            {
                var entity = SistemMapper.TextToEntity(txtDescriptionUpdate.Text);
                var entityActual = SistemMapper.TextToEntity(txtDescriptionHidden.Value);

                var validator = new SistemValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new UpdateSistemCommand(database, entityActual);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su sistema ha sido actualizada con exito";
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

        protected void DeleteSistem(object sender, EventArgs e)
        {
            try
            {
                var entity = new SistemaEntity() { Id = Int32.Parse(IdDelete.Value) };
                command = new DeleteSistemCommand(database);

                command.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su sistema ha sido eliminada con exito";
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