using FluentValidation.Results;
using HelpDesk.Commands.Implementation.DeviceType.Commands;
using HelpDesk.Commands.Implementation.DeviceType.Queries;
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
using System.Web.UI.HtmlControls;

namespace HelpDesk.View
{
    public partial class TipoEquipo : Page
    {

        private ICommandQueries<List<TipoEquipoEntity>> querie;
        private ICommand<TipoEquipoEntity> command;
        private IDatabase database;
        public string permissions;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieDeviceTypeCommand(database);

            var result = querie.Execute();

            DeviceTypeCards.DataSource = result;
            DeviceTypeCards.DataBind();

            permissions = (string)Session["Permiso"];
            if (!permissions.Contains("sistema"))
                ((HtmlGenericControl)Master.FindControl("sistema")).Style["display"] = "none";
            if (!permissions.Contains("sistema"))
                ((HtmlGenericControl)Master.FindControl("sistema")).Style["display"] = "none";
        }

        protected void AddDeviceType(object sender, EventArgs e)
        {
            try
            {
                var entity = DeviceTypeMapper.TextToEntity(0, txtNombre.Text, txtMarca.Text);

                var validator = new DeviceTypeValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new AddDeviceTypeCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su tipo de equipo ha sido registrada con exito";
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

        protected void UpdateDeviceType(object sender, EventArgs e)
        {
            try
            {
                var entity = DeviceTypeMapper.TextToEntity(Int32.Parse(IdHidden.Value),txtNombreUpdate.Text, txtMarcaUpdate.Text);

                var validator = new DeviceTypeValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new UpdateDeviceTypeCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su tipo de equipo ha sido actualizada con exito";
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