using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Permission.Commands;
using HelpDesk.Commands.Implementation.Permission.Queries;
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
    public partial class Permiso : Page
    {
        private ICommandQueries<List<PermisoEntity>> querie;
        private ICommand<PermisoEntity> command;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QueriePermissionCommand(database);

            var result = querie.Execute();

            PermissionTable.DataSource = result;
            PermissionTable.DataBind();
        }

        protected void AddPermission(object sender, EventArgs e)
        {
            try
            {
                var entity = PermissionMapper.TextToEntity(txtDescripcion.Text);

                var validator = new PermissionValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddPermissionCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su permiso ha sido registrada con exito";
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

        protected void UpdatePermission(object sender, EventArgs e)
        {
            try
            {
                var entity = PermissionMapper.TextToEntity(txtDescriptionUpdate.Text);
                var entityActual = PermissionMapper.TextToEntity(txtDescriptionHidden.Value);

                var validator = new PermissionValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new UpdatePermissionCommand(database, entityActual);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su permiso ha sido actualizada con exito";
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

        protected void DeletePermission(object sender, EventArgs e)
        {
            try
            {
                var entity = PermissionMapper.TextToEntity(txtDescriptionDelete.Value);

                var validator = new PermissionValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new DeletePermissionCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su permiso ha sido eliminada con exito";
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