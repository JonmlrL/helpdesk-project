using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Access.Commands;
using HelpDesk.Commands.Implementation.Access.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace HelpDesk.View
{
    public partial class Acceso : Page
    {
        private ICommandQueries<List<AccesoEntity>> querie;
        private ICommand<AccesoEntity> command;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieAccessCommand(database);

            var result = querie.Execute();

            if (!IsPostBack)
            {
                command = new FillDropdownCommand(database, TipoUsuario, Permisos);

                command.Execute(new AccesoEntity());
            }

            AccessTable.DataSource = result;
            AccessTable.DataBind();
        }

        protected void AddAccess(object sender, EventArgs e)
        {
            try
            {
                var estatus = EstatusBox.Checked ? Estatus.Activo : Estatus.Inactivo;

                var entity = AccessMapper.TextToEntity(estatus, TipoUsuario.SelectedItem.Text, Permisos.SelectedItem.Text);

                var validator = new AccessValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddAccessCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su acceso ha sido registrada con exito";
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

        protected void UpdateAccess(object sender, EventArgs e)
        {
            try
            {
                var estatus = AccessUpdate.Checked ? Estatus.Activo : Estatus.Inactivo;
                var entity = AccessMapper.TextToEntity(estatus, TipoUsuarioHidden.Value, PermisoHidden.Value);

                var validator = new AccessValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new UpdateAccessCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su acceso ha sido actualizada con exito";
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

        protected void DeleteAccess(object sender, EventArgs e)
        {
            try
            {
                var entity = AccessMapper.TextToEntity(Estatus.Activo, TipoUsuarioHidden.Value, PermisoHidden.Value);
                command = new DeleteAccessCommand(database);

                command.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su acceso ha sido eliminada con exito";
                popupError.Style["display"] = "none";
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